-- =============================================================================
--  Script 04 (opcional): consultas de ejemplo que resuelven los requerimientos
--  8 y 9 directamente en SQL. La API ejecuta consultas equivalentes vía EF Core.
-- =============================================================================

-- El cliente debe enviar UTF-8 para conservar tildes y eñes.
SET NAMES utf8mb4;

USE nexus_db;

-- R8: registros de todos los estudiantes (sin datos personales) -----------------
SELECT  st.Id                                   AS StudentId,
        CONCAT(st.FirstName, ' ', st.LastName)  AS Student,
        cp.Name                                 AS Program,
        su.Code                                 AS SubjectCode,
        su.Name                                 AS Subject,
        CONCAT(pr.FirstName, ' ', pr.LastName)  AS Professor,
        su.Credits
FROM    Students st
JOIN    CreditPrograms cp ON cp.Id = st.CreditProgramId
LEFT JOIN Enrollments en  ON en.StudentId = st.Id
LEFT JOIN Subjects su     ON su.Id = en.SubjectId
LEFT JOIN Professors pr   ON pr.Id = su.ProfessorId
ORDER BY st.LastName, st.FirstName, su.Code;

-- Créditos inscritos por estudiante (máximo 9) ----------------------------------
SELECT  st.Id, CONCAT(st.FirstName, ' ', st.LastName) AS Student,
        COUNT(en.SubjectId) AS Subjects, COALESCE(SUM(su.Credits), 0) AS Credits
FROM    Students st
LEFT JOIN Enrollments en ON en.StudentId = st.Id
LEFT JOIN Subjects su    ON su.Id = en.SubjectId
GROUP BY st.Id, st.FirstName, st.LastName;

-- R9: solo el nombre de los compañeros con los que el estudiante @StudentId
--     comparte cada clase ----------------------------------------------------------
SET @StudentId = 1;

SELECT  su.Code                                 AS SubjectCode,
        su.Name                                 AS Subject,
        CONCAT(cl.FirstName, ' ', cl.LastName)  AS Classmate
FROM    Enrollments mine
JOIN    Subjects su    ON su.Id = mine.SubjectId
JOIN    Enrollments en ON en.SubjectId = mine.SubjectId AND en.StudentId <> mine.StudentId
JOIN    Students cl    ON cl.Id = en.StudentId
WHERE   mine.StudentId = @StudentId
ORDER BY su.Code, cl.FirstName, cl.LastName;
