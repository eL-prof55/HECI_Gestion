-- 0003_Structure.sql

-- Années scolaires
CREATE TABLE IF NOT EXISTS AnneesScolaires (
    Id              TEXT    PRIMARY KEY,
    Libelle         TEXT    NOT NULL UNIQUE,
    DateDebut       TEXT    NOT NULL,
    DateFin         TEXT    NOT NULL,
    Statut          INTEGER NOT NULL DEFAULT 0,
    EstVerrouillee  INTEGER NOT NULL DEFAULT 0,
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

CREATE UNIQUE INDEX IF NOT EXISTS IX_AnneesScolaires_Active
    ON AnneesScolaires (Statut) WHERE Statut = 1 AND IsDeleted = 0;

-- Panthéons
CREATE TABLE IF NOT EXISTS Pantheons (
    Id              TEXT    PRIMARY KEY,
    Code            TEXT    NOT NULL UNIQUE,
    Libelle         TEXT    NOT NULL,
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

-- Filières
CREATE TABLE IF NOT EXISTS Filieres (
    Id              TEXT    PRIMARY KEY,
    PantheonId      TEXT    NOT NULL,
    Code            TEXT    NOT NULL,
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
    RowVersion      BLOB    NULL,
    FOREIGN KEY (PantheonId) REFERENCES Pantheons(Id)
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Filieres_Pantheon_Code
    ON Filieres (PantheonId, Code) WHERE IsDeleted = 0;

-- Niveaux
CREATE TABLE IF NOT EXISTS Niveaux (
    Id              TEXT    PRIMARY KEY,
    Ordre           INTEGER NOT NULL UNIQUE,
    Libelle         TEXT    NOT NULL,
    EstActif        INTEGER NOT NULL DEFAULT 1,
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

-- Semestres
CREATE TABLE IF NOT EXISTS Semestres (
    Id               TEXT    PRIMARY KEY,
    AnneeScolaireId  TEXT    NOT NULL,
    Numero           INTEGER NOT NULL,
    Libelle          TEXT    NOT NULL,
    DateDebut        TEXT    NULL,
    DateFin          TEXT    NULL,
    EstVerrouille    INTEGER NOT NULL DEFAULT 0,
    CreatedAt        TEXT    NOT NULL,
    CreatedBy        TEXT    NULL,
    UpdatedAt        TEXT    NULL,
    UpdatedBy        TEXT    NULL,
    IsDeleted        INTEGER NOT NULL DEFAULT 0,
    DeletedAt        TEXT    NULL,
    DeletedBy        TEXT    NULL,
    DeleteReason     TEXT    NULL,
    RowVersion       BLOB    NULL,
    FOREIGN KEY (AnneeScolaireId) REFERENCES AnneesScolaires(Id)
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Semestres_Annee_Numero
    ON Semestres (AnneeScolaireId, Numero) WHERE IsDeleted = 0;