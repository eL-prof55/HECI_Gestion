-- 0008_Securite_Utilisateurs_Et_Audit.sql

-- Changement de mot de passe obligatoire et verrouillage après plusieurs échecs
ALTER TABLE Utilisateurs ADD COLUMN DoitChangerMotDePasse INTEGER NOT NULL DEFAULT 0;
ALTER TABLE Utilisateurs ADD COLUMN NombreEchecsConnexion INTEGER NOT NULL DEFAULT 0;
ALTER TABLE Utilisateurs ADD COLUMN VerrouilleJusqua TEXT NULL;

-- Le compte créé par défaut avec le mot de passe "admin123" doit changer de mot de passe
UPDATE Utilisateurs
SET DoitChangerMotDePasse = 1
WHERE NomUtilisateur = 'admin'
  AND MotDePasseHash = '240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9';

-- Journal d'audit immuable : aucune modification ni suppression possible
CREATE TRIGGER IF NOT EXISTS TR_HistoriqueActions_InterdireModification
BEFORE UPDATE ON HistoriqueActions
BEGIN
    SELECT RAISE(ABORT, 'Le journal d''audit ne peut pas être modifié.');
END;

CREATE TRIGGER IF NOT EXISTS TR_HistoriqueActions_InterdireSuppression
BEFORE DELETE ON HistoriqueActions
BEGIN
    SELECT RAISE(ABORT, 'Le journal d''audit ne peut pas être supprimé.');
END;

-- Accélère les recherches de tarif (année + niveau)
CREATE INDEX IF NOT EXISTS IX_TarifsScolarite_Annee_Niveau
    ON TarifsScolarite (AnneeScolaireId, NiveauId);
