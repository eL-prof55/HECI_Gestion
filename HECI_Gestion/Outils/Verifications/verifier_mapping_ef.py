# Compare les propriétés mappées des entités (C#) aux colonnes réelles créées par les scripts SQL.
import re, sqlite3, glob, os, sys
racine = sys.argv[1]
cx = sqlite3.connect(":memory:")
for f in sorted(glob.glob(f"{racine}/HECI_Gestion.Infrastructure/Migrations/*.sql")):
    cx.executescript(open(f, encoding="utf-8-sig").read())
def proprietes(fichier):
    texte = open(fichier, encoding="utf-8-sig").read()
    return re.findall(r"public\s+([\w<>?\[\]]+)\s+(\w+)\s*\{\s*get;\s*(?:private|protected)\s+set;", texte)
entites = {os.path.basename(f)[:-3]: f for f in glob.glob(f"{racine}/HECI_Gestion.Domain/Entities/*.cs")}
base = [p for _, p in proprietes(entites["BaseEntity"])]
tables = {}
for f in glob.glob(f"{racine}/HECI_Gestion.Infrastructure/Persistence/Configurations/*.cs"):
    t = open(f, encoding="utf-8-sig").read()
    m = re.search(r"Configuration<(\w+)>", t) or re.search(r"IEntityTypeConfiguration<(\w+)>", t)
    tb = re.search(r'ToTable\("(\w+)"\)', t)
    if m and tb: tables[m.group(1)] = (tb.group(1), set(re.findall(r"Ignore\(x => x\.(\w+)\)", t)), "BaseEntityConfiguration" in t)
tout_config = "".join(open(f, encoding="utf-8-sig").read() for f in glob.glob(f"{racine}/HECI_Gestion.Infrastructure/Persistence/Configurations/*.cs"))
mapping = dict(re.findall(r'Property\(\w+ => \w+\.(\w+)\)\s*\.HasColumnName\("(\w+)"\)', tout_config))
print("Renommages lus dans la configuration EF :", mapping)
erreurs = 0
for entite, (table, ignores, herite) in sorted(tables.items()):
    props = [(ty, p) for ty, p in proprietes(entites[entite])]
    scalaires = [p for ty, p in props if ty.rstrip("?") not in entites]  # retire les navigations
    if herite: scalaires += base
    colonnes = {r[1] for r in cx.execute(f"PRAGMA table_info({table})")}
    manquantes = [p for p in scalaires if p not in ignores and mapping.get(p, p) not in colonnes]
    statut = "OK " if not manquantes else "ERREUR"
    erreurs += bool(manquantes)
    print(f"{statut} {entite:16} -> {table:18} {len(scalaires)} propriétés" + (f"  MANQUANTES: {manquantes}" if manquantes else ""))
sys.exit(1 if erreurs else 0)
