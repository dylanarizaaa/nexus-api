/* =============================================================================
   Script 02: datos de referencia (SQL Server)
   1 programa de créditos, 5 profesores y 10 materias (2 por profesor, 3 créditos c/u).
   Idempotente: actualiza los registros si ya existen.
       sqlcmd -S <servidor> -E -f 65001 -i 02_seed.sql
   ============================================================================= */

USE NexusDb;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

MERGE dbo.CreditPrograms AS target
USING (VALUES
    (1, N'Programa de Créditos Académicos',
        N'Programa por créditos: cada materia equivale a 3 créditos y el estudiante puede inscribir hasta 3 materias (9 créditos), sin repetir profesor.')
) AS source (Id, Name, Description)
ON target.Id = source.Id
WHEN MATCHED THEN
    UPDATE SET Name = source.Name, Description = source.Description
WHEN NOT MATCHED BY TARGET THEN
    INSERT (Id, Name, Description) VALUES (source.Id, source.Name, source.Description);

MERGE dbo.Professors AS target
USING (VALUES
    (1, N'Carlos', N'Ramírez'),
    (2, N'Laura',  N'Gómez'),
    (3, N'Andrés', N'Torres'),
    (4, N'María',  N'Fernández'),
    (5, N'Jorge',  N'Herrera')
) AS source (Id, FirstName, LastName)
ON target.Id = source.Id
WHEN MATCHED THEN
    UPDATE SET FirstName = source.FirstName, LastName = source.LastName
WHEN NOT MATCHED BY TARGET THEN
    INSERT (Id, FirstName, LastName) VALUES (source.Id, source.FirstName, source.LastName);

MERGE dbo.Subjects AS target
USING (VALUES
    (1,  N'MAT101', N'Cálculo Diferencial',         3, 1),
    (2,  N'MAT102', N'Álgebra Lineal',              3, 1),
    (3,  N'PRG101', N'Fundamentos de Programación', 3, 2),
    (4,  N'PRG201', N'Estructuras de Datos',        3, 2),
    (5,  N'BDD101', N'Bases de Datos',              3, 3),
    (6,  N'ING201', N'Ingeniería de Software',      3, 3),
    (7,  N'FIS101', N'Física Mecánica',             3, 4),
    (8,  N'EST101', N'Probabilidad y Estadística',  3, 4),
    (9,  N'RED101', N'Redes de Computadores',       3, 5),
    (10, N'SOP101', N'Sistemas Operativos',         3, 5)
) AS source (Id, Code, Name, Credits, ProfessorId)
ON target.Id = source.Id
WHEN MATCHED THEN
    UPDATE SET Code = source.Code, Name = source.Name, Credits = source.Credits
WHEN NOT MATCHED BY TARGET THEN
    INSERT (Id, Code, Name, Credits, ProfessorId)
    VALUES (source.Id, source.Code, source.Name, source.Credits, source.ProfessorId);

COMMIT TRANSACTION;
GO
