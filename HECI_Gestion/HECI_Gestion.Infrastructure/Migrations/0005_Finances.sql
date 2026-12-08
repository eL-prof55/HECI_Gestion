-- 0005_Finances.sql

CREATE TABLE IF NOT EXISTS TarifsScolarite (
    Id                  TEXT    PRIMARY KEY,
    AnneeScolaireId     TEXT    NOT NULL,
    PantheonId          TEXT    NULL,
    FiliereId           TEXT    NULL,
    NiveauId            TEXT    NOT NULL,
    Montant             INTEGER NOT NULL,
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
    FOREIGN KEY (PantheonId)      REFERENCES Pantheons(Id),
    FOREIGN KEY (FiliereId)       REFERENCES Filieres(Id),
    FOREIGN KEY (NiveauId)        REFERENCES Niveaux(Id)
);

CREATE TABLE IF NOT EXISTS Paiements (
    Id                  TEXT    PRIMARY KEY,
    InscriptionId       TEXT    NOT NULL,
    Montant             INTEGER NOT NULL,
    DatePaiement        TEXT    NOT NULL,
    Reference           TEXT    NULL,
    Commentaire         TEXT    NULL,
    Statut              TEXT    NOT NULL DEFAULT 'Valide',
    AnnulePar           TEXT    NULL,
    MotifAnnulation     TEXT    NULL,
    DateAnnulation      TEXT    NULL,
    CreatedAt           TEXT    NOT NULL,
    CreatedBy           TEXT    NULL,
    UpdatedAt           TEXT    NULL,
    UpdatedBy           TEXT    NULL,
    IsDeleted           INTEGER NOT NULL DEFAULT 0,
    DeletedAt           TEXT    NULL,
    DeletedBy           TEXT    NULL,
    DeleteReason        TEXT    NULL,
    RowVersion          BLOB    NULL,
    FOREIGN KEY (InscriptionId) REFERENCES Inscriptions(Id)
);

CREATE INDEX IF NOT EXISTS IX_Paiements_InscriptionId ON Paiements (InscriptionId);
CREATE INDEX IF NOT EXISTS IX_Paiements_DatePaiement ON Paiements (DatePaiement);