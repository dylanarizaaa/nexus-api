/* =============================================================================
   Nexus · Registro de estudiantes en un programa de créditos
   Script 01: creación de la base de datos y del esquema (SQL Server 2017+ / Azure SQL)
   -----------------------------------------------------------------------------
   Ejecución con sqlcmd (archivo UTF-8):
       sqlcmd -S <servidor> -E -f 65001 -i 01_schema.sql
   Reglas del requerimiento reforzadas por el esquema:
     R4  Cada materia equivale a 3 créditos ........ CK_Subjects_Credits
     R6  Cada materia la dicta un único profesor .... FK_Subjects_Professors
     R7  Sin dos clases con el mismo profesor ....... UX_Enrollments_StudentId_ProfessorId
         (+ FK compuesta (SubjectId, ProfessorId) para que el profesor guardado en la
          inscripción sea siempre el que dicta la materia)
     R5  Máximo 3 materias por estudiante: se valida en el dominio y se protege de
         peticiones concurrentes con el token de concurrencia optimista Students.Version.
   El script es idempotente: puede ejecutarse varias veces sin perder datos.
   ============================================================================= */

IF DB_ID(N'NexusDb') IS NULL
BEGIN
    CREATE DATABASE NexusDb;
END
GO

USE NexusDb;
GO

/* Programas de créditos a los que se adhiere el estudiante (R2) ------------- */
IF OBJECT_ID(N'dbo.CreditPrograms', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CreditPrograms
    (
        Id          INT           NOT NULL,
        Name        NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500) NOT NULL,
        CONSTRAINT PK_CreditPrograms PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UX_CreditPrograms_Name UNIQUE (Name)
    );
END
GO

/* Profesores (R6) ------------------------------------------------------------ */
IF OBJECT_ID(N'dbo.Professors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Professors
    (
        Id        INT           NOT NULL,
        FirstName NVARCHAR(100) NOT NULL,
        LastName  NVARCHAR(100) NOT NULL,
        CONSTRAINT PK_Professors PRIMARY KEY CLUSTERED (Id)
    );
END
GO

/* Materias (R3, R4, R6) ------------------------------------------------------ */
IF OBJECT_ID(N'dbo.Subjects', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Subjects
    (
        Id          INT           NOT NULL,
        Code        NVARCHAR(10)  NOT NULL,
        Name        NVARCHAR(100) NOT NULL,
        Credits     INT           NOT NULL CONSTRAINT DF_Subjects_Credits DEFAULT (3),
        ProfessorId INT           NOT NULL,
        CONSTRAINT PK_Subjects PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UX_Subjects_Code UNIQUE (Code),
        CONSTRAINT AK_Subjects_Id_ProfessorId UNIQUE (Id, ProfessorId),
        CONSTRAINT CK_Subjects_Credits CHECK (Credits = 3),
        CONSTRAINT FK_Subjects_Professors FOREIGN KEY (ProfessorId)
            REFERENCES dbo.Professors (Id)
    );

    CREATE INDEX IX_Subjects_ProfessorId ON dbo.Subjects (ProfessorId);
END
GO

/* Estudiantes (R1, R2) ------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        Id              INT IDENTITY(1, 1) NOT NULL,
        FirstName       NVARCHAR(100)      NOT NULL,
        LastName        NVARCHAR(100)      NOT NULL,
        DocumentNumber  NVARCHAR(20)       NOT NULL,
        Email           NVARCHAR(150)      NOT NULL,
        CreditProgramId INT                NOT NULL,
        CreatedAt       DATETIME2(7)       NOT NULL,
        UpdatedAt       DATETIME2(7)       NOT NULL,
        Version         INT                NOT NULL CONSTRAINT DF_Students_Version DEFAULT (0), -- concurrencia optimista
        CONSTRAINT PK_Students PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UX_Students_Email UNIQUE (Email),
        CONSTRAINT UX_Students_DocumentNumber UNIQUE (DocumentNumber),
        CONSTRAINT FK_Students_CreditPrograms FOREIGN KEY (CreditProgramId)
            REFERENCES dbo.CreditPrograms (Id)
    );

    CREATE INDEX IX_Students_Name ON dbo.Students (LastName, FirstName);
    CREATE INDEX IX_Students_CreditProgramId ON dbo.Students (CreditProgramId);
END
GO

/* Inscripciones estudiante-materia (R5, R7) ---------------------------------- */
IF OBJECT_ID(N'dbo.Enrollments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Enrollments
    (
        StudentId   INT          NOT NULL,
        SubjectId   INT          NOT NULL,
        ProfessorId INT          NOT NULL,
        EnrolledAt  DATETIME2(7) NOT NULL,
        CONSTRAINT PK_Enrollments PRIMARY KEY CLUSTERED (StudentId, SubjectId),
        CONSTRAINT UX_Enrollments_StudentId_ProfessorId UNIQUE (StudentId, ProfessorId),
        CONSTRAINT FK_Enrollments_Students FOREIGN KEY (StudentId)
            REFERENCES dbo.Students (Id) ON DELETE CASCADE,
        CONSTRAINT FK_Enrollments_Subjects FOREIGN KEY (SubjectId, ProfessorId)
            REFERENCES dbo.Subjects (Id, ProfessorId)
    );

    CREATE INDEX IX_Enrollments_SubjectId_ProfessorId ON dbo.Enrollments (SubjectId, ProfessorId);
END
GO
