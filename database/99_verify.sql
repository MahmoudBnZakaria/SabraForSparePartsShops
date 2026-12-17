/* ============================================================
   Run this after 01, 02, 03 (and 05) to confirm the database is complete.
   Expected: 32 tables, 28 views, 120 stored procedures, 3 functions.
   The row counts at the bottom should all be greater than zero.
   ============================================================ */
USE [SabraForSparePartsDatabase];
GO
SELECT
    (SELECT COUNT(*) FROM sys.tables)     AS Tables,
    (SELECT COUNT(*) FROM sys.views)      AS Views,
    (SELECT COUNT(*) FROM sys.procedures) AS Procedures,
    (SELECT COUNT(*) FROM sys.objects WHERE type IN ('FN','IF','TF')) AS Functions;
GO
SELECT
    (SELECT COUNT(*) FROM dbo.Payment_Methods)       AS PaymentMethods,
    (SELECT COUNT(*) FROM dbo.Payment_Status)        AS PaymentStatuses,
    (SELECT COUNT(*) FROM dbo.Transaction_Types)     AS TransactionTypes,
    (SELECT COUNT(*) FROM dbo.Movement_Types)        AS MovementTypes,
    (SELECT COUNT(*) FROM dbo.Employee_Positions)    AS Positions,
    (SELECT COUNT(*) FROM dbo.Units)                 AS Units,
    (SELECT COUNT(*) FROM dbo.Users)                 AS Users;
GO
