-- =============================================================================
--  Nexus · Registro de estudiantes en un programa de créditos
--  Script 01: creación de la base de datos y del esquema (MySQL 8.0+)
-- -----------------------------------------------------------------------------
--  Reglas del requerimiento reforzadas por el esquema:
--    R4  Cada materia equivale a 3 créditos ........ CK_Subjects_Credits
--    R6  Cada materia la dicta un único profesor .... FK_Subjects_Professors
--    R7  Sin dos clases con el mismo profesor ....... UX_Enrollments_StudentId_ProfessorId
--        (+ FK compuesta (SubjectId, ProfessorId) para que el profesor guardado en la
--         inscripción sea siempre el que dicta la materia)
--    R5  Máximo 3 materias por estudiante: se valida en el dominio y se protege de
--        peticiones concurrentes con el token de concurrencia optimista Students.Version.
--  El script es idempotente: puede ejecutarse varias veces sin perder datos.
-- =============================================================================

-- El cliente debe enviar UTF-8 para conservar tildes y eñes.
SET NAMES utf8mb4;

CREATE DATABASE IF NOT EXISTS nexus_db
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_0900_ai_ci;

USE nexus_db;

-- Programas de créditos a los que se adhiere el estudiante (R2) -----------------
CREATE TABLE IF NOT EXISTS CreditPrograms (
    Id          INT          NOT NULL,
    Name        VARCHAR(100) NOT NULL,
    Description VARCHAR(500) NOT NULL,
    CONSTRAINT PK_CreditPrograms PRIMARY KEY (Id),
    CONSTRAINT UX_CreditPrograms_Name UNIQUE (Name)
) ENGINE = InnoDB;

-- Profesores (R6) ------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Professors (
    Id        INT          NOT NULL,
    FirstName VARCHAR(100) NOT NULL,
    LastName  VARCHAR(100) NOT NULL,
    CONSTRAINT PK_Professors PRIMARY KEY (Id)
) ENGINE = InnoDB;

-- Materias (R3, R4, R6) ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Subjects (
    Id          INT          NOT NULL,
    Code        VARCHAR(10)  NOT NULL,
    Name        VARCHAR(100) NOT NULL,
    Credits     INT          NOT NULL DEFAULT 3,
    ProfessorId INT          NOT NULL,
    CONSTRAINT PK_Subjects PRIMARY KEY (Id),
    CONSTRAINT UX_Subjects_Code UNIQUE (Code),
    CONSTRAINT AK_Subjects_Id_ProfessorId UNIQUE (Id, ProfessorId),
    CONSTRAINT CK_Subjects_Credits CHECK (Credits = 3),
    INDEX IX_Subjects_ProfessorId (ProfessorId),
    CONSTRAINT FK_Subjects_Professors FOREIGN KEY (ProfessorId)
        REFERENCES Professors (Id) ON DELETE RESTRICT
) ENGINE = InnoDB;

-- Estudiantes (R1, R2) -------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Students (
    Id              INT          NOT NULL AUTO_INCREMENT,
    FirstName       VARCHAR(100) NOT NULL,
    LastName        VARCHAR(100) NOT NULL,
    DocumentNumber  VARCHAR(20)  NOT NULL,
    Email           VARCHAR(150) NOT NULL,
    CreditProgramId INT          NOT NULL,
    CreatedAt       DATETIME(6)  NOT NULL,
    UpdatedAt       DATETIME(6)  NOT NULL,
    Version         INT          NOT NULL DEFAULT 0 COMMENT 'Token de concurrencia optimista',
    CONSTRAINT PK_Students PRIMARY KEY (Id),
    CONSTRAINT UX_Students_Email UNIQUE (Email),
    CONSTRAINT UX_Students_DocumentNumber UNIQUE (DocumentNumber),
    INDEX IX_Students_Name (LastName, FirstName),
    INDEX IX_Students_CreditProgramId (CreditProgramId),
    CONSTRAINT FK_Students_CreditPrograms FOREIGN KEY (CreditProgramId)
        REFERENCES CreditPrograms (Id) ON DELETE RESTRICT
) ENGINE = InnoDB;

-- Inscripciones estudiante-materia (R5, R7) ----------------------------------------
CREATE TABLE IF NOT EXISTS Enrollments (
    StudentId   INT         NOT NULL,
    SubjectId   INT         NOT NULL,
    ProfessorId INT         NOT NULL,
    EnrolledAt  DATETIME(6) NOT NULL,
    CONSTRAINT PK_Enrollments PRIMARY KEY (StudentId, SubjectId),
    CONSTRAINT UX_Enrollments_StudentId_ProfessorId UNIQUE (StudentId, ProfessorId),
    INDEX IX_Enrollments_SubjectId_ProfessorId (SubjectId, ProfessorId),
    CONSTRAINT FK_Enrollments_Students FOREIGN KEY (StudentId)
        REFERENCES Students (Id) ON DELETE CASCADE,
    CONSTRAINT FK_Enrollments_Subjects FOREIGN KEY (SubjectId, ProfessorId)
        REFERENCES Subjects (Id, ProfessorId) ON DELETE RESTRICT
) ENGINE = InnoDB;
