INSERT INTO dbo.Parcs
    (Numero, Nom, Description, Adresse, Capacite, TarifHoraireSemaine, TarifHoraireFinSemaine, PlafondSemaine, PlafondFinSemaine)
VALUES
    (N'ST-01', N'Stationnement Centre-ville', N'Stationnement souterrain, deux niveaux',
     N'125, rue Saint-Germain, Rimouski', 100, 5.00, 3.00, 20.00, 15.00);

INSERT INTO dbo.Gestionnaires (Nom, Courriel, MotDePasse, Matricule, Telephone, Adresse)
VALUES
    (N'Isabelle Morin', N'isabelle.morin@stationnement.exemple', N'Stationnement1',
     N'EMP-0142', N'418 555-0190', N'42, rue de l''Évêché, Rimouski');

INSERT INTO dbo.Abonnements (NumeroCarte, Titulaire, Adresse, Cellulaire, Expiration)
VALUES
    (N'A-3391', N'Camille Bergeron', N'18, avenue des Érables, Rimouski', N'418 555-0148', '2027-03-31'),
    (N'A-0002', N'Luc Tremblay', N'9, rue du Havre, Rimouski', N'418 555-0177', '2020-01-01');
GO
