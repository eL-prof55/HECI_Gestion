-- 0002_HistoriqueActions.sql

-- 0002_HistoriqueActions.sql

CREATE TABLE IF NOT EXISTS HistoriqueActions (
    Id                TEXT    PRIMARY KEY,
    UtilisateurId     TEXT    NULL,
    NomUtilisateur    TEXT    NULL,
    Action            TEXT    NOT NULL,
    Entite            TEXT    NOT NULL,
    EntiteId         TEXT    NULL,
    AnciennesValeurs  TEXT    NULL,
    NouvellesValeurs  TEXT    NULL,
    DateHeure         TEXT    NOT NULL,
    Ordinateur        TEXT    NULL,
    Motif             TEXT    NULL
);

CREATE INDEX IF NOT EXISTS IX_HistoriqueActions_DateHeure
    ON HistoriqueActions (DateHeure);

CREATE INDEX IF NOT EXISTS IX_HistoriqueActions_UtilisateurId
    ON HistoriqueActions (UtilisateurId);

CREATE INDEX IF NOT EXISTS IX_HistoriqueActions_Entite_EntiteId
    ON HistoriqueActions (Entite, EntiteId);