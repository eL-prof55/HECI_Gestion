-- 0001_Init.sql
-- La table SchemaVersions et la configuration SQLite (foreign_keys, journal_mode, synchronous)
-- sont gérées par MigrationService, en dehors de toute transaction.
-- Règle : aucune instruction de configuration SQLite ni insertion dans SchemaVersions dans un script.

CREATE TABLE IF NOT EXISTS SchemaVersions (
    Version     INTEGER PRIMARY KEY,
    AppliedAt   TEXT    NOT NULL,
    ScriptName  TEXT    NOT NULL
);
