/* ============================================================
   Sabra for Spare Parts - 04: optional SQL login for the application
   ------------------------------------------------------------
   Run after 03_procedures.sql, only if the application will connect
   with SQL Server authentication instead of Windows authentication.

   If the application runs on the same PC as SQL Server, skip this file
   and keep Integrated Security=True in appsettings.json. That is simpler
   and there is no password to manage.

   Steps:
     1. Change the password below.
     2. Run this script.
     3. Put the same user and password in appsettings.json:
          "Server=.;Database=SabraForSparePartsDatabase;User Id=SabraApp;Password=...;TrustServerCertificate=True;"
   ============================================================ */
USE [master];
GO
IF NOT EXISTS (SELECT 1 FROM sys.sql_logins WHERE name = N'SabraApp')
BEGIN
    CREATE LOGIN [SabraApp] WITH PASSWORD = N'ChangeMe_Str0ng!Pass', CHECK_POLICY = ON;
END
GO

USE [SabraForSparePartsDatabase];
GO
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'SabraApp')
BEGIN
    CREATE USER [SabraApp] FOR LOGIN [SabraApp] WITH DEFAULT_SCHEMA = [dbo];
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.database_roles WHERE name = N'db_app_execute')
BEGIN
    CREATE ROLE [db_app_execute];
END
GO
ALTER ROLE [db_app_execute] ADD MEMBER [SabraApp];
GO

/* The application does all its writes through stored procedures, so it
   never needs direct table permissions. Keeping it to EXECUTE means a
   bug in the application cannot rewrite a financial table directly. */
GRANT EXECUTE ON SCHEMA::[dbo] TO [db_app_execute];
GO
GRANT SELECT ON SCHEMA::[dbo] TO [db_app_execute];
GO
