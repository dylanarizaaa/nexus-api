-- =============================================================================
--  Script 02: datos de referencia (MySQL 8.0.19+)
--  1 programa de créditos, 5 profesores y 10 materias (2 por profesor, 3 créditos c/u).
--  Idempotente: actualiza los registros si ya existen.
-- =============================================================================

-- El cliente debe enviar UTF-8 para conservar tildes y eñes.
SET NAMES utf8mb4;

USE nexus_db;

INSERT INTO CreditPrograms (Id, Name, Description)
VALUES (1, 'Programa de Créditos Académicos',
        'Programa por créditos: cada materia equivale a 3 créditos y el estudiante puede inscribir hasta 3 materias (9 créditos), sin repetir profesor.') AS new
ON DUPLICATE KEY UPDATE Name = new.Name, Description = new.Description;

INSERT INTO Professors (Id, FirstName, LastName)
VALUES (1, 'Carlos', 'Ramírez'),
       (2, 'Laura',  'Gómez'),
       (3, 'Andrés', 'Torres'),
       (4, 'María',  'Fernández'),
       (5, 'Jorge',  'Herrera') AS new
ON DUPLICATE KEY UPDATE FirstName = new.FirstName, LastName = new.LastName;

INSERT INTO Subjects (Id, Code, Name, Credits, ProfessorId)
VALUES (1,  'MAT101', 'Cálculo Diferencial',          3, 1),
       (2,  'MAT102', 'Álgebra Lineal',               3, 1),
       (3,  'PRG101', 'Fundamentos de Programación',  3, 2),
       (4,  'PRG201', 'Estructuras de Datos',         3, 2),
       (5,  'BDD101', 'Bases de Datos',               3, 3),
       (6,  'ING201', 'Ingeniería de Software',       3, 3),
       (7,  'FIS101', 'Física Mecánica',              3, 4),
       (8,  'EST101', 'Probabilidad y Estadística',   3, 4),
       (9,  'RED101', 'Redes de Computadores',        3, 5),
       (10, 'SOP101', 'Sistemas Operativos',          3, 5) AS new
ON DUPLICATE KEY UPDATE Code = new.Code, Name = new.Name, Credits = new.Credits;
