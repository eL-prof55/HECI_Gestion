-- 0009_Montant_Attendu_Inscription.sql
-- Cahier des charges §14 : le tarif appliqué est conservé dans l'inscription.
-- Les inscriptions existantes restent à NULL : le tarif en vigueur est alors utilisé.

ALTER TABLE Inscriptions ADD COLUMN MontantAttendu INTEGER NULL;

CREATE INDEX IF NOT EXISTS IX_Inscriptions_Annee_Statut
    ON Inscriptions (AnneeScolaireId, Statut);
