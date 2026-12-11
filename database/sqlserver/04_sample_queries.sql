/* =============================================================================
   Script 04 (opcional): consultas de ejemplo que resuelven los requerimientos
   8 y 9 directamente en SQL. La API ejecuta consultas equivalentes vía EF Core.
   ============================================================================= */

USE NexusDb;
GO

/* R8: registros de todos los estudiantes (sin datos personales) ------------- */
SELECT  st.Id                                   AS StudentId,
        CONCAT(st.FirstName, N' ', st.LastName) AS Student,
        cp.Name                                 AS Program,
        su.Code                                 AS SubjectCode,
        su.Name                                 AS Subject,
        CONCAT(pr.FirstName, N' ', pr.LastName) AS Professor,
        su.Credits
FROM    dbo.Students st
JOIN    dbo.CreditPrograms cp ON cp.Id = st.CreditProgramId
LEFT JOIN dbo.Enrollments en  ON en.StudentId = st.Id
LEFT JOIN dbo.Subjects su     ON su.Id = en.SubjectId
LEFT JOIN dbo.Professors pr   ON pr.Id = su.ProfessorId
ORDER BY st.LastName, st.FirstName, su.Code;

/* Créditos inscritos por estudiante (máximo 9) ------------------------------ */
SELECT  st.Id,
        CONCAT(st.FirstName, N' ', st.LastName) AS Student,
        COUNT(en.SubjectId)                     AS Subjects,
        COALESCE(SUM(su.Credits), 0)            AS Credits
FROM    dbo.Students st
LEFT JOIN dbo.Enrollments en ON en.StudentId = st.Id
LEFT JOIN dbo.Subjects su    ON su.Id = en.SubjectId
GROUP BY st.Id, st.FirstName, st.LastName;

/* R9: solo el nombre de los compañeros con los que el estudiante @StudentId
       comparte cada clase ------------------------------------------------------ */
DECLARE @StudentId INT = 1;

SELECT  su.Code                                 AS SubjectCode,
        su.Name                                 AS Subject,
        CONCAT(cl.FirstName, N' ', cl.LastName) AS Classmate
FROM    dbo.Enrollments mine
JOIN    dbo.Subjects su    ON su.Id = mine.SubjectId
JOIN    dbo.Enrollments en ON en.SubjectId = mine.SubjectId AND en.StudentId <> mine.StudentId
JOIN    dbo.Students cl    ON cl.Id = en.StudentId
WHERE   mine.StudentId = @StudentId
ORDER BY su.Code, cl.FirstName, cl.LastName;
GO
