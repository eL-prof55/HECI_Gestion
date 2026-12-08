CREATE TABLE IF NOT EXISTS Utilisateurs (
    Id                  TEXT    PRIMARY KEY,
    NomUtilisateur      TEXT    NOT NULL UNIQUE,
    MotDePasseHash      TEXT    NOT NULL,
    NomComplet          TEXT    NOT NULL,
    Role                TEXT    NOT NULL,
    EstActif            INTEGER NOT NULL DEFAULT 1,
    DerniereConnexion   TEXT    NULL,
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