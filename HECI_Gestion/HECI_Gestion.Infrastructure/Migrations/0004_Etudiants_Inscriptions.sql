-- 0004_Etudiants_Inscriptions.sql

CREATE TABLE IF NOT EXISTS Etudiants (
    Id                  TEXT    PRIMARY KEY,
    Matricule           TEXT    NOT NULL UNIQUE,
    Nom                 TEXT    NOT NULL,
    Prenoms             TEXT    NOT NULL,
    Sexe                TEXT    NOT NULL,
    DateNaissance       TEXT    NULL,
    LieuNaissance       TEXT    NULL,
    Nationalite         TEXT    NULL,
    PhotoChemin         TEXT    NULL,
    Telephone1          TEXT    NULL,
    Telephone2          TEXT    NULL,
    Email               TEXT    NULL,
    Adresse             TEXT    NULL,
    Ville               TEXT    NULL,
    NomNormalise        TEXT    NOT NULL,
    PrenomsNormalise    TEXT    NOT NULL,
    CreatedAt           TEXT    NOT NULL,
    CreatedBy           TEXT    NULL,
    UpdatedAt           TEXT    NULL,
    UpdatedBy           TEXT    NULL,
    IsDeleted           INTEGER NOT NULL DEFAULT 0,
    DeletedAt           TEXT    NULL,
    DeletedBy           TEXT    NULL,
    DeleteReason        TEXT    NULL,
    RowVersion          BLOB    NULL
);

CREATE INDEX IF NOT EXISTS IX_Etudiants_NomNormalise ON Etudiants (NomNormalise);
CREATE INDEX IF NOT EXISTS IX_Etudiants_PrenomsNormalise ON Etudiants (PrenomsNormalise);
CREATE INDEX IF NOT EXISTS IX_Etudiants_Telephone1 ON Etudiants (Telephone1);

CREATE TABLE IF NOT EXISTS Inscriptions (
    Id                      TEXT    PRIMARY KEY,
    EtudiantId              TEXT    NOT NULL,
    AnneeScolaireId         TEXT    NOT NULL,
    FiliereId               TEXT    NOT NULL,
    NiveauId                TEXT    NOT NULL,
    DateInscription         TEXT    NOT NULL,
    Statut                  INTEGER NOT NULL,
    Type                    TEXT    NOT NULL,
    InscriptionPrecedenteId TEXT    NULL,
    NiveauPrecedentId       TEXT    NULL,
    NiveauSuivantProposeId  TEXT    NULL,
    CreatedAt               TEXT    NOT NULL,
    CreatedBy               TEXT    NULL,
    UpdatedAt               TEXT    NULL,
    UpdatedBy               TEXT    NULL,
    IsDeleted               INTEGER NOT NULL DEFAULT 0,
    DeletedAt               TEXT    NULL,
    DeletedBy               TEXT    NULL,
    DeleteReason            TEXT    NULL,
    RowVersion              BLOB    NULL,
    FOREIGN KEY (EtudiantId)      REFERENCES Etudiants(Id),
    FOREIGN KEY (AnneeScolaireId) REFERENCES AnneesScolaires(Id),
    FOREIGN KEY (FiliereId)       REFERENCES Filieres(Id),
    FOREIGN KEY (NiveauId)        REFERENCES Niveaux(Id)
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Inscriptions_Etudiant_Annee
    ON Inscriptions (EtudiantId, AnneeScolaireId)
    WHERE IsDeleted = 0 AND Statut != 4;