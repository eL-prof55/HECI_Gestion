import sqlite3, sys, os, glob, re, tempfile
dossier = sys.argv[1]
db = os.path.join(tempfile.mkdtemp(), "ecole.db")
cx = sqlite3.connect(db, isolation_level=None)
def executer(sql, params=()):
    buf = ""
    for ligne in sql.lstrip("﻿").splitlines(keepends=True):
        buf += ligne
        if sqlite3.complete_statement(buf):
            cx.execute(buf, params if "?" in buf else ()); buf = ""
    assert not buf.strip() or buf.strip().startswith("--"), "reste non exécuté: " + buf
def migrer():
    executer("PRAGMA foreign_keys = ON;"); executer("PRAGMA journal_mode = WAL;"); executer("PRAGMA synchronous = FULL;")
    executer("CREATE TABLE IF NOT EXISTS SchemaVersions (Version INTEGER PRIMARY KEY, AppliedAt TEXT NOT NULL, ScriptName TEXT NOT NULL);")
    actuelle = cx.execute("SELECT COALESCE(MAX(Version),0) FROM SchemaVersions").fetchone()[0]
    for chemin in sorted(glob.glob(os.path.join(dossier, "*.sql"))):
        nom = os.path.basename(chemin); v = int(re.search(r"(\d{4})_[^.]+\.sql$", nom).group(1))
        if v <= actuelle: continue
        cx.execute("BEGIN")
        try:
            executer(open(chemin, encoding="utf-8").read())
            cx.execute("INSERT INTO SchemaVersions VALUES (?, datetime('now'), ?)", (v, nom)); cx.execute("COMMIT"); print("OK   ", nom)
        except Exception as e:
            cx.execute("ROLLBACK"); print("ECHEC", nom, e); sys.exit(1)
migrer()
print("2e démarrage (idempotence) :"); migrer(); print("aucune migration rejouée")
print("versions:", [r[0] for r in cx.execute("SELECT Version FROM SchemaVersions ORDER BY 1")])
# admin legacy -> doit changer
cx.execute("INSERT INTO Utilisateurs (Id,NomUtilisateur,MotDePasseHash,NomComplet,Role,CreatedAt) VALUES ('A','admin','x','Admin','Admin','2026')")
cols=[r[1] for r in cx.execute("PRAGMA table_info(Utilisateurs)")]
print("colonnes Utilisateurs ajoutées:", [c for c in cols if c in ("DoitChangerMotDePasse","NombreEchecsConnexion","VerrouilleJusqua")])
cx.execute("INSERT INTO HistoriqueActions (Id,Action,Entite,DateHeure) VALUES ('H','a','e','d')")
for sql in ["UPDATE HistoriqueActions SET Action='x'", "DELETE FROM HistoriqueActions"]:
    try: cx.execute(sql); print("ERREUR: autorisé ->", sql)
    except sqlite3.DatabaseError as e: print("refusé comme attendu :", e)
print("colonne DeleteReason présente partout :", all('DeleteReason' in [r[1] for r in cx.execute(f"PRAGMA table_info({t})")] for t in ["AnneesScolaires","Pantheons","Filieres","Niveaux","Semestres","Etudiants","Inscriptions","TarifsScolarite","Paiements","Matieres","MatieresOffertes","Notes","Utilisateurs"]))
