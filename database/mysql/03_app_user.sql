-- =============================================================================
--  Script 03 (opcional): usuario de aplicación con privilegios mínimos.
--  Cambia la contraseña antes de usarlo fuera de un entorno local.
-- =============================================================================

CREATE USER IF NOT EXISTS 'nexus_app'@'%' IDENTIFIED BY 'Nexus_App_2026!';
GRANT SELECT, INSERT, UPDATE, DELETE ON nexus_db.* TO 'nexus_app'@'%';
FLUSH PRIVILEGES;
