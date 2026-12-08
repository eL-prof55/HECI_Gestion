-- 0006_Notes.sql

CREATE TABLE IF NOT EXISTS Matieres (
    Id              TEXT    PRIMARY KEY,
    Code            TEXT    NOT NULL UNIQUE,
    Libelle         TEXT    NOT NULL,
    EstActive       INTEGER NOT NULL DEFAULT 1,
    CreatedAt       TEXT    NOT NULL,
    CreatedBy       TEXT    NULL,
    UpdatedAt       TEXT    NULL,
    UpdatedBy       TEXT    NULL,
    IsDeleted       INTEGER NOT NULL DEFAULT 0,
    DeletedAt       TEXT    NULL,
    DeletedBy       TEXT    NULL,
    DeleteReason    TEXT    NULL,
    RowVersion      BLOB    NULL
);

CREATE TABLE IF NOT EXISTS MatieresOffertes (
    Id                  TEXT    PRIMARY KEY,
    AnneeScolaireId     TEXT    NOT NULL,
    FiliereId           TEXT    NOT NULL,
    NiveauId            TEXT    NOT NULL,
    MatiereId           TEXT    NOT NULL,
    Coefficient         INTEGER NOT NULL,
    VolumeHoraire       INTEGER NOT NULL DEFAULT 0,
    CreatedAt           TEXT    NOT NULL,
    CreatedBy           TEXT    NULL,
    UpdatedAt           TEXT    NULL,
    UpdatedBy           TEXT    NULL,
    IsDeleted           INTEGER NOT NULL DEFAULT 0,
    DeletedAt           TEXT    NULL,
    DeletedBy           TEXT    NULL,
    DeleteReason        TEXT    NULL,
    RowVersion          BLOB    NULL,
    FOREIGN KEY (AnneeScolaireId) REFERENCES AnneesScolaires(Id),
    FOREIGN KEY (FiliereId)       REFERENCES Filieres(Id),
    FOREIGN KEY (NiveauId)        REFERENCES Niveaux(Id),
    FOREIGN KEY (MatiereId)       REFERENCES Matieres(Id)
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_MatieresOffertes_Unique
    ON MatieresOffertes (AnneeScolaireId, FiliereId, NiveauId, MatiereId) WHERE IsDeleted = 0;

CREATE TABLE IF NOT EXISTS Notes (
    Id                  TEXT    PRIMARY KEY,
    InscriptionId       TEXT    NOT NULL,
    MatiereOfferteId    TEXT    NOT NULL,
    SemestreId          TEXT    NOT NULL,
    NoteSur20           INTEGER NULL,
    EstAbsent           INTEGER NOT NULL DEFAULT 0,
    Appreciation        TEXT    NULL,
    CreatedAt           TEXT    NOT NULL,
    CreatedBy           TEXT    NULL,
    UpdatedAt           TEXT    NULL,
    UpdatedBy           TEXT    NULL,
    IsDeleted           INTEGER NOT NULL DEFAULT 0,
    DeletedAt           TEXT    NULL,
    DeletedBy           TEXT    NULL,
    DeleteReason        TEXT    NULL,
    RowVersion          BLOB    NULL,
    FOREIGN KEY (InscriptionId)    REFERENCES Inscriptions(Id),
    FOREIGN KEY (MatiereOfferteId) REFERENCES MatieresOffertes(Id),
    FOREIGN KEY (SemestreId)       REFERENCES Semestres(Id)
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Notes_Unique
    ON Notes (InscriptionId, MatiereOfferteId, SemestreId) WHERE IsDeleted = 0;