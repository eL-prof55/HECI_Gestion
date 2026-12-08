import re, glob, os, sys, xml.etree.ElementTree as ET
racine = sys.argv[1]; erreurs = []
def lire(f): return open(f, encoding="utf-8-sig").read()
cs = {f: lire(f) for f in glob.glob(f"{racine}/**/*.cs", recursive=True) if "/obj/" not in f and "/bin/" not in f}
xamls = [f for f in glob.glob(f"{racine}/**/*.xaml", recursive=True) if "/obj/" not in f]
X = "{http://schemas.microsoft.com/winfx/2006/xaml}"

# --- A. XAML ---
cles_ressources = set()
for f in xamls:
    try: arbre = ET.parse(f)
    except ET.ParseError as e: erreurs.append(f"XAML mal formé {f}: {e}"); continue
    for el in arbre.iter():
        if X+"Key" in el.attrib: cles_ressources.add(el.attrib[X+"Key"])
for f in xamls:
    texte = lire(f); arbre = ET.parse(f); racine_xml = arbre.getroot()
    for cle in re.findall(r"\{StaticResource ([\w.]+)\}", texte):
        if cle not in cles_ressources: erreurs.append(f"{os.path.basename(f)}: ressource inconnue {cle}")
    code = f + ".cs"
    if not os.path.exists(code): continue
    c = cs[code]
    classe = racine_xml.attrib.get(X+"Class", "")
    espace, _, nom = classe.rpartition(".")
    if not re.search(rf"namespace {re.escape(espace)};", c) or not re.search(rf"partial class {nom}\b", c):
        erreurs.append(f"{os.path.basename(f)}: x:Class {classe} ne correspond pas au code-behind")
    noms = {el.attrib[X+"Name"] for el in arbre.iter() if X+"Name" in el.attrib}
    for gest in set(re.findall(r'\b(?:Click|SelectionChanged|MouseDoubleClick|TextChanged|Loaded|Checked|KeyDown)="(\w+)"', texte)):
        if not re.search(rf"void {gest}\(", c): erreurs.append(f"{os.path.basename(f)}: gestionnaire manquant {gest}")
    for ident in set(re.findall(r"\b((?:Txt|Btn|Cmb|Dg|Dp|Menu|Colonne|Zone|Bandeau)[A-Z][A-Za-z0-9]*|MainContent)\b(?!_)", c)):
        if ident not in noms: erreurs.append(f"{os.path.basename(code)}: {ident} utilisé mais absent du XAML")

# --- B. Équilibre des délimiteurs C# ---
def nettoyer(code):
    code = re.sub(r'"""[\s\S]*?"""', '""', code)
    code = re.sub(r"(?<![:/])//[^\n]*", "", code)  # (?<![:/]) : ne pas couper les adresses http:// ni file:///
    code = re.sub(r"/\*[\s\S]*?\*/", "", code)
    code = re.sub(r'@"(?:[^"]|"")*"', '""', code)
    code = re.sub(r"'(?:\\.|[^'\\])'", "' '", code)
    sortie, i = [], 0
    while i < len(code):
        ch = code[i]
        if ch == '"':
            interp = i > 0 and code[i-1] == "$"; j = i + 1; prof = 0
            while j < len(code):
                if code[j] == "\\": j += 2; continue
                if interp and code[j] == "{" and code[j+1:j+2] == "{": j += 2; continue
                if interp and code[j] == "{": prof += 1
                elif interp and code[j] == "}" and prof: prof -= 1
                elif code[j] == '"' and prof == 0: break
                j += 1
            sortie.append('""'); i = j + 1; continue
        sortie.append(ch); i += 1
    return "".join(sortie)
for f, c in cs.items():
    n = nettoyer(c)
    for o, fe in ["{}", "()", "[]"]:
        if n.count(o) != n.count(fe): erreurs.append(f"{os.path.relpath(f, racine)}: '{o}{fe}' déséquilibrés ({n.count(o)}/{n.count(fe)})")

# --- C. Interfaces implémentées ---
interfaces = {}
for f, c in cs.items():
    for m in re.finditer(r"public interface (I\w+)\s*\{([\s\S]*?)\n\}", re.sub(r"//[^\n]*", "", c)):
        interfaces[m.group(1)] = set(re.findall(r"\b(\w+)\s*(?:<[^>]*>)?\(", m.group(2))) - {"Task", "Result", "IReadOnlyList", "IReadOnlyCollection"}
for f, c in cs.items():
    for m in re.finditer(r"class (\w+)\s*:\s*([\w, ]+)", c):
        for itf in [x.strip() for x in m.group(2).split(",")]:
            for meth in interfaces.get(itf, ()):
                if not re.search(rf"\b{meth}\s*(?:<[^>]*>)?\(", c): erreurs.append(f"{m.group(1)}: méthode {itf}.{meth} non implémentée")

# --- D. using vers des espaces de noms existants ---
declares = {m for c in cs.values() for m in re.findall(r"namespace ([\w.]+)", c)}
for f, c in cs.items():
    for u in re.findall(r"using (HECI_Gestion[\w.]*);", c):
        if u not in declares: erreurs.append(f"{os.path.relpath(f, racine)}: using {u} inexistant")

# --- E. Types de l'application référencés mais jamais déclarés ---
types_declares = {m for c in cs.values() for m in re.findall(r"(?:class|interface|record|enum|struct)\s+(\w+)", c)}
for f, c in cs.items():
    for t in set(re.findall(r"\b(I[A-Z]\w+(?:Service|Repository|Hasher)|[A-Z]\w+(?:Service|Repository|Window|View))\b", nettoyer(c))):
        if t not in types_declares and not t.startswith(("IService", "IHost")) and t not in ("IServiceProvider", "IServiceCollection", "ServiceProvider", "ServiceCollection", "GetRequiredService", "GetWindow", "TService", "CreerService"):
            erreurs.append(f"{os.path.relpath(f, racine)}: type {t} introuvable")

# --- F. Résidus de l'ancien code ---
for f, c in cs.items():
    for motif in [r"\.value\b", r"MettreAJourDerniereConnexion", r"HashPassword", r"ShemaVersions", r"\bAnneeScolaires\b",
                  r'Statut == "', r"HeciDbContext", r"Application\.Current\b(?<!Windows\.Application\.Current)"]:
        if re.search(motif, c) and not ("HeciDbContext" in motif and "Presentation" not in f):
            erreurs.append(f"{os.path.relpath(f, racine)}: résidu '{motif}'")

print(f"{len(cs)} fichiers C#, {len(xamls)} fichiers XAML, {len(interfaces)} interfaces, {len(cles_ressources)} ressources")
print("\n".join(erreurs) if erreurs else "Aucune anomalie détectée.")
sys.exit(1 if erreurs else 0)
