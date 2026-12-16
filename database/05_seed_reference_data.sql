/* ============================================================
   Sabra for Spare Parts - 05: reference data and the first user
   ------------------------------------------------------------
   Run after 03_procedures.sql (and after 04 if you use SQL logins).

   The application will not work on an empty database: every combo box
   (payment methods, movement types, statuses, positions, units ...) is
   filled from these tables, and login needs at least one user.

   The Arabic names below MUST match the constants in
   Sabra_LogicLayer/clsSystemNames.cs. If you rename a value here,
   rename it there too, otherwise the business layer will not find it.

   The script is safe to run more than once: every row is inserted only
   if a row with the same name does not exist yet.
   ============================================================ */
USE [SabraForSparePartsDatabase];
GO
SET NOCOUNT ON;
GO

/* ---------- Employee positions ---------- */
INSERT INTO dbo.Employee_Positions (Position_Name)
SELECT v.Name FROM (VALUES
    (N'مدير النظام'), (N'كاشير'), (N'أمين مخزن'), (N'محاسب'), (N'فني')
) AS v(Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Employee_Positions p WHERE p.Position_Name = v.Name);
GO

/* ---------- Payment methods ---------- */
INSERT INTO dbo.Payment_Methods (Method_Name)
SELECT v.Name FROM (VALUES
    (N'نقدي'), (N'محفظة إلكترونية'), (N'تحويل بنكي'), (N'شيك'), (N'آجل')
) AS v(Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Payment_Methods m WHERE m.Method_Name = v.Name);
GO

/* ---------- Payment status of a sales invoice ---------- */
INSERT INTO dbo.Payment_Status (Status_Name)
SELECT v.Name FROM (VALUES
    (N'مدفوع بالكامل'), (N'مدفوع جزئياً'), (N'آجل')
) AS v(Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Payment_Status s WHERE s.Status_Name = v.Name);
GO

/* ---------- Treasury transaction types ---------- */
INSERT INTO dbo.Transaction_Types (Type_Name)
SELECT v.Name FROM (VALUES
    (N'وارد'), (N'صادر'), (N'تحصيل فاتورة'), (N'سداد مورد'), (N'مصروف'),
    (N'عكس مصروف'), (N'صرف مرتبات'), (N'صرف سلفة'), (N'إيداع يدوي'), (N'سحب يدوي')
) AS v(Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Transaction_Types t WHERE t.Type_Name = v.Name);
GO

/* ---------- Inventory movement types ---------- */
INSERT INTO dbo.Movement_Types (Type_Name)
SELECT v.Name FROM (VALUES
    (N'بيع'), (N'شراء'), (N'مرتجع بيع'), (N'تسوية جرد'), (N'تالف')
) AS v(Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Movement_Types m WHERE m.Type_Name = v.Name);
GO

/* ---------- Returned item status ---------- */
INSERT INTO dbo.Item_Status (Status_Name)
SELECT v.Name FROM (VALUES
    (N'سليمة ترجع للمخزون'), (N'تالفة'), (N'قيد الفحص')
) AS v(Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Item_Status s WHERE s.Status_Name = v.Name);
GO

/* ---------- Employee advance status ---------- */
INSERT INTO dbo.Advance_Status (Status_Name)
SELECT v.Name FROM (VALUES
    (N'قيد الانتظار'), (N'موافق عليها'), (N'مرفوضة'), (N'مسددة'), (N'ملغاة')
) AS v(Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Advance_Status s WHERE s.Status_Name = v.Name);
GO

/* ---------- Purchase order status ---------- */
INSERT INTO dbo.Purchase_Order_Status (Status_Name)
SELECT v.Name FROM (VALUES
    (N'مفتوح'), (N'مستلم جزئياً'), (N'مستلم بالكامل'), (N'ملغي')
) AS v(Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Purchase_Order_Status s WHERE s.Status_Name = v.Name);
GO

/* ---------- Units, categories, brands ---------- */
INSERT INTO dbo.Units (Unit_Name)
SELECT v.Name FROM (VALUES (N'قطعة'), (N'علبة'), (N'طقم'), (N'متر'), (N'لتر'), (N'كيلو')) AS v(Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Units u WHERE u.Unit_Name = v.Name);
GO

INSERT INTO dbo.Categories (Category_Name)
SELECT v.Name FROM (VALUES
    (N'فلاتر'), (N'زيوت'), (N'فرامل'), (N'كهرباء'), (N'تعليق'), (N'محرك'), (N'بودي'), (N'إكسسوارات')
) AS v(Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Categories c WHERE c.Category_Name = v.Name);
GO

INSERT INTO dbo.Brands (Brand_Name, Country)
SELECT v.Name, v.Country FROM (VALUES
    (N'بوش', N'ألمانيا'), (N'NGK', N'اليابان'), (N'مان', N'ألمانيا'),
    (N'تويوتا', N'اليابان'), (N'هيونداي', N'كوريا'), (N'كيا', N'كوريا'),
    (N'فاليو', N'فرنسا'), (N'موبيلي', N'إيطاليا')
) AS v(Name, Country)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Brands b WHERE b.Brand_Name = v.Name);
GO

/* ---------- Customer types ---------- */
INSERT INTO dbo.Customer_Types (Type_Name)
SELECT v.Name FROM (VALUES
    (N'عميل نقدي'), (N'عميل آجل'), (N'ورشة'), (N'شركة')
) AS v(Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Customer_Types c WHERE c.Type_Name = v.Name);
GO

/* ---------- Expense categories ---------- */
INSERT INTO dbo.Expense_Categories (Category_Name)
SELECT v.Name FROM (VALUES
    (N'إيجار'), (N'كهرباء ومياه'), (N'رواتب إدارية'), (N'صيانة'), (N'نقل وشحن'), (N'مصاريف متنوعة')
) AS v(Name)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Expense_Categories c WHERE c.Category_Name = v.Name);
GO

/* ============================================================
   First user: admin / Sabra@2026
   ------------------------------------------------------------
   CHANGE THIS PASSWORD ON THE FIRST LOGIN. Anyone who can read this
   file knows it. The hash below is PBKDF2-SHA256, 100000 iterations,
   in the format the application expects:
       PBKDF2$<iterations>$<base64 salt>$<base64 key>
   To create a different hash, run the application and use
   "تغيير كلمة المرور" from the users screen.
   ============================================================ */
DECLARE @AdminPositionID INT;

SELECT @AdminPositionID = Position_ID
FROM dbo.Employee_Positions WHERE Position_Name = N'مدير النظام';

IF @AdminPositionID IS NULL
BEGIN
    INSERT INTO dbo.Employee_Positions (Position_Name) VALUES (N'مدير النظام');
    SET @AdminPositionID = SCOPE_IDENTITY();
END

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin')
BEGIN
    DECLARE @EmployeeID INT;

    INSERT INTO dbo.Employees
        (Position_ID, Full_Name, Basic_Salary, Hire_Date, Phone_Number, National_ID, Is_Active, Created_At, Updated_At)
    VALUES
        (@AdminPositionID, N'مدير النظام', 0, CAST(GETDATE() AS date), NULL, NULL, 1, GETDATE(), GETDATE());

    SET @EmployeeID = SCOPE_IDENTITY();

    /* 2147483647 = every permission bit set. The users screen can narrow it later. */
    INSERT INTO dbo.Users (Employee_ID, Username, Password_Hash, Is_Active, Created_At, Permissions)
    VALUES (@EmployeeID, N'admin',
            N'PBKDF2$100000$cicjlpq7+Bpuw6KXwEJ2fA==$irK6V+C8Si9bIj9sO0Al9UuOJt1JqDVRhWUVgMHlSQs=',
            1, GETDATE(), 2147483647);
END
GO

PRINT N'Reference data is ready. Log in as admin / Sabra@2026 and change the password.';
GO
