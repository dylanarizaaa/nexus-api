/* =============================================================================
   Script 03 (opcional): login y usuario de aplicación con privilegios mínimos.
   Cambia la contraseña antes de usarlo fuera de un entorno local.
   ============================================================================= */

IF SUSER_ID(N'nexus_app') IS NULL
BEGIN
    CREATE LOGIN nexus_app WITH PASSWORD = N'Nexus_App_2026!', CHECK_POLICY = ON;
END
GO

USE NexusDb;
GO

IF USER_ID(N'nexus_app') IS NULL
BEGIN
    CREATE USER nexus_app FOR LOGIN nexus_app;
END
GO

ALTER ROLE db_datareader ADD MEMBER nexus_app;
ALTER ROLE db_datawriter ADD MEMBER nexus_app;
GO
