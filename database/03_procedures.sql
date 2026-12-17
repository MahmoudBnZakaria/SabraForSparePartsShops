/* ============================================================
   Sabra for Spare Parts - 03: stored procedures
   ------------------------------------------------------------
   Run after 02_schema.sql.
   Uses CREATE OR ALTER, so it is safe to re-run on an existing database
   after a program update — no need to drop procedures first.
   Stored procedures 120
   ============================================================ */
USE [SabraForSparePartsDatabase];
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
-------------------------------------------------------------------------------------
-- 2.10 sp_Advance_Add : تسجيل تدقيق فقط عند الطلب (لسه معتمدة). التحقق من صحة المبلغ.
-------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_Advance_Add]
    @EmployeeID   INT,
    @Amount       DECIMAL(18,2),
    @AdvanceDate  DATETIME2,
    @StatusID     INT,
    @UserID       INT,
    @NewAdvanceID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @Amount <= 0
    BEGIN
        RAISERROR(N'قيمة السلفة يجب أن تكون أكبر من صفر.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.ADVANCES (Employee_ID, Amount, Advance_Date, Status_ID, Created_At)
        VALUES (@EmployeeID, @Amount, @AdvanceDate, @StatusID, GETDATE());

        SET @NewAdvanceID = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Remarks, New_Value)
        VALUES (N'Advance', @NewAdvanceID, N'Request', @UserID, GETDATE(), N'طلب سلفة جديدة', CAST(@Amount AS NVARCHAR(50)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Advance_GetAll]
    @StatusID   INT = NULL,
    @EmployeeID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT a.*, e.Full_Name AS Employee_Name, appr.Full_Name AS Approver_Name, ads.Status_Name
    FROM dbo.ADVANCES a
    JOIN dbo.EMPLOYEES       e    ON a.Employee_ID = e.Employee_ID
    JOIN dbo.ADVANCE_STATUS  ads  ON a.Status_ID   = ads.Status_ID
    LEFT JOIN dbo.EMPLOYEES  appr ON a.Approved_By = appr.Employee_ID
    WHERE (@StatusID   IS NULL OR a.Status_ID   = @StatusID)
      AND (@EmployeeID IS NULL OR a.Employee_ID = @EmployeeID)
    ORDER BY a.Advance_Date DESC
    OPTION (RECOMPILE);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Advance_Pay]
    @AdvanceID        INT,
    @PaymentMethodID  INT,
    @UserID           INT,
    @NewTransactionID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @EmployeeID INT, @Amount DECIMAL(18,2), @TreasuryID INT, @OldData NVARCHAR(MAX);

        SELECT @EmployeeID = Employee_ID,
               @Amount     = Amount,
               @TreasuryID = Treasury_ID,
               @OldData    = (SELECT Advance_ID, Employee_ID, Amount, Advance_Date, Status_ID, Approved_By, Treasury_ID
                              FROM dbo.ADVANCES WHERE Advance_ID = @AdvanceID
                              FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
        FROM dbo.ADVANCES WITH (UPDLOCK, HOLDLOCK)
        WHERE Advance_ID = @AdvanceID;

        IF @OldData IS NULL
            THROW 50110, N'السلفة غير موجودة.', 1;

        IF @TreasuryID IS NOT NULL
            THROW 50111, N'تم صرف هذه السلفة بالفعل.', 1;

        DECLARE @OutTypeID INT =
            (SELECT TOP (1) Transaction_Type_ID FROM dbo.TRANSACTION_TYPES WHERE Type_Name = N'صرف سلفة');
        IF @OutTypeID IS NULL
            SET @OutTypeID = (SELECT TOP (1) Transaction_Type_ID FROM dbo.TRANSACTION_TYPES WHERE Type_Name = N'صادر');
        IF @OutTypeID IS NULL
            THROW 50112, N'نوع الحركة (صرف سلفة / صادر) غير معرّف في جدول TRANSACTION_TYPES.', 1;

        DECLARE @SignedAmount DECIMAL(18,2) = -@Amount;   -- صرف = خصم من الخزنة
        DECLARE @Notes NVARCHAR(500) = N'صرف سلفة رقم ' + CAST(@AdvanceID AS NVARCHAR(20));
        DECLARE @NewBalance DECIMAL(18,2);

        EXEC dbo.sp_Treasury_Add
             @TransactionTypeID = @OutTypeID,
             @PaymentMethodID   = @PaymentMethodID,
             @SignedAmount      = @SignedAmount,
             @AdvanceID         = @AdvanceID,
             @EmployeeID        = @EmployeeID,
             @CreatedBy         = @UserID,
             @Notes             = @Notes,
             @NewTransactionID  = @NewTransactionID OUTPUT,
             @NewBalance        = @NewBalance OUTPUT;

        UPDATE dbo.ADVANCES SET Treasury_ID = @NewTransactionID WHERE Advance_ID = @AdvanceID;

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG
            (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Amount, Transaction_ID,
             Old_Data, New_Data, Remarks, Host_Name, Application_Name, Session_Login)
        SELECT N'Advance', @AdvanceID, N'PAYMENT', @UserID, GETDATE(), @Amount, @NewTransactionID,
               @OldData,
               (SELECT Advance_ID, Employee_ID, Amount, Advance_Date, Status_ID, Approved_By, Treasury_ID
                FROM dbo.ADVANCES WHERE Advance_ID = @AdvanceID FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
               N'صرف سلفة', HOST_NAME(), APP_NAME(), SUSER_SNAME();

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
-------------------------------------------------------------------------------------
-- 2.11 sp_Advance_UpdateStatus : تحديث حالة السلفة وتسجيل حركة الصرف في الخزينة
-------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_Advance_UpdateStatus]
    @AdvanceID                     INT,
    @NewStatusID                   INT,
    @ApprovedBy                    INT = NULL,
    @UserID                        INT,
    @IsDisbursement                BIT = 0,          -- 1 = الحالة دي معناها صرف فلوس فعلي
    @PaymentMethodID               INT = NULL,
    @DisbursementTransactionTypeID INT = NULL     -- الـ ID بتاع "صرف سلفة" في TRANSACTION_TYPES
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @EmployeeID INT, @Amount DECIMAL(18,2), @AlreadyDisbursed BIT;

        SELECT @EmployeeID = Employee_ID, 
               @Amount = Amount, 
               @AlreadyDisbursed = CASE WHEN Treasury_ID IS NULL THEN 0 ELSE 1 END
        FROM dbo.ADVANCES WITH (UPDLOCK, ROWLOCK)
        WHERE Advance_ID = @AdvanceID;

        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR(N'السلفة غير موجودة.', 16, 1);
        END

        UPDATE dbo.ADVANCES
        SET Status_ID = @NewStatusID, 
            Approved_By = ISNULL(@ApprovedBy, Approved_By)
        WHERE Advance_ID = @AdvanceID;

        IF @IsDisbursement = 1
        BEGIN
            IF @AlreadyDisbursed = 1
            BEGIN
                RAISERROR(N'تم صرف هذه السلفة بالفعل.', 16, 1);
            END

            IF @PaymentMethodID IS NULL OR @DisbursementTransactionTypeID IS NULL
            BEGIN
                RAISERROR(N'يجب تحديد طريقة الدفع ونوع المعاملة عند صرف السلفة.', 16, 1);
            END

            -- تجهيز المتغيرات قبل استدعاء EXEC لتفادي خطأ بناء الجملة (Incorrect syntax near)
            DECLARE @SignedAmount DECIMAL(18,2) = -@Amount;
            DECLARE @Notes NVARCHAR(200) = N'صرف سلفة رقم ' + CAST(@AdvanceID AS NVARCHAR(20));
            DECLARE @NewTxnID INT, @NewBalance DECIMAL(18,2);

            EXEC dbo.sp_Treasury_Add
                 @TransactionTypeID = @DisbursementTransactionTypeID,
                 @PaymentMethodID   = @PaymentMethodID,
                 @SignedAmount      = @SignedAmount,
                 @AdvanceID         = @AdvanceID,
                 @EmployeeID        = @EmployeeID,
                 @CreatedBy         = @UserID,
                 @Notes             = @Notes,
                 @NewTransactionID  = @NewTxnID OUTPUT,
                 @NewBalance        = @NewBalance OUTPUT;

            UPDATE dbo.ADVANCES SET Treasury_ID = @NewTxnID WHERE Advance_ID = @AdvanceID;
        END

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Remarks)
        VALUES (N'Advance', @AdvanceID, N'StatusUpdate', @UserID, GETDATE(), N'تغيير حالة السلفة');

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_AuditLog_Add]
    @PartID         INT,
    @MovementTypeID INT,
    @QuantityChange INT,
    @UserID         INT,
    @Remarks        NVARCHAR(200) = NULL,
    @NewLogID       INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.AUDIT_LOG (Part_ID, Movement_Type_ID, Quantity_Change, User_ID, Action_Date, Remarks)
    VALUES (@PartID, @MovementTypeID, @QuantityChange, @UserID, GETDATE(), @Remarks);
    SET @NewLogID = CAST(SCOPE_IDENTITY() AS INT);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_AuditLog_GetAll]
    @PartID    INT       = NULL,
    @MovTypeID INT       = NULL,
    @From      DATETIME2 = NULL,   -- شامل
    @To        DATETIME2 = NULL,   -- غير شامل
    @UserID    INT       = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT al.*, i.Part_Name, mt.Type_Name AS Movement_Type_Name, u.Username
    FROM dbo.AUDIT_LOG al
    JOIN dbo.INVENTORY      i  ON al.Part_ID          = i.Part_ID
    JOIN dbo.MOVEMENT_TYPES mt ON al.Movement_Type_ID = mt.Movement_Type_ID
    JOIN dbo.USERS          u  ON al.User_ID          = u.User_ID
    WHERE (@PartID    IS NULL OR al.Part_ID          = @PartID)
      AND (@MovTypeID IS NULL OR al.Movement_Type_ID = @MovTypeID)
      AND (@From      IS NULL OR al.Action_Date      >= @From)
      -- بند ١٣: النهاية غير شاملة (Action_Date < @To)، فاليوم الواحد بيغطي
      -- من 00:00 لآخر لحظة قبله، والحركة اللي عند منتصف الليل بالظبط
      -- بتتحسب على اليوم الجديد مش على اليوم اللي قبله.
      AND (@To        IS NULL OR al.Action_Date      <  @To)
      AND (@UserID    IS NULL OR al.User_ID          = @UserID)
    ORDER BY al.Action_Date DESC
    OPTION (RECOMPILE);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_CarCompatibility_Add]
    @PartID    INT,
    @CarMake   NVARCHAR(50),
    @CarModel  NVARCHAR(50),
    @YearRange NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.CAR_COMPATIBILITY (Part_ID, Car_Make, Car_Model, Year_Range)
    VALUES (@PartID, @CarMake, @CarModel, @YearRange);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_CarCompatibility_Delete]
    @CompatibilityID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.CAR_COMPATIBILITY WHERE Compatibility_ID = @CompatibilityID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_CarCompatibility_GetByPart]
    @PartID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT cc.*, i.Part_Name
    FROM dbo.CAR_COMPATIBILITY cc
    JOIN dbo.INVENTORY i ON cc.Part_ID = i.Part_ID
    WHERE cc.Part_ID = @PartID
    ORDER BY cc.Car_Make, cc.Car_Model;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_CarCompatibility_SearchByCar]
    @Make  NVARCHAR(50),
    @Model NVARCHAR(50),
    @Year  NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT cc.*, i.Part_Name
    FROM dbo.CAR_COMPATIBILITY cc
    JOIN dbo.INVENTORY i ON cc.Part_ID = i.Part_ID
    WHERE cc.Car_Make LIKE N'%' + @Make + N'%'
      AND cc.Car_Model LIKE N'%' + @Model + N'%'
      AND (@Year IS NULL OR cc.Year_Range LIKE N'%' + @Year + N'%')
    ORDER BY i.Part_Name
    OPTION (RECOMPILE);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Customer_Add]
    @CustomerName   NVARCHAR(150),
    @PhoneNumber    NVARCHAR(20)  = NULL,
    @CustomerTypeID INT           = NULL,
    @CreditLimit    DECIMAL(18,2) = 0,
    @NewCustomerID  INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.CUSTOMERS (Customer_Name, Phone_Number,  Customer_Type_ID, Credit_Limit, Total_Balance, Created_At)
    VALUES (@CustomerName, @PhoneNumber, @CustomerTypeID, @CreditLimit, 0, GETDATE());
    SET @NewCustomerID = CAST(SCOPE_IDENTITY() AS INT);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
-------------------------------------------------------------------------------------
-- 2.13 sp_Customer_AdjustBalance : تسجيل كل تعديل يدوي في سجل التدقيق (أهم حاجة
--      يراجعها أي مراجع حسابات - أي تعديل يدوي على رصيد عميل لازم يتسجل مين عمله وليه)
-------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_Customer_AdjustBalance]
    @CustomerID         INT,
    @Delta              DECIMAL(18,2),
    @IsPayment          BIT = 0,
    @EnforceCreditLimit BIT = 1,
    @UserID             INT,
    @Reason             NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @CurrentBalance DECIMAL(18,2), @CreditLimit DECIMAL(18,2);

        SELECT @CurrentBalance = Total_Balance, @CreditLimit = Credit_Limit
        FROM dbo.CUSTOMERS WITH (ROWLOCK, UPDLOCK)
        WHERE Customer_ID = @CustomerID;

        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR(N'The Customer Is Not Exists', 16, 1);
        END

        IF @EnforceCreditLimit = 1 AND @Delta > 0 AND @CreditLimit > 0
           AND (@CurrentBalance + @Delta) > @CreditLimit
        BEGIN
            RAISERROR(N'The transaction exceeds the customer''s allowed credit limit.', 16, 1);
        END

        UPDATE dbo.CUSTOMERS
        SET Total_Balance     = Total_Balance + @Delta,
            Last_Payment_Date = CASE WHEN @IsPayment = 1 THEN GETDATE() ELSE Last_Payment_Date END
        WHERE Customer_ID = @CustomerID;

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Remarks, Old_Value, New_Value)
        VALUES (N'Customer', @CustomerID, N'ManualBalanceAdjust', @UserID, GETDATE(), @Reason,
                CAST(@CurrentBalance AS NVARCHAR(50)), CAST(@CurrentBalance + @Delta AS NVARCHAR(50)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Customer_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT cu.*, ct.Type_Name
    FROM dbo.CUSTOMERS cu
    LEFT JOIN dbo.CUSTOMER_TYPES ct ON cu.Customer_Type_ID = ct.Customer_Type_ID
    ORDER BY cu.Customer_Name;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Customer_GetByID]
    @CustomerID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT cu.*, ct.Type_Name
    FROM dbo.CUSTOMERS cu
    LEFT JOIN dbo.CUSTOMER_TYPES ct ON cu.Customer_Type_ID = ct.Customer_Type_ID
    WHERE cu.Customer_ID = @CustomerID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Customer_Search]
    @Keyword    NVARCHAR(200) = NULL,
    @TypeID     INT           = NULL,
    @DebtFilter NVARCHAR(10)  = NULL   -- 'hasDebt' | 'exceeded' | NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @kw NVARCHAR(202) = N'%' + ISNULL(@Keyword,'') + N'%';
    SELECT cu.*, ct.Type_Name
    FROM dbo.CUSTOMERS cu
    LEFT JOIN dbo.CUSTOMER_TYPES ct ON cu.Customer_Type_ID = ct.Customer_Type_ID
    WHERE (@Keyword IS NULL OR cu.Customer_Name LIKE @kw OR cu.Phone_Number LIKE @kw)
      AND (@TypeID  IS NULL OR cu.Customer_Type_ID = @TypeID)
      AND (
            @DebtFilter IS NULL
         OR (@DebtFilter = 'hasDebt'  AND cu.Total_Balance > 0)
         OR (@DebtFilter = 'exceeded' AND cu.Total_Balance >= cu.Credit_Limit AND cu.Credit_Limit > 0)
          )
    ORDER BY cu.Customer_Name
    OPTION (RECOMPILE);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Customer_Update]
    @CustomerID     INT,
    @CustomerName   NVARCHAR(150),
    @PhoneNumber    NVARCHAR(20)  = NULL,
    @CustomerTypeID INT           = NULL,
    @CreditLimit    DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.CUSTOMERS SET
        Customer_Name    = @CustomerName,
        Phone_Number     = @PhoneNumber,
        Customer_Type_ID = @CustomerTypeID,
        Credit_Limit     = @CreditLimit
    WHERE Customer_ID = @CustomerID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Employee_Activate]  
    @EmployeeID INT  
AS  
BEGIN  
    SET NOCOUNT ON;  
    UPDATE dbo.EMPLOYEES SET Is_Active = 1, Updated_At = GETDATE() WHERE Employee_ID = @EmployeeID;  
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Employee_Add]
    @PositionID   INT,
    @FullName     NVARCHAR(150),
    @BasicSalary  DECIMAL(18,2),
    @HireDate     DATE,
    @PhoneNumber  NVARCHAR(20)  = NULL,
    @NationalID   NVARCHAR(20)  = NULL,
    @IsActive     BIT           = 1,
    @NewEmployeeID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF @NationalID IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.EMPLOYEES WHERE National_ID = @NationalID)
    BEGIN
        RAISERROR(N'The National ID is already registered for another employee.', 16, 1);
        RETURN;
    END

    INSERT INTO dbo.EMPLOYEES (Position_ID, Full_Name, Basic_Salary, Hire_Date, Phone_Number, National_ID, Is_Active, Created_At, Updated_At)
    VALUES (@PositionID, @FullName, @BasicSalary, @HireDate, @PhoneNumber, @NationalID, @IsActive, GETDATE(), GETDATE());

    SET @NewEmployeeID = CAST(SCOPE_IDENTITY() AS INT);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Employee_Deactivate]
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.EMPLOYEES SET Is_Active = 0, Updated_At = GETDATE() WHERE Employee_ID = @EmployeeID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Employee_GetAll]
    @ActiveOnly BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT e.*, ep.Position_Name
    FROM dbo.EMPLOYEES e
    LEFT JOIN dbo.EMPLOYEE_POSITIONS ep ON e.Position_ID = ep.Position_ID
    WHERE (@ActiveOnly = 0 OR e.Is_Active = 1)
    ORDER BY e.Full_Name;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Employee_GetByID]
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT e.*, ep.Position_Name
    FROM dbo.EMPLOYEES e
    LEFT JOIN dbo.EMPLOYEE_POSITIONS ep ON e.Position_ID = ep.Position_ID
    WHERE e.Employee_ID = @EmployeeID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Employee_Search]
    @Keyword NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @kw NVARCHAR(202) = N'%' + @Keyword + N'%';
    SELECT e.*, ep.Position_Name
    FROM dbo.EMPLOYEES e
    LEFT JOIN dbo.EMPLOYEE_POSITIONS ep ON e.Position_ID = ep.Position_ID
    WHERE e.Is_Active = 1
      AND (e.Full_Name LIKE @kw OR e.Phone_Number LIKE @kw OR e.National_ID LIKE @kw)
    ORDER BY e.Full_Name;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Employee_Update]
    @EmployeeID   INT,
    @PositionID   INT,
    @FullName     NVARCHAR(150),
    @BasicSalary  DECIMAL(18,2),
    @HireDate     DATE,
    @PhoneNumber  NVARCHAR(20) = NULL,
    @NationalID   NVARCHAR(20) = NULL,
    @IsActive     BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.EMPLOYEES SET
        Position_ID  = @PositionID,
        Full_Name    = @FullName,
        Basic_Salary = @BasicSalary,
        Hire_Date    = @HireDate,
        Phone_Number = @PhoneNumber,
        National_ID  = @NationalID,
        Is_Active    = @IsActive,
        Updated_At   = GETDATE()
    WHERE Employee_ID = @EmployeeID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
-------------------------------------------------------------------------------------
-- 2.7  sp_Expense_Add : تسجيل تلقائي في الخزينة (خصم فوري) + تدقيق
-------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_Expense_Add]
    @CategoryID               INT,
    @Amount                   DECIMAL(18,2),
    @ExpenseDate              DATETIME2,
    @PaidBy                   INT           = NULL,
    @PaymentMethodID          INT,
    @ExpenseTransactionTypeID INT,   -- الـ ID بتاع "مصروف" في TRANSACTION_TYPES
    @UserID                   INT,
    @Notes                    NVARCHAR(500) = NULL,
    @NewExpenseID             INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @Amount <= 0
    BEGIN
        RAISERROR(N'قيمة المصروف يجب أن تكون أكبر من صفر.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.EXPENSES (Category_ID, Amount, Expense_Date, Paid_By, Notes, Created_At)
        VALUES (@CategoryID, @Amount, @ExpenseDate, @PaidBy, @Notes, GETDATE());

        SET @NewExpenseID = CAST(SCOPE_IDENTITY() AS INT);

        -- تجهيز المتغيرات قبل استدعاء إجراء الخزينة لتفادي خطأ بناء الجملة (Syntax Error)
        DECLARE @SignedAmount DECIMAL(18,2) = -@Amount;
        DECLARE @TreasuryNotes NVARCHAR(500) = ISNULL(@Notes, N'') + N' - مصروف رقم ' + CAST(@NewExpenseID AS NVARCHAR(20));
        DECLARE @NewTxnID INT, @NewBalance DECIMAL(18,2);

        EXEC dbo.sp_Treasury_Add
             @TransactionTypeID = @ExpenseTransactionTypeID,
             @PaymentMethodID   = @PaymentMethodID,
             @SignedAmount      = @SignedAmount,
             @ExpenseID         = @NewExpenseID,
             @EmployeeID        = @PaidBy,
             @CreatedBy         = @UserID,
             @Notes             = @TreasuryNotes,
             @NewTransactionID  = @NewTxnID OUTPUT,
             @NewBalance        = @NewBalance OUTPUT;

        UPDATE dbo.EXPENSES SET Treasury_ID = @NewTxnID WHERE Expense_ID = @NewExpenseID;

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Remarks, New_Value)
        VALUES (N'Expense', @NewExpenseID, N'Create', @UserID, GETDATE(), N'إنشاء مصروف جديد', CAST(@Amount AS NVARCHAR(50)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Expense_Delete]
    @Expense_ID INT,
    @UserID     INT = NULL,
    @Reason     NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /* (B5) الحذف النهائي للمصروف اتشال من الإجراء ده نهائيًا:
       - Treasury_Log.Balance_After رصيد جاري، فحذف صف في وسط السلسلة بيكسّر كل الأرصدة
         اللي بعده للأبد، و fn_Treasury_GetCurrentBalance بترجع رقم غلط.
       - FINANCIAL_AUDIT_LOG.Transaction_ID فيه FK على الخزنة، فأي مصروف اتلغى قبل كده
         كان حذفه بيفشل بـ 547 أصلاً (يعني الإجراء كان مستحيل ينجح عليه).
       - sp_Expense_Void بيعمل الصح: حركة عكسية مربوطة بـ Reversal_Of_Transaction_ID
         + Is_Voided على المصروف + سجل تدقيق.
       فالاستدعاء بقى بيتحوّل لإلغاء. التوقيع القديم (@Expense_ID لوحده) لسه مقبول،
       بس لازم @UserID عشان سجل التدقيق المالي (User_ID NOT NULL) يبقى صح. */

    IF @Expense_ID IS NULL OR @Expense_ID <= 0
        THROW 50060, N'رقم المصروف غير صحيح.', 1;

    IF @UserID IS NULL OR @UserID <= 0
        THROW 50061, N'لازم تحديد المستخدم اللي بيلغي المصروف (@UserID).', 1;

    EXEC dbo.sp_Expense_Void
         @ExpenseID = @Expense_ID,
         @UserID    = @UserID,
         @Reason    = @Reason;
END
GO


SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Expense_GetAll]
    @From       DATETIME2 = NULL,
    @To         DATETIME2 = NULL,
    @CategoryID INT       = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ex.*, ec.Category_Name, e.Full_Name AS Paid_By_Name
    FROM dbo.EXPENSES ex
    JOIN dbo.EXPENSE_CATEGORIES ec ON ex.Category_ID = ec.Category_ID
    LEFT JOIN dbo.EMPLOYEES     e  ON ex.Paid_By     = e.Employee_ID
    WHERE (@From       IS NULL OR ex.Expense_Date >= @From)
      AND (@To         IS NULL OR ex.Expense_Date <= @To)
      AND (@CategoryID IS NULL OR ex.Category_ID   = @CategoryID)
    ORDER BY ex.Expense_Date DESC
    OPTION (RECOMPILE);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Expense_GetByID]
    @ExpenseID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ex.*, ec.Category_Name,
           e.Full_Name  AS Paid_By_Name,
           ev.Full_Name AS Voided_By_Name
    FROM dbo.EXPENSES ex
    JOIN dbo.EXPENSE_CATEGORIES ec ON ex.Category_ID = ec.Category_ID
    LEFT JOIN dbo.EMPLOYEES e  ON ex.Paid_By   = e.Employee_ID
    LEFT JOIN dbo.USERS     u  ON ex.Voided_By = u.User_ID
    LEFT JOIN dbo.EMPLOYEES ev ON u.Employee_ID = ev.Employee_ID
    WHERE ex.Expense_ID = @ExpenseID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
-------------------------------------------------------------------------------------
-- 2.9  sp_Expense_Reverse : عكس مصروف بتسجيل حركة عكسية في الخزينة + تدقيق
-------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_Expense_Reverse]
    @ExpenseID                 INT,
    @ReversalTransactionTypeID INT = NULL,  -- محتفظ بيه للتوقيع بس؛ sp_Expense_Void بيجيب نوع "عكس مصروف" بالاسم
    @UserID                    INT,
    @Reason                    NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    /* (H4) قبل كده كان بيسجّل حركة وارد موجبة وبس: مفيش فحص Is_Voided، ولا ربط
       بـ Reversal_Of_Transaction_ID، ولا علامة على المصروف — فاستدعاءه مرتين كان
       بيرجّع المبلغ مرتين. كمان @PaymentMethodID كان جاي من LEFT JOIN وممكن يكون
       NULL، و sp_Treasury_Add كان بيرمي NOT NULL من غير رسالة مفهومة.
       sp_Expense_Void بيعمل التلاتة صح، فالإجراء ده بقى غلاف عليه. */

    IF @ExpenseID IS NULL OR @ExpenseID <= 0
        THROW 50062, N'رقم المصروف غير صحيح.', 1;

    EXEC dbo.sp_Expense_Void
         @ExpenseID = @ExpenseID,
         @UserID    = @UserID,
         @Reason    = @Reason;
END
GO


SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
-------------------------------------------------------------------------------------
-- 2.8  sp_Expense_Update : ممنوع تغيير المبلغ بعد ما يترحّل في الخزينة (لأن
--      Balance_After في كل الصفوف اللي بعده هيبقى غلط لو غيرنا مبلغ قديم).
--      المسموح: تعديل البيانات الوصفية بس (الفئة / التاريخ / الملاحظات / مين دفع).
--      لو محتاج تصحيح مبلغ مصروف مترحّل: اعمل "عكس" (Reversal) عن طريق مصروف
--      تصحيحي جديد بعلامة سالبة أو موجبة بدل تعديل السجل القديم.
-------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_Expense_Update]
    @ExpenseID   INT,
    @CategoryID  INT,
    @ExpenseDate DATETIME2,
    @PaidBy      INT           = NULL,
    @UserID      INT,
    @Notes       NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.EXPENSES WHERE Expense_ID = @ExpenseID)
        BEGIN
            RAISERROR(N'المصروف غير موجود.', 16, 1);
        END

        UPDATE dbo.EXPENSES SET
            Category_ID  = @CategoryID,
            Expense_Date = @ExpenseDate,
            Paid_By      = @PaidBy,
            Notes        = @Notes
        WHERE Expense_ID = @ExpenseID;

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Remarks)
        VALUES (N'Expense', @ExpenseID, N'Update', @UserID, GETDATE(), N'تعديل بيانات مصروف (بدون تغيير المبلغ)');

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Expense_Void]
    @ExpenseID INT,
    @UserID    INT,
    @Reason    NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Amount DECIMAL(18,2), @OldData NVARCHAR(MAX),
                @OriginalTransactionID INT, @PaymentMethodID INT,
                @InTypeID INT, @NewTransactionID INT, @NewBalance DECIMAL(18,2);

        SELECT @Amount  = Amount,
               @OldData = (SELECT Expense_ID, Category_ID, Amount, Expense_Date, Paid_By, Notes, Is_Voided
                           FROM dbo.EXPENSES WHERE Expense_ID = @ExpenseID
                           FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
        FROM dbo.EXPENSES WITH (UPDLOCK, HOLDLOCK)
        WHERE Expense_ID = @ExpenseID AND Is_Voided = 0;

        IF @OldData IS NULL
            THROW 50020, N'المصروف غير موجود أو تم إلغاؤه من قبل.', 1;

        SELECT TOP (1) @OriginalTransactionID = Transation_ID,
                       @PaymentMethodID       = Payment_Method_ID
        FROM dbo.TREASURY_LOG
        WHERE Expense_ID = @ExpenseID AND Reversal_Of_Transaction_ID IS NULL
        ORDER BY Transation_ID DESC;

        IF @OriginalTransactionID IS NOT NULL
        BEGIN
            SET @InTypeID =
                (SELECT TOP (1) Transaction_Type_ID FROM dbo.TRANSACTION_TYPES WHERE Type_Name = N'عكس مصروف');
            IF @InTypeID IS NULL
                SET @InTypeID = (SELECT TOP (1) Transaction_Type_ID FROM dbo.TRANSACTION_TYPES WHERE Type_Name = N'وارد');
            IF @InTypeID IS NULL
                THROW 50021, N'نوع الحركة (عكس مصروف / وارد) غير معرّف في جدول TRANSACTION_TYPES.', 1;

            DECLARE @ReversalNotes NVARCHAR(500) =
                N'إلغاء مصروف رقم ' + CAST(@ExpenseID AS NVARCHAR(20)) + N' - ' + ISNULL(@Reason, N'');

            EXEC dbo.sp_Treasury_Add
                 @TransactionTypeID       = @InTypeID,
                 @PaymentMethodID         = @PaymentMethodID,
                 @SignedAmount            = @Amount,      -- رجوع المبلغ للخزنة
                 @ExpenseID               = @ExpenseID,
                 @CreatedBy               = @UserID,
                 @Notes                   = @ReversalNotes,
                 @ReversalOfTransactionID = @OriginalTransactionID,
                 @NewTransactionID        = @NewTransactionID OUTPUT,
                 @NewBalance              = @NewBalance OUTPUT;
        END

        UPDATE dbo.EXPENSES
        SET Is_Voided = 1, Voided_At = GETDATE(), Voided_By = @UserID,
            Void_Reason = @Reason, Updated_At = GETDATE()
        WHERE Expense_ID = @ExpenseID;

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG
            (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Amount, Transaction_ID,
             Old_Data, New_Data, Remarks, Host_Name, Application_Name, Session_Login)
        SELECT N'Expense', @ExpenseID, N'VOID', @UserID, GETDATE(), @Amount, @NewTransactionID, @OldData,
               (SELECT Expense_ID, Category_ID, Amount, Expense_Date, Paid_By, Notes, Is_Voided, Voided_At, Voided_By, Void_Reason
                FROM dbo.EXPENSES WHERE Expense_ID = @ExpenseID FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
               COALESCE(@Reason, N'إلغاء مصروف'), HOST_NAME(), APP_NAME(), SUSER_SNAME();

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_FinancialAuditLog_Add]
    @EntityType NVARCHAR(50),
    @EntityID   INT,
    @ActionType NVARCHAR(50),
    @UserID     INT,
    @Remarks    NVARCHAR(500) = NULL,
    @NewLogID   INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.FINANCIAL_AUDIT_LOG
    (
        Entity_Type,
        Entity_ID,
        Action_Type,
        User_ID,
        Action_Date,
        Remarks
    )
    VALUES
    (
        @EntityType,
        @EntityID,
        @ActionType,
        @UserID,
        GETDATE(),
        @Remarks
    );

    SET @NewLogID = CAST(SCOPE_IDENTITY() AS INT);
END;
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
/* ================================================================
   5) COMMON READ REPORT: complete audit trail
   ================================================================ */
CREATE OR ALTER PROCEDURE [dbo].[sp_FinancialAuditLog_GetAll]
    @EntityType NVARCHAR(50) = NULL,
    @EntityID INT = NULL,
    @ActionType NVARCHAR(50) = NULL,
    @UserID INT = NULL,
    @From DATETIME2 = NULL,
    @To DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        fal.Log_ID,
        fal.Entity_Type,
        fal.Entity_ID,
        fal.Action_Type,
        fal.User_ID,
        u.Username,
        e.Full_Name AS User_Full_Name,
        fal.Action_Date,
        fal.Amount,
        fal.Transaction_ID,
        fal.Old_Data,
        fal.New_Data,
        fal.Remarks,
        fal.Host_Name,
        fal.Application_Name,
        fal.Session_Login
    FROM dbo.FINANCIAL_AUDIT_LOG fal
    INNER JOIN dbo.USERS u ON fal.User_ID = u.User_ID
    LEFT JOIN dbo.EMPLOYEES e ON u.Employee_ID = e.Employee_ID
    WHERE (@EntityType IS NULL OR fal.Entity_Type = @EntityType)
      AND (@EntityID IS NULL OR fal.Entity_ID = @EntityID)
      AND (@ActionType IS NULL OR fal.Action_Type = @ActionType)
      AND (@UserID IS NULL OR fal.User_ID = @UserID)
      AND (@From IS NULL OR fal.Action_Date >= @From)
      AND (@To IS NULL OR fal.Action_Date < DATEADD(DAY, 1, CAST(@To AS DATE)))
    ORDER BY fal.Action_Date DESC, fal.Log_ID DESC;
END;
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_FinancialAuditLog_GetByEntity]
    @EntityType NVARCHAR(50),
    @EntityID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        fal.Log_ID,
        fal.Entity_Type,
        fal.Entity_ID,
        fal.Action_Type,
        fal.User_ID,
        u.Username,
        e.Full_Name AS User_Full_Name,
        fal.Action_Date,
        fal.Amount,
        fal.Transaction_ID,
        fal.Old_Data,
        fal.New_Data,
        fal.Remarks,
        fal.Host_Name,
        fal.Application_Name,
        fal.Session_Login
    FROM dbo.FINANCIAL_AUDIT_LOG fal
    INNER JOIN dbo.USERS u ON fal.User_ID = u.User_ID
    LEFT JOIN dbo.EMPLOYEES e ON u.Employee_ID = e.Employee_ID
    WHERE fal.Entity_Type = @EntityType
      AND fal.Entity_ID = @EntityID
    ORDER BY fal.Action_Date ASC, fal.Log_ID ASC;
END;
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Inventory_Add]
    @Barcode         NVARCHAR(50)  = NULL,
    @TechnicalNumber NVARCHAR(50)  = NULL,
    @PartName        NVARCHAR(200),
    @CategoryID      INT           = NULL,
    @BrandID         INT           = NULL,
    @UnitID          INT           = NULL,
    @PurchasePrice   DECIMAL(18,2),
    @MarkupPercent   DECIMAL(5,2),
    @SellingPrice    DECIMAL(18,2),
    @CurrentStock    INT,
    @MinLimit        INT,
    @CrossRefID      INT           = NULL,
    @SupplierID      INT           = NULL,
    @NewPartID       INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF @Barcode IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.INVENTORY WHERE Barcode = @Barcode AND Is_Deleted = 0)
    BEGIN
        RAISERROR(N'الباركود مستخدم بالفعل لقطعة أخرى.', 16, 1);
        RETURN;
    END

    INSERT INTO dbo.INVENTORY
        (Barcode, Technical_Number, Part_Name, Category_ID, Brand_ID, Unit_ID,
         Purchase_Price, Markup_Percent, Selling_Price, Current_Stock, Min_Limit,
         Cross_Ref_ID, Supplier_ID, Is_Deleted, Created_At, Updated_At)
    VALUES
        (@Barcode, @TechnicalNumber, @PartName, @CategoryID, @BrandID, @UnitID,
         @PurchasePrice, @MarkupPercent, @SellingPrice, @CurrentStock, @MinLimit,
         @CrossRefID, @SupplierID, 0, GETDATE(), GETDATE());

    SET @NewPartID = CAST(SCOPE_IDENTITY() AS INT);

    -- أول سعر بيع بيتسجل كأول سطر في تاريخ الأسعار تلقائيًا
    INSERT INTO dbo.PRICE_HISTORY (Part_ID, Price, Start_Date)
    VALUES (@NewPartID, @SellingPrice, GETDATE());
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
/* ================================================================
   13) INVENTORY financial/audit movements
   ================================================================ */
CREATE OR ALTER PROCEDURE [dbo].[sp_Inventory_AdjustStock]
    @PartID INT,
    @Delta INT,
    @MovementTypeID INT,
    @UserID INT,
    @Remarks NVARCHAR(200)=NULL
AS
BEGIN
    SET NOCOUNT OFF;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        DECLARE @OldStock INT,@OldData NVARCHAR(MAX);
        SELECT @OldStock=Current_Stock,@OldData=(SELECT Part_ID,Part_Name,Purchase_Price,Selling_Price,Current_Stock FROM dbo.INVENTORY WHERE Part_ID=@PartID AND Is_Deleted=0 FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
        FROM dbo.INVENTORY WITH(UPDLOCK,HOLDLOCK) WHERE Part_ID=@PartID AND Is_Deleted=0;
        IF @OldData IS NULL THROW 50140,N'Part does not exist.',1;
        IF @OldStock+@Delta<0 THROW 50141,N'Stock cannot become negative.',1;

        UPDATE dbo.INVENTORY SET Current_Stock=Current_Stock+@Delta,Updated_At=GETDATE() WHERE Part_ID=@PartID;
        INSERT dbo.AUDIT_LOG(Part_ID,Movement_Type_ID,Quantity_Change,User_ID,Action_Date,Remarks) VALUES(@PartID,@MovementTypeID,@Delta,@UserID,GETDATE(),@Remarks);
        INSERT dbo.FINANCIAL_AUDIT_LOG
        (Entity_Type,Entity_ID,Action_Type,User_ID,Action_Date,Amount,Old_Data,New_Data,Remarks,Host_Name,Application_Name,Session_Login)
        VALUES(N'Inventory',@PartID,N'STOCK_ADJUSTMENT',@UserID,GETDATE(),ABS(@Delta),@OldData,
               (SELECT Part_ID,Part_Name,Purchase_Price,Selling_Price,Current_Stock FROM dbo.INVENTORY WHERE Part_ID=@PartID FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
               COALESCE(@Remarks,N'Stock adjustment'),HOST_NAME(),APP_NAME(),SUSER_SNAME());
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Inventory_BarcodeExists]
    @Barcode       NVARCHAR(50),
    @ExcludePartID INT = NULL,
    @Exists        BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT @Exists = CASE WHEN EXISTS (
        SELECT 1 FROM dbo.INVENTORY
        WHERE Barcode = @Barcode AND Is_Deleted = 0
          AND (@ExcludePartID IS NULL OR Part_ID <> @ExcludePartID)
    ) THEN 1 ELSE 0 END;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Inventory_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT i.*, c.Category_Name, b.Brand_Name, u.Unit_Name, s.Supplier_Name
    FROM dbo.INVENTORY i
    LEFT JOIN dbo.CATEGORIES c ON i.Category_ID = c.Category_ID
    LEFT JOIN dbo.BRANDS     b ON i.Brand_ID    = b.Brand_ID
    LEFT JOIN dbo.UNITS      u ON i.Unit_ID     = u.Unit_ID
    LEFT JOIN dbo.SUPPLIERS  s ON i.Supplier_ID = s.Supplier_ID
    WHERE i.Is_Deleted = 0
    ORDER BY i.Part_Name;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Inventory_GetByBarcode]
    @Barcode NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT i.*, c.Category_Name, b.Brand_Name, u.Unit_Name, s.Supplier_Name
    FROM dbo.INVENTORY i
    LEFT JOIN dbo.CATEGORIES c ON i.Category_ID = c.Category_ID
    LEFT JOIN dbo.BRANDS     b ON i.Brand_ID    = b.Brand_ID
    LEFT JOIN dbo.UNITS      u ON i.Unit_ID     = u.Unit_ID
    LEFT JOIN dbo.SUPPLIERS  s ON i.Supplier_ID = s.Supplier_ID
    WHERE i.Is_Deleted = 0 AND i.Barcode = @Barcode;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Inventory_GetByID]
    @PartID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT i.*, c.Category_Name, b.Brand_Name, u.Unit_Name, s.Supplier_Name
    FROM dbo.INVENTORY i
    LEFT JOIN dbo.CATEGORIES c ON i.Category_ID = c.Category_ID
    LEFT JOIN dbo.BRANDS     b ON i.Brand_ID    = b.Brand_ID
    LEFT JOIN dbo.UNITS      u ON i.Unit_ID     = u.Unit_ID
    LEFT JOIN dbo.SUPPLIERS  s ON i.Supplier_ID = s.Supplier_ID
    WHERE i.Is_Deleted = 0 AND i.Part_ID = @PartID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Inventory_Search]
    @Keyword     NVARCHAR(200) = NULL,
    @CategoryID  INT           = NULL,
    @BrandID     INT           = NULL,
    @StockFilter NVARCHAR(10)  = NULL   -- 'low' | 'zero' | NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @kw NVARCHAR(202) = N'%' + ISNULL(@Keyword,'') + N'%';

    SELECT i.*, c.Category_Name, b.Brand_Name, u.Unit_Name, s.Supplier_Name
    FROM dbo.INVENTORY i
    LEFT JOIN dbo.CATEGORIES c ON i.Category_ID = c.Category_ID
    LEFT JOIN dbo.BRANDS     b ON i.Brand_ID    = b.Brand_ID
    LEFT JOIN dbo.UNITS      u ON i.Unit_ID     = u.Unit_ID
    LEFT JOIN dbo.SUPPLIERS  s ON i.Supplier_ID = s.Supplier_ID
    WHERE i.Is_Deleted = 0
      AND (@Keyword    IS NULL OR i.Part_Name LIKE @kw OR i.Barcode LIKE @kw OR i.Technical_Number LIKE @kw)
      AND (@CategoryID IS NULL OR i.Category_ID = @CategoryID)
      AND (@BrandID    IS NULL OR i.Brand_ID    = @BrandID)
      AND (
            @StockFilter IS NULL
         OR (@StockFilter = 'low'  AND i.Current_Stock <= i.Min_Limit AND i.Current_Stock > 0)
         OR (@StockFilter = 'zero' AND i.Current_Stock = 0)
          )
    ORDER BY i.Part_Name
    OPTION (RECOMPILE);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Inventory_SoftDelete]
    @PartID INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.INVENTORY SET Is_Deleted = 1, Updated_At = GETDATE() WHERE Part_ID = @PartID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Inventory_Update]
    @PartID          INT,
    @Barcode         NVARCHAR(50)  = NULL,
    @TechnicalNumber NVARCHAR(50)  = NULL,
    @PartName        NVARCHAR(200),
    @CategoryID      INT           = NULL,
    @BrandID         INT           = NULL,
    @UnitID          INT           = NULL,
    @PurchasePrice   DECIMAL(18,2),
    @MarkupPercent   DECIMAL(5,2),
    @SellingPrice    DECIMAL(18,2),
    @MinLimit        INT,
    @CrossRefID      INT           = NULL,
    @SupplierID      INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Barcode IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.INVENTORY WHERE Barcode = @Barcode AND Is_Deleted = 0 AND Part_ID <> @PartID)
    BEGIN
        RAISERROR(N'The Barcode is already registered for another Part.', 16, 1);
        RETURN;
    END

    UPDATE dbo.INVENTORY SET
        Barcode          = @Barcode,
        Technical_Number = @TechnicalNumber,
        Part_Name        = @PartName,
        Category_ID      = @CategoryID,
        Brand_ID         = @BrandID,
        Unit_ID          = @UnitID,
        Purchase_Price   = @PurchasePrice,
        Markup_Percent   = @MarkupPercent,
        Selling_Price    = @SellingPrice,
        Min_Limit        = @MinLimit,
        Cross_Ref_ID     = @CrossRefID,
        Supplier_ID      = @SupplierID,
        Updated_At       = GETDATE()
    WHERE Part_ID = @PartID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Inventory_UpdatePrice]
    @PartID INT,
    @NewSellingPrice DECIMAL(18,2),
    @UserID INT
AS
BEGIN
    SET NOCOUNT OFF;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        IF @NewSellingPrice<0 THROW 50150,N'Selling price cannot be negative.',1;
        DECLARE @OldData NVARCHAR(MAX);
        SELECT @OldData=(SELECT Part_ID,Purchase_Price,Selling_Price,Markup_Percent FROM dbo.INVENTORY WHERE Part_ID=@PartID AND Is_Deleted=0 FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
        FROM dbo.INVENTORY WITH(UPDLOCK,HOLDLOCK) WHERE Part_ID=@PartID AND Is_Deleted=0;
        IF @OldData IS NULL THROW 50151,N'Part does not exist.',1;

        UPDATE dbo.PRICE_HISTORY SET End_Date=CAST(GETDATE() AS DATE) WHERE Part_ID=@PartID AND End_Date IS NULL;
        INSERT dbo.PRICE_HISTORY(Part_ID,Price,Start_Date) VALUES(@PartID,@NewSellingPrice,CAST(GETDATE() AS DATE));
        UPDATE dbo.INVENTORY SET Selling_Price=@NewSellingPrice,Updated_At=GETDATE() WHERE Part_ID=@PartID;

        INSERT dbo.FINANCIAL_AUDIT_LOG
        (Entity_Type,Entity_ID,Action_Type,User_ID,Action_Date,Amount,Old_Data,New_Data,Remarks,Host_Name,Application_Name,Session_Login)
        VALUES(N'Inventory',@PartID,N'PRICE_CHANGE',@UserID,GETDATE(),@NewSellingPrice,@OldData,
               (SELECT Part_ID,Purchase_Price,Selling_Price,Markup_Percent FROM dbo.INVENTORY WHERE Part_ID=@PartID FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
               N'Selling price changed',HOST_NAME(),APP_NAME(),SUSER_SNAME());
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_AddBrand]
    @Name    NVARCHAR(100),
    @Country NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.BRANDS WHERE Brand_Name = @Name)
    BEGIN
        RAISERROR(N'The brand already exists.', 16, 1);
        RETURN;
    END
    INSERT INTO dbo.BRANDS (Brand_Name, Country) VALUES (@Name, @Country);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_AddCategory]
    @Name NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.CATEGORIES WHERE Category_Name = @Name)
    BEGIN
        RAISERROR(N'The category already exists.', 16, 1);
        RETURN;
    END
    INSERT INTO dbo.CATEGORIES (Category_Name) VALUES (@Name);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_AddExpenseCategory]
    @Name NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.EXPENSE_CATEGORIES WHERE Category_Name = @Name)
    BEGIN
        RAISERROR(N'The category already exists.', 16, 1);
        RETURN;
    END
    INSERT INTO dbo.EXPENSE_CATEGORIES (Category_Name) VALUES (@Name);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_AddPosition]
    @Name NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.EMPLOYEE_POSITIONS WHERE Position_Name = @Name)
    BEGIN
        RAISERROR(N'The position already exists.', 16, 1);
        RETURN;
    END
    INSERT INTO dbo.EMPLOYEE_POSITIONS (Position_Name) VALUES (@Name);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_AddUnit]
    @Name NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.UNITS WHERE Unit_Name = @Name)
    BEGIN
        RAISERROR(N'The Unit already exists.', 16, 1);
        RETURN;
    END
    INSERT INTO dbo.UNITS (Unit_Name) VALUES (@Name);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_GetAllAdvanceStatuses]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Status_ID, Status_Name FROM dbo.ADVANCE_STATUS ORDER BY Status_ID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_GetAllBrands]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Brand_ID, Brand_Name, Country FROM dbo.BRANDS ORDER BY Brand_Name;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_GetAllCategories]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Category_ID, Category_Name FROM dbo.CATEGORIES ORDER BY Category_Name;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_GetAllCustomerTypes]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Customer_Type_ID, Type_Name FROM dbo.CUSTOMER_TYPES ORDER BY Type_Name;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_GetAllExpenseCategories]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Category_ID, Category_Name FROM dbo.EXPENSE_CATEGORIES ORDER BY Category_Name;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_GetAllItemStatuses]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Status_ID, Status_Name FROM dbo.ITEM_STATUS ORDER BY Status_ID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_GetAllMovementTypes]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Movement_Type_ID, Type_Name FROM dbo.MOVEMENT_TYPES ORDER BY Movement_Type_ID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_GetAllPaymentMethods]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Payment_Method_ID, Method_Name
    FROM dbo.PAYMENT_METHODS
    ORDER BY Method_Name;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_GetAllPaymentStatuses]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Status_ID, Status_Name FROM dbo.PAYMENT_STATUS ORDER BY Status_ID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_GetAllPositions]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Position_ID, Position_Name
    FROM dbo.EMPLOYEE_POSITIONS
    ORDER BY Position_Name;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_GetAllPOStatuses]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Status_ID, Status_Name FROM dbo.PURCHASE_ORDER_STATUS ORDER BY Status_ID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_GetAllTransactionTypes]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Transaction_Type_ID, Type_Name FROM dbo.TRANSACTION_TYPES;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Lookup_GetAllUnits]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Unit_ID, Unit_Name FROM dbo.UNITS ORDER BY Unit_Name;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
-------------------------------------------------------------------------------------
-- 2.12 sp_Payroll_Add : تسجيل صرف المرتب في الخزينة تلقائيًا + تدقيق
-------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_Payroll_Add]
    @EmployeeID               INT,
    @AmountPaid               DECIMAL(18,2),
    @Deductions               DECIMAL(18,2) = 0,
    @Bonuses                  DECIMAL(18,2) = 0,
    @PaymentDate              DATETIME2,
    @MonthYear                NVARCHAR(7),
    @PaymentMethodID          INT,
    @PayrollTransactionTypeID INT,   -- الـ ID بتاع "صرف مرتبات" في TRANSACTION_TYPES
    @UserID                   INT,
    @Notes                    NVARCHAR(500) = NULL,
    @NewPayrollID             INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @AmountPaid < 0 OR @Deductions < 0 OR @Bonuses < 0
    BEGIN
        RAISERROR(N'قيم المرتب لا يمكن أن تكون سالبة.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (
            SELECT 1 FROM dbo.PAYROLL WITH (UPDLOCK, HOLDLOCK)
            WHERE Employee_ID = @EmployeeID AND Month_Year = @MonthYear
        )
        BEGIN
            RAISERROR(N'تم صرف مرتب هذا الشهر لهذا الموظف من قبل.', 16, 1);
        END

        INSERT INTO dbo.PAYROLL (Employee_ID, Amount_Paid, Deductions, Bonuses, Payment_Date, Month_Year, Notes, Created_At)
        VALUES (@EmployeeID, @AmountPaid, @Deductions, @Bonuses, @PaymentDate, @MonthYear, @Notes, GETDATE());

        SET @NewPayrollID = CAST(SCOPE_IDENTITY() AS INT);

        DECLARE @NetPaid DECIMAL(18,2) = @AmountPaid - @Deductions + @Bonuses;
        DECLARE @NewTxnID INT, @NewBalance DECIMAL(18,2);

        IF @NetPaid <> 0
        BEGIN
            -- تجهيز القيم الحسابية والنصية في متغيرات قبل استدعاء EXEC
            DECLARE @SignedAmount DECIMAL(18,2) = -@NetPaid;
            DECLARE @TreasuryNotes NVARCHAR(500) = N'صرف مرتب ' + ISNULL(@MonthYear, N'') + N' للموظف رقم ' + CAST(@EmployeeID AS NVARCHAR(20));

            EXEC dbo.sp_Treasury_Add
                 @TransactionTypeID = @PayrollTransactionTypeID,
                 @PaymentMethodID   = @PaymentMethodID,
                 @SignedAmount      = @SignedAmount,
                 @PayrollID         = @NewPayrollID,
                 @EmployeeID        = @EmployeeID,
                 @CreatedBy         = @UserID,
                 @Notes             = @TreasuryNotes,
                 @NewTransactionID  = @NewTxnID OUTPUT,
                 @NewBalance        = @NewBalance OUTPUT;
        END

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Remarks, New_Value)
        VALUES (N'Payroll', @NewPayrollID, N'Create', @UserID, GETDATE(), N'صرف مرتب', CAST(@NetPaid AS NVARCHAR(50)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Payroll_GetAll]
    @MonthYear  NVARCHAR(7) = NULL,
    @EmployeeID INT         = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.*, e.Full_Name
    FROM dbo.PAYROLL p
    JOIN dbo.EMPLOYEES e ON p.Employee_ID = e.Employee_ID
    WHERE (@MonthYear  IS NULL OR p.Month_Year = @MonthYear)
      AND (@EmployeeID IS NULL OR p.Employee_ID = @EmployeeID)
    ORDER BY p.Payment_Date DESC
    OPTION (RECOMPILE);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Payroll_MonthYearExists]
    @EmployeeID INT,
    @MonthYear  NVARCHAR(7),
    @Exists     BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT @Exists = CASE WHEN EXISTS (
        SELECT 1 FROM dbo.PAYROLL WHERE Employee_ID = @EmployeeID AND Month_Year = @MonthYear
    ) THEN 1 ELSE 0 END;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_PriceHistory_AddRecord]
    @PartID    INT,
    @Price     DECIMAL(18,2),
    @StartDate DATETIME2
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.PRICE_HISTORY (Part_ID, Price, Start_Date) VALUES (@PartID, @Price, @StartDate);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_PriceHistory_CloseCurrent]
    @PartID  INT,
    @EndDate DATETIME2
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.PRICE_HISTORY SET End_Date = @EndDate WHERE Part_ID = @PartID AND End_Date IS NULL;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_PriceHistory_GetByPart]
    @PartID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ph.*, i.Part_Name
    FROM dbo.PRICE_HISTORY ph
    JOIN dbo.INVENTORY i ON ph.Part_ID = i.Part_ID
    WHERE ph.Part_ID = @PartID
    ORDER BY ph.Start_Date DESC;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
-------------------------------------------------------------------------------------
-- 2.4  sp_PurchaseOrder_Add : تحقق أقوى + تسجيل تدقيق
-------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_PurchaseOrder_Add]
    @SupplierID INT,
    @EmployeeID INT,
    @OrderDate  DATETIME2,
    @PaidAmount DECIMAL(18,2) = 0,
    @StatusID   INT,
    @UserID     INT,
    @Notes      NVARCHAR(500) = NULL,
    @Details    dbo.PODetailTableType READONLY,
    @NewPOID    INT OUTPUT,
    -- (H2) الدفعة المقدمة لازم تترحّل للخزنة، وده محتاج طريقة دفع ونوع حركة.
    -- اختياريين في آخر التوقيع عشان أي استدعاء قديم (بيبعت @PaidAmount = 0) يفضل شغال زي ما هو.
    @PaymentMethodID          INT = NULL,
    @PaymentTransactionTypeID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM @Details)
    BEGIN
        RAISERROR(N'لا يمكن حفظ أمر شراء بدون أي أصناف.', 16, 1);
        RETURN;
    END

    IF @PaidAmount < 0
    BEGIN
        RAISERROR(N'المبلغ المدفوع لا يمكن أن يكون سالبًا.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @TotalAmount DECIMAL(18,2);
        SELECT @TotalAmount = SUM(Quantity * Unit_Price) FROM @Details;

        IF @PaidAmount > @TotalAmount
            RAISERROR(N'المبلغ المدفوع أكبر من إجمالي أمر الشراء.', 16, 1);

        /* (H2) قبل كده كان الأمر بيتسجل Paid_Amount ورصيد المورد بينقص، والخزنة
           ما بتتلمسش خالص — نفس شكل sp_SalesInvoice_Add:2485-2488. */
        IF @PaidAmount > 0
           AND (   @PaymentMethodID IS NULL OR @PaymentMethodID <= 0
                OR @PaymentTransactionTypeID IS NULL OR @PaymentTransactionTypeID <= 0)
            THROW 50046, N'المبلغ المدفوع مقدمًا أكبر من صفر لازم يكون له طريقة دفع ونوع حركة خزنة، عشان يترحّل للخزنة في نفس المعاملة.', 1;

        INSERT INTO dbo.PURCHASE_ORDERS (Supplier_ID, Employee_ID, Order_Date, Total_Amount, Paid_Amount, Status_ID, Notes, Created_At)
        VALUES (@SupplierID, @EmployeeID, @OrderDate, @TotalAmount, @PaidAmount, @StatusID, @Notes, GETDATE());

        SET @NewPOID = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO dbo.PURCHASE_ORDER_DETAILS (PO_ID, Part_ID, Quantity, Unit_Price)
        SELECT @NewPOID, Part_ID, Quantity, Unit_Price FROM @Details;

        IF (@TotalAmount - @PaidAmount) <> 0
        BEGIN
            UPDATE dbo.SUPPLIERS WITH (ROWLOCK, UPDLOCK)
            SET Supplier_Balance = Supplier_Balance + (@TotalAmount - @PaidAmount)
            WHERE Supplier_ID = @SupplierID;
        END

        -- (H2) ترحيل الدفعة المقدمة للخزنة جوه نفس المعاملة: يا الأمر كله يتسجل يا كله يرجع.
        IF @PaidAmount > 0
        BEGIN
            DECLARE @TreasuryNotes NVARCHAR(500) =
                N'دفعة مقدمة لأمر شراء رقم ' + CAST(@NewPOID AS NVARCHAR(20));
            DECLARE @SignedAmount DECIMAL(18,2) = -@PaidAmount;
            DECLARE @NewTxnID INT, @NewBalance DECIMAL(18,2);

            EXEC dbo.sp_Treasury_Add
                 @TransactionTypeID = @PaymentTransactionTypeID,
                 @PaymentMethodID   = @PaymentMethodID,
                 @SignedAmount      = @SignedAmount,
                 @POID              = @NewPOID,
                 @EmployeeID        = @EmployeeID,
                 @CreatedBy         = @UserID,
                 @Notes             = @TreasuryNotes,
                 @NewTransactionID  = @NewTxnID OUTPUT,
                 @NewBalance        = @NewBalance OUTPUT;
        END

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Remarks, New_Value)
        VALUES (N'PurchaseOrder', @NewPOID, N'Create', @UserID, GETDATE(),
                N'إنشاء أمر شراء جديد', CAST(@TotalAmount AS NVARCHAR(50)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_PurchaseOrder_GetAll]
    @SupplierID INT = NULL,
    @StatusID   INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT po.*, s.Supplier_Name, e.Full_Name AS Employee_Name, pos2.Status_Name
    FROM dbo.PURCHASE_ORDERS po
    JOIN dbo.SUPPLIERS             s    ON po.Supplier_ID = s.Supplier_ID
    JOIN dbo.EMPLOYEES             e    ON po.Employee_ID = e.Employee_ID
    JOIN dbo.PURCHASE_ORDER_STATUS pos2 ON po.Status_ID   = pos2.Status_ID
    WHERE (@SupplierID IS NULL OR po.Supplier_ID = @SupplierID)
      AND (@StatusID   IS NULL OR po.Status_ID   = @StatusID)
    ORDER BY po.Order_Date DESC
    OPTION (RECOMPILE);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_PurchaseOrder_GetByID]
    @POID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT po.*, s.Supplier_Name, e.Full_Name AS Employee_Name, pos2.Status_Name
    FROM dbo.PURCHASE_ORDERS po
    JOIN dbo.SUPPLIERS             s    ON po.Supplier_ID = s.Supplier_ID
    JOIN dbo.EMPLOYEES             e    ON po.Employee_ID = e.Employee_ID
    JOIN dbo.PURCHASE_ORDER_STATUS pos2 ON po.Status_ID   = pos2.Status_ID
    WHERE po.PO_ID = @POID;

    SELECT pod.*, i.Part_Name
    FROM dbo.PURCHASE_ORDER_DETAILS pod
    JOIN dbo.INVENTORY i ON pod.Part_ID = i.Part_ID
    WHERE pod.PO_ID = @POID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
-------------------------------------------------------------------------------------
-- 2.5  sp_PurchaseOrder_Receive : منع الاستلام المزدوج + دعم استلام جزئي + تسجيل تدقيق
-------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_PurchaseOrder_Receive]
    @POID                   INT,
    @ReceivedStatusID       INT,
    @PurchaseMovementTypeID INT,
    @UserID                 INT,
    @ReceivedAt             DATETIME2(7) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @When DATETIME2(7) = ISNULL(@ReceivedAt, SYSDATETIME());

    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (
            SELECT 1 FROM dbo.PURCHASE_ORDERS WITH (UPDLOCK, ROWLOCK)
            WHERE PO_ID = @POID AND Status_ID = @ReceivedStatusID
        )
        BEGIN
            RAISERROR(N'أمر الشراء هذا تم استلامه بالفعل.', 16, 1);
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.PURCHASE_ORDERS WHERE PO_ID = @POID)
        BEGIN
            RAISERROR(N'أمر الشراء غير موجود.', 16, 1);
        END

        UPDATE i
        SET i.Current_Stock = i.Current_Stock + (pod.Quantity - pod.Received_Quantity),
            i.Updated_At     = @When
        FROM dbo.INVENTORY i
        JOIN dbo.PURCHASE_ORDER_DETAILS pod ON pod.Part_ID = i.Part_ID
        WHERE pod.PO_ID = @POID AND pod.Received_Quantity < pod.Quantity;

        INSERT INTO dbo.AUDIT_LOG (Part_ID, Movement_Type_ID, Quantity_Change, User_ID, Action_Date, Remarks)
        SELECT Part_ID, @PurchaseMovementTypeID, (Quantity - Received_Quantity), @UserID, @When,
               N'استلام أمر شراء رقم ' + CAST(@POID AS NVARCHAR(20))
        FROM dbo.PURCHASE_ORDER_DETAILS
        WHERE PO_ID = @POID AND Received_Quantity < Quantity;

        UPDATE dbo.PURCHASE_ORDER_DETAILS
        SET Received_Quantity = Quantity
        WHERE PO_ID = @POID;

        UPDATE dbo.PURCHASE_ORDERS
        SET Status_ID = @ReceivedStatusID, Received_At = @When
        WHERE PO_ID = @POID;

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Remarks)
        VALUES (N'PurchaseOrder', @POID, N'Receive', @UserID, @When, N'استلام بضاعة أمر الشراء');

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-------------------------------------------------------------------------------------
-- 2.5.b  sp_PurchaseOrder_ReceivePartial : استلام الكميات اللي المستخدم كتبها لكل سطر
-------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_PurchaseOrder_ReceivePartial]
    @POID                   INT,
    @PartialStatusID        INT,
    @ReceivedStatusID       INT,
    @PurchaseMovementTypeID INT,
    @UserID                 INT,
    @Lines                  NVARCHAR(MAX),
    @ReceivedAt             DATETIME2(7) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @When DATETIME2(7) = ISNULL(@ReceivedAt, SYSDATETIME());

    IF @Lines IS NULL OR LTRIM(RTRIM(@Lines)) = N'' OR ISJSON(@Lines) <> 1
    BEGIN
        RAISERROR(N'تفاصيل الاستلام غير صحيحة.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.PURCHASE_ORDERS WITH (UPDLOCK, ROWLOCK) WHERE PO_ID = @POID)
        BEGIN
            RAISERROR(N'أمر الشراء غير موجود.', 16, 1);
        END

        IF EXISTS (SELECT 1 FROM dbo.PURCHASE_ORDERS WHERE PO_ID = @POID AND Status_ID = @ReceivedStatusID)
        BEGIN
            RAISERROR(N'أمر الشراء هذا تم استلامه بالفعل.', 16, 1);
        END

        DECLARE @Items TABLE (Part_ID INT PRIMARY KEY, Quantity INT NOT NULL);

        INSERT INTO @Items (Part_ID, Quantity)
        SELECT PartID, SUM(Quantity)
        FROM OPENJSON(@Lines) WITH (PartID INT '$.PartID', Quantity INT '$.Quantity')
        WHERE PartID IS NOT NULL
        GROUP BY PartID;

        IF NOT EXISTS (SELECT 1 FROM @Items)
        BEGIN
            RAISERROR(N'مفيش أي كمية للاستلام.', 16, 1);
        END

        IF EXISTS (SELECT 1 FROM @Items WHERE Quantity <= 0)
        BEGIN
            RAISERROR(N'الكمية لازم تكون أكبر من صفر.', 16, 1);
        END

        IF EXISTS (
            SELECT 1 FROM @Items i
            WHERE NOT EXISTS (
                SELECT 1 FROM dbo.PURCHASE_ORDER_DETAILS d
                WHERE d.PO_ID = @POID AND d.Part_ID = i.Part_ID)
        )
        BEGIN
            RAISERROR(N'فيه صنف مش تابع لأمر الشراء ده.', 16, 1);
        END

        IF EXISTS (
            SELECT 1 FROM @Items i
            JOIN dbo.PURCHASE_ORDER_DETAILS d
              ON d.PO_ID = @POID AND d.Part_ID = i.Part_ID
            WHERE i.Quantity > (d.Quantity - d.Received_Quantity)
        )
        BEGIN
            RAISERROR(N'الكمية المستلمة أكبر من المتبقي في أمر الشراء.', 16, 1);
        END

        UPDATE inv
        SET inv.Current_Stock = inv.Current_Stock + x.Quantity,
            inv.Updated_At    = @When
        FROM dbo.INVENTORY inv
        JOIN @Items x ON x.Part_ID = inv.Part_ID;

        INSERT INTO dbo.AUDIT_LOG (Part_ID, Movement_Type_ID, Quantity_Change, User_ID, Action_Date, Remarks)
        SELECT x.Part_ID, @PurchaseMovementTypeID, x.Quantity, @UserID, @When,
               N'استلام جزئي أمر شراء رقم ' + CAST(@POID AS NVARCHAR(20))
        FROM @Items x;

        UPDATE d
        SET d.Received_Quantity = d.Received_Quantity + x.Quantity
        FROM dbo.PURCHASE_ORDER_DETAILS d
        JOIN @Items x ON x.Part_ID = d.Part_ID
        WHERE d.PO_ID = @POID;

        DECLARE @AllReceived BIT =
            CASE WHEN EXISTS (
                    SELECT 1 FROM dbo.PURCHASE_ORDER_DETAILS
                    WHERE PO_ID = @POID AND Received_Quantity < Quantity)
                 THEN 0 ELSE 1 END;

        UPDATE dbo.PURCHASE_ORDERS
        SET Status_ID   = CASE WHEN @AllReceived = 1 THEN @ReceivedStatusID ELSE @PartialStatusID END,
            Received_At = @When
        WHERE PO_ID = @POID;

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Remarks)
        VALUES (N'PurchaseOrder', @POID,
                CASE WHEN @AllReceived = 1 THEN N'Receive' ELSE N'PartialReceive' END,
                @UserID, @When,
                CASE WHEN @AllReceived = 1 THEN N'استلام بضاعة أمر الشراء'
                     ELSE N'استلام جزئي لأمر الشراء' END);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_PurchaseOrder_UpdatePayment]
    @POID                    INT,
    @AdditionalPaid          DECIMAL(18,2),
    @PaymentMethodID         INT,
    @PaymentTransactionTypeID INT,   -- الـ ID بتاع "سداد مورد" في TRANSACTION_TYPES
    @UserID                  INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @AdditionalPaid <= 0
    BEGIN
        RAISERROR(N'قيمة السداد يجب أن تكون أكبر من صفر.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @SupplierID INT, @TotalAmount DECIMAL(18,2), @CurrentPaid DECIMAL(18,2);

        SELECT @SupplierID  = Supplier_ID,
               @TotalAmount = Total_Amount,
               @CurrentPaid = Paid_Amount
        FROM dbo.PURCHASE_ORDERS WITH (UPDLOCK, ROWLOCK)
        WHERE PO_ID = @POID;

        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR(N'أمر الشراء غير موجود.', 16, 1);
        END

        IF (@CurrentPaid + @AdditionalPaid) > @TotalAmount
        BEGIN
            RAISERROR(N'مبلغ السداد يتجاوز المتبقي على أمر الشراء.', 16, 1);
        END

        UPDATE dbo.PURCHASE_ORDERS 
        SET Paid_Amount = Paid_Amount + @AdditionalPaid 
        WHERE PO_ID = @POID;

        UPDATE dbo.SUPPLIERS WITH (UPDLOCK)
        SET Supplier_Balance = Supplier_Balance - @AdditionalPaid
        WHERE Supplier_ID = @SupplierID;

        -- FIX: Pre-calculate expression variables before EXEC
        DECLARE @Notes NVARCHAR(200) = N'سداد دفعة لأمر شراء رقم ' + CAST(@POID AS NVARCHAR(20));
        DECLARE @SignedAmount DECIMAL(18,2) = -@AdditionalPaid;
        DECLARE @NewTxnID INT, @NewBalance DECIMAL(18,2);

        EXEC dbo.sp_Treasury_Add
             @TransactionTypeID = @PaymentTransactionTypeID,
             @PaymentMethodID   = @PaymentMethodID,
             @SignedAmount      = @SignedAmount,
             @POID              = @POID,
             @CreatedBy         = @UserID,
             @Notes             = @Notes,
             @NewTransactionID  = @NewTxnID OUTPUT,
             @NewBalance        = @NewBalance OUTPUT;

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Remarks, New_Value)
        VALUES (N'PurchaseOrder', @POID, N'PaymentUpdate', @UserID, GETDATE(), N'سداد دفعة للمورد', CAST(@AdditionalPaid AS NVARCHAR(50)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_PurchaseOrder_UpdateStatus]
    @POID        INT,
    @NewStatusID INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.PURCHASE_ORDERS SET Status_ID = @NewStatusID WHERE PO_ID = @POID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
/* ================================================================
   15) REPORT PROCEDURES: reads stay NOCOUNT ON
   ================================================================ */
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_CurrentTreasuryBalance]
AS BEGIN SET NOCOUNT ON; SELECT * FROM dbo.V_Current_Treasury_Balance; END;
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_CustomerStatement]
    @CustomerID INT,
    @From       DATETIME2 = NULL,
    @To         DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.V_Customer_Statement
    WHERE Customer_ID = @CustomerID
      AND (@From IS NULL OR Invoice_Date >= @From)
      AND (@To   IS NULL OR Invoice_Date <= @To)
    ORDER BY Invoice_Date DESC
    OPTION (RECOMPILE);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_CustomersWithDebt]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.V_Customers_With_Debt WHERE Total_Debt > 0 ORDER BY Total_Debt DESC;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_DailyCashFlow] @From DATE=NULL,@To DATE=NULL
AS BEGIN SET NOCOUNT ON; SELECT * FROM dbo.V_Daily_Cash_Flow WHERE (@From IS NULL OR Flow_Date>=@From) AND (@To IS NULL OR Flow_Date<=@To) ORDER BY Flow_Date DESC; END;
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_DailyProfits] @From DATE=NULL,@To DATE=NULL
AS BEGIN SET NOCOUNT ON; SELECT * FROM dbo.V_Daily_Profit WHERE (@From IS NULL OR Sale_Date>=@From) AND (@To IS NULL OR Sale_Date<=@To) ORDER BY Sale_Date DESC; END;
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_DeadStock]
    @MinDaysSinceLastSale INT = 90
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.V_Dead_Stock
    WHERE Last_Sale_Date IS NULL OR Days_Since_Last_Sale >= @MinDaysSinceLastSale
    ORDER BY Stock_Value DESC;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_EmployeeFinancialSummary]
    @EmployeeID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.V_Employee_Financial_Summary
    WHERE (@EmployeeID IS NULL OR Employee_ID = @EmployeeID)
    ORDER BY Full_Name;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_EmployeePerformance]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.V_Employee_Performance ORDER BY Total_Sales DESC;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_FastMovingStock]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.V_Fast_Moving_Stock ORDER BY Avg_Daily_Sales DESC;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_InventoryValuation]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.V_Inventory_Valuation ORDER BY Value_At_Cost DESC;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_InvoiceProfits]
    @From DATETIME2 = NULL,
    @To   DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.V_Invoice_Profit
    WHERE (@From IS NULL OR Date_Time >= @From)
      AND (@To   IS NULL OR Date_Time <= @To)
    ORDER BY Date_Time DESC
    OPTION (RECOMPILE);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_LowStockSuggestions]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.V_Reorder_Suggestion ORDER BY Shortage DESC;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_MonthlyProfits] @Year INT=NULL
AS BEGIN SET NOCOUNT ON; SELECT * FROM dbo.V_Monthly_Profit WHERE (@Year IS NULL OR Month_Year LIKE CONVERT(NVARCHAR(4),@Year)+'%') ORDER BY Month_Year DESC; END;
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_ProfitLoss]
    @Year INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.V_Profit_Loss_Summary
    WHERE (@Year IS NULL OR Period LIKE CONVERT(NVARCHAR(4), @Year) + '%')
    ORDER BY Period DESC;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_SupplierPerformance]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.V_Supplier_Performance ORDER BY Total_Purchased DESC;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_SupplierStatement]
    @SupplierID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.V_Supplier_Statement
    WHERE Supplier_ID = @SupplierID
    ORDER BY Order_Date DESC;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_TopCustomers]
    @Top INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Top) *
    FROM dbo.V_Top_Customers
    ORDER BY Total_Purchases DESC;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Report_TopSellingParts]
    @Top  INT      = 10,
    @From DATETIME2 = NULL,
    @To   DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- من غير فترة: نفس نتيجة العرض القديم (لوحة التحكم بتستدعيها كده).
    IF @From IS NULL AND @To IS NULL
    BEGIN
        SELECT TOP (@Top) *
        FROM dbo.V_Top_Selling_Parts
        ORDER BY Total_Qty_Sold DESC;

        RETURN;
    END

    -- مع فترة: نفس الحساب بس على الفواتير اللي جوه الفترة،
    -- عشان التقرير المالي ما يخلطش أرقام فترتين.
    SELECT TOP (@Top)
        inv.Part_ID,
        inv.Barcode,
        inv.Part_Name,
        c.Category_Name,
        b.Brand_Name,
        SUM(id.Quantity)                                        AS Total_Qty_Sold,
        SUM(id.Line_Total)                                      AS Total_Revenue,
        SUM(id.Quantity * id.Unit_Cost)                         AS Total_Cost,
        SUM(id.Line_Total) - SUM(id.Quantity * id.Unit_Cost)    AS Total_Profit,
        COUNT(DISTINCT id.Invoice_ID)                           AS Invoice_Count,
        inv.Current_Stock,
        inv.Selling_Price,
        MAX(si.Date_Time)                                       AS Last_Sale_Date
    FROM dbo.INVENTORY inv
    INNER JOIN dbo.INVOICE_DETAILS id ON inv.Part_ID = id.Part_ID
    INNER JOIN dbo.SALES_INVOICES si  ON id.Invoice_ID = si.Invoice_ID
    LEFT JOIN dbo.CATEGORIES c ON inv.Category_ID = c.Category_ID
    LEFT JOIN dbo.BRANDS b     ON inv.Brand_ID    = b.Brand_ID
    WHERE inv.Is_Deleted = 0
      AND (@From IS NULL OR si.Date_Time >= @From)
      AND (@To   IS NULL OR si.Date_Time <  DATEADD(DAY, 1, @To))
    GROUP BY
        inv.Part_ID, inv.Barcode, inv.Part_Name,
        c.Category_Name, b.Brand_Name,
        inv.Current_Stock, inv.Selling_Price
    ORDER BY Total_Qty_Sold DESC, inv.Part_ID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
-------------------------------------------------------------------------------------
-- 2.16 sp_Returns_Add : تحقق من الكمية المتاحة للإرجاع + Transaction كامل + تدقيق
--      (كانت بترجع كمية بدون التأكد إنها فعلاً كانت في الفاتورة الأصلية)
-------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_Returns_Add]
    @InvoiceID             INT,
    @PartID                INT,
    @Quantity              INT,
    @Reason                NVARCHAR(250) = NULL,
    @StatusID              INT,
    @ReturnDate            DATETIME2,
    @RestockOnAccept       BIT = 0,
    @AcceptedStatusID      INT = NULL,
    @RestockMovementTypeID INT = NULL,
    @UserID                INT,
    @NewReturnID           INT OUTPUT,
    -- (H3) الأثر المالي بقى جوه نفس المعاملة. قبل كده طبقة الأعمال كانت بتعمل
    -- ٣ استدعاءات منفصلة من غير transaction (مرتجع → تعديل رصيد العميل → رد نقدي)،
    -- فلو التاني أو التالت فشل القطعة بترجع للمخزون والفلوس لأ.
    @RefundCash            BIT = 0,
    @PaymentMethodID       INT = NULL,
    @NewRefundAmount       DECIMAL(18,2) = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @NewRefundAmount = 0;

    IF @Quantity <= 0
    BEGIN
        RAISERROR(N'كمية المرتجع يجب أن تكون أكبر من صفر.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        -- بند ٩٦: قفل ثابت على القطعة والفاتورة قبل أي قراءة.
        -- من غير القفل ده، جلستين بترجع نفس البيع كانوا بيقروا نفس الحالة القديمة
        -- قبل ما أي واحدة تكتب، فالتحقق بيعدي مرتين والمخزون بيزيد زيادة غير صحيحة.
        -- HOLDLOCK بيمسك النطاق لحد نهاية المعاملة، فالتحقق والكتابة بقوا وحدة واحدة.
        DECLARE @LockedPart INT, @LockedInvoice INT;

        SELECT @LockedPart = Part_ID
        FROM dbo.INVENTORY WITH (UPDLOCK, HOLDLOCK)
        WHERE Part_ID = @PartID;

        SELECT @LockedInvoice = Invoice_ID
        FROM dbo.SALES_INVOICES WITH (UPDLOCK, HOLDLOCK)
        WHERE Invoice_ID = @InvoiceID;

        IF @LockedPart IS NULL
            THROW 50050, N'القطعة غير موجودة في المخزون.', 1;

        IF @LockedInvoice IS NULL
            THROW 50051, N'الفاتورة غير موجودة.', 1;

        DECLARE @SoldQty INT, @AlreadyReturnedQty INT;

        SELECT @SoldQty = SUM(Quantity) FROM dbo.INVOICE_DETAILS WHERE Invoice_ID = @InvoiceID AND Part_ID = @PartID;

        SELECT @AlreadyReturnedQty = ISNULL(SUM(Quantity), 0)
        FROM dbo.RETURNS
        WHERE Invoice_ID = @InvoiceID AND Part_ID = @PartID AND Status_ID = @AcceptedStatusID;

        IF @SoldQty IS NULL OR (@AlreadyReturnedQty + @Quantity) > @SoldQty
        BEGIN
            RAISERROR(N'الكمية المطلوب إرجاعها أكبر من الكمية المباعة فعليًا في هذه الفاتورة.', 16, 1);
        END

        INSERT INTO dbo.RETURNS (Invoice_ID, Part_ID, Quantity, Reason, Status_ID, Return_Date, Created_At)
        VALUES (@InvoiceID, @PartID, @Quantity, @Reason, @StatusID, @ReturnDate, GETDATE());

        SET @NewReturnID = CAST(SCOPE_IDENTITY() AS INT);

        IF @RestockOnAccept = 1 AND @StatusID = @AcceptedStatusID
        BEGIN
            UPDATE dbo.INVENTORY WITH (ROWLOCK, UPDLOCK)
            SET Current_Stock = Current_Stock + @Quantity, Updated_At = GETDATE()
            WHERE Part_ID = @PartID;

            IF @RestockMovementTypeID IS NOT NULL
                INSERT INTO dbo.AUDIT_LOG (Part_ID, Movement_Type_ID, Quantity_Change, User_ID, Action_Date, Remarks)
                VALUES (@PartID, @RestockMovementTypeID, @Quantity, @UserID, GETDATE(),
                        N'مرتجع مقبول - رقم ' + CAST(@NewReturnID AS NVARCHAR(20)));
        END

        /* ---- (H3) الأثر المالي، كله جوه نفس المعاملة ---- */
        DECLARE @UnitPrice DECIMAL(12,2), @CustomerID INT, @InvoicePaid DECIMAL(18,2),
                @ReturnValue DECIMAL(18,2), @Balance DECIMAL(18,2), @Delta DECIMAL(18,2);

        SELECT @CustomerID = si.Customer_ID,
               @InvoicePaid = si.Paid_Amount
        FROM dbo.SALES_INVOICES si
        WHERE si.Invoice_ID = @InvoiceID;

        SELECT TOP (1) @UnitPrice = id.Unit_Price
        FROM dbo.INVOICE_DETAILS id
        WHERE id.Invoice_ID = @InvoiceID AND id.Part_ID = @PartID
        ORDER BY id.Detail_ID;

        SET @ReturnValue = ROUND(ISNULL(@Quantity * @UnitPrice, 0), 2);

        -- (1) تخفيض مديونية العميل بقيمة المرتجع، في حدود المديونية الموجودة
        -- (CK_Customers_Balance بيمنع الرصيد السالب)
        IF @CustomerID IS NOT NULL AND @ReturnValue > 0
        BEGIN
            SELECT @Balance = Total_Balance
            FROM dbo.CUSTOMERS WITH (ROWLOCK, UPDLOCK)
            WHERE Customer_ID = @CustomerID;

            IF @Balance IS NOT NULL AND @Balance > 0
            BEGIN
                SET @Delta = CASE WHEN @Balance >= @ReturnValue THEN -@ReturnValue ELSE -@Balance END;

                UPDATE dbo.CUSTOMERS
                SET Total_Balance = Total_Balance + @Delta
                WHERE Customer_ID = @CustomerID;
            END
        END

        -- (2) رد نقدي من الخزنة (اختياري)
        IF @RefundCash = 1
        BEGIN
            IF @PaymentMethodID IS NULL OR @PaymentMethodID <= 0
                THROW 50052, N'رد المبلغ نقدًا محتاج طريقة دفع صحيحة.', 1;

            DECLARE @OutTypeID INT, @AlreadyRefunded DECIMAL(18,2), @Refund DECIMAL(18,2);

            SELECT TOP (1) @OutTypeID = Transaction_Type_ID
            FROM dbo.TRANSACTION_TYPES
            WHERE Type_Name = N'صادر';

            IF @OutTypeID IS NULL
                THROW 50053, N'نوع الحركة (صادر) غير معرّف في جدول TRANSACTION_TYPES.', 1;

            -- اللي اترد فعلاً على نفس الفاتورة، عشان المرتجع التاني مايردّش أكتر من اللي اتدفع
            SELECT @AlreadyRefunded = ISNULL(SUM(-tl.Amount), 0)
            FROM dbo.TREASURY_LOG tl WITH (UPDLOCK, HOLDLOCK)
            WHERE tl.Invoice_ID = @InvoiceID
              AND tl.Amount < 0
              AND tl.Transaction_Type_ID = @OutTypeID;

            SET @Refund = ISNULL(@InvoicePaid, 0) - @AlreadyRefunded;

            IF @ReturnValue < @Refund
                SET @Refund = @ReturnValue;

            SET @Refund = ROUND(ISNULL(@Refund, 0), 2);

            IF @Refund > 0
            BEGIN
                DECLARE @RefundNotes NVARCHAR(500) =
                    N'رد نقدي - مرتجع رقم ' + CAST(@NewReturnID AS NVARCHAR(20)) +
                    N' على فاتورة رقم ' + CAST(@InvoiceID AS NVARCHAR(20));
                DECLARE @SignedRefund DECIMAL(18,2) = -@Refund;
                DECLARE @RefundTxnID INT, @RefundBalance DECIMAL(18,2);

                EXEC dbo.sp_Treasury_Add
                     @TransactionTypeID = @OutTypeID,
                     @PaymentMethodID   = @PaymentMethodID,
                     @SignedAmount      = @SignedRefund,
                     @InvoiceID         = @InvoiceID,
                     @CreatedBy         = @UserID,
                     @Notes             = @RefundNotes,
                     @NewTransactionID  = @RefundTxnID OUTPUT,
                     @NewBalance        = @RefundBalance OUTPUT;

                SET @NewRefundAmount = @Refund;
            END
        END

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG
            (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Amount, Remarks)
        VALUES (N'Return', @NewReturnID, N'Create', @UserID, GETDATE(), @ReturnValue,
                N'تسجيل مرتجع على فاتورة رقم ' + CAST(@InvoiceID AS NVARCHAR(20)) +
                N' - قيمة المرتجع ' + CAST(@ReturnValue AS NVARCHAR(20)) +
                N' - رد نقدي ' + CAST(@NewRefundAmount AS NVARCHAR(20)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Returns_GetAll]
    @From DATETIME2 = NULL,
    @To   DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.*,
        i.Part_Name,
        its.Status_Name,
        c.Customer_Name
    FROM dbo.Returns r
    JOIN dbo.Inventory          i   ON r.Part_ID     = i.Part_ID
    JOIN dbo.Item_Status        its ON r.Status_ID   = its.Status_ID
    LEFT JOIN dbo.Sales_Invoices si ON si.Invoice_ID = r.Invoice_ID
    LEFT JOIN dbo.Customers      c  ON c.Customer_ID = si.Customer_ID
    WHERE (@From IS NULL OR r.Return_Date >= @From)
      AND (@To   IS NULL OR r.Return_Date <= @To)
    ORDER BY r.Return_Date DESC
    OPTION (RECOMPILE);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_SalesInvoice_Add]
    @CustomerID            INT = NULL,
    @EmployeeID            INT,
    @DateTime              DATETIME2,
    @Discount              DECIMAL(18,2) = 0,
    @PaidAmount            DECIMAL(18,2) = 0,
    @PaymentStatusID       INT,
    @SaleMovementTypeID    INT,
    @UserID                INT,
    @PaymentMethodID       INT = NULL,
    @SaleTransactionTypeID INT = NULL,
    @EnforceCreditLimit    BIT = 1,
    @Details               dbo.InvoiceDetailTableType READONLY,
    @NewInvoiceID          INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM @Details)
        THROW 50030, N'لا يمكن حفظ فاتورة بدون أي أصناف.', 1;

    IF @Discount < 0 OR @PaidAmount < 0
        THROW 50031, N'قيم الخصم أو المدفوع لا يمكن أن تكون سالبة.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (
            SELECT 1
            FROM dbo.INVENTORY i WITH (ROWLOCK, UPDLOCK)
            INNER JOIN @Details d ON d.Part_ID = i.Part_ID
            WHERE i.Current_Stock < d.Quantity OR i.Is_Deleted = 1)
            THROW 50032, N'رصيد المخزون غير كافٍ لأحد الأصناف في الفاتورة.', 1;

        IF (SELECT COUNT(*) FROM @Details) <>
           (SELECT COUNT(*) FROM @Details d JOIN dbo.INVENTORY i ON i.Part_ID = d.Part_ID AND i.Is_Deleted = 0)
            THROW 50033, N'أحد الأصناف غير موجود في المخزون.', 1;

        IF EXISTS (SELECT 1 FROM @Details WHERE Quantity <= 0 OR Unit_Price < 0)
            THROW 50034, N'الكمية يجب أن تكون أكبر من صفر والسعر لا يمكن أن يكون سالبًا.', 1;

        DECLARE @TotalAmount DECIMAL(18,2) = (SELECT SUM(Quantity * Unit_Price) FROM @Details);

        IF @Discount > @TotalAmount
            THROW 50035, N'قيمة الخصم أكبر من إجمالي الفاتورة.', 1;

        DECLARE @FinalAmount DECIMAL(18,2) = @TotalAmount - @Discount;

        IF @PaidAmount > @FinalAmount
            THROW 50036, N'المبلغ المدفوع أكبر من صافي الفاتورة.', 1;

        DECLARE @Deferred DECIMAL(18,2) = @FinalAmount - @PaidAmount;

        -- بند ٩٧: مبلغ مدفوع موجب لازم يقابله طريقة دفع ونوع حركة خزنة صالحين.
        -- قبل كده كان ترحيل الخزنة مشروط بوجود المعرّفين، فلو ناقصين الفاتورة بتتسجل
        -- Paid_Amount من غير أي حركة خزنة فعلية — فلوس في الأوراق مش في الخزنة.
        IF @PaidAmount > 0
           AND (   @PaymentMethodID IS NULL OR @PaymentMethodID <= 0
                OR @SaleTransactionTypeID IS NULL OR @SaleTransactionTypeID <= 0)
            THROW 50045, N'المبلغ المدفوع أكبر من صفر لازم يكون له طريقة دفع ونوع حركة خزنة، عشان يترحّل للخزنة في نفس المعاملة.', 1;

        -- بيع آجل بدون عميل = ضياع فلوس، ممنوع
        IF @CustomerID IS NULL AND @Deferred > 0
            THROW 50037, N'لا يمكن تسجيل بيع آجل بدون تحديد عميل.', 1;

        IF @CustomerID IS NOT NULL AND @Deferred > 0 AND @EnforceCreditLimit = 1
        BEGIN
            DECLARE @Balance DECIMAL(18,2), @CreditLimit DECIMAL(18,2);
            SELECT @Balance = Total_Balance, @CreditLimit = Credit_Limit
            FROM dbo.CUSTOMERS WITH (ROWLOCK, UPDLOCK)
            WHERE Customer_ID = @CustomerID;

            IF @Balance IS NULL
                THROW 50038, N'العميل غير موجود.', 1;

            IF @CreditLimit > 0 AND (@Balance + @Deferred) > @CreditLimit
                THROW 50039, N'العميل تجاوز الحد الائتماني المسموح به.', 1;
        END

        INSERT INTO dbo.SALES_INVOICES
            (Customer_ID, Employee_ID, Date_Time, Total_Amount, Discount, Paid_Amount, Payment_Status_ID, Created_At)
        VALUES
            (@CustomerID, @EmployeeID, @DateTime, @TotalAmount, @Discount, @PaidAmount, @PaymentStatusID, GETDATE());

        SET @NewInvoiceID = CAST(SCOPE_IDENTITY() AS INT);

        -- التكلفة بتتثبت وقت البيع من المخزون (مقفول داخل نفس الـ Transaction)
        INSERT INTO dbo.INVOICE_DETAILS (Invoice_ID, Part_ID, Quantity, Unit_Price, Unit_Cost)
        SELECT @NewInvoiceID, d.Part_ID, d.Quantity, d.Unit_Price, i.Purchase_Price
        FROM @Details d
        INNER JOIN dbo.INVENTORY i WITH (ROWLOCK, UPDLOCK) ON i.Part_ID = d.Part_ID;

        UPDATE i
        SET i.Current_Stock = i.Current_Stock - d.Quantity,
            i.Updated_At    = GETDATE()
        FROM dbo.INVENTORY i
        INNER JOIN @Details d ON d.Part_ID = i.Part_ID;

        INSERT INTO dbo.AUDIT_LOG (Part_ID, Movement_Type_ID, Quantity_Change, User_ID, Action_Date, Remarks)
        SELECT Part_ID, @SaleMovementTypeID, -Quantity, @UserID, GETDATE(),
               N'بيع - فاتورة رقم ' + CAST(@NewInvoiceID AS NVARCHAR(20))
        FROM @Details;

        IF @CustomerID IS NOT NULL AND @Deferred <> 0
        BEGIN
            UPDATE dbo.CUSTOMERS WITH (ROWLOCK, UPDLOCK)
            SET Total_Balance = Total_Balance + @Deferred
            WHERE Customer_ID = @CustomerID;
        END

        -- ترحيل المبلغ المحصّل للخزنة. الشرط بقى @PaidAmount > 0 بس،
        -- لأن المعرّفين مضمونين فوق (وإلا الإجراء كان رمى خطأ قبل ما يوصل هنا).
        -- الترحيل جوه نفس المعاملة: لو فشل، الفاتورة كلها بترجع.
        IF @PaidAmount > 0
        BEGIN
            DECLARE @TreasuryNotes NVARCHAR(500) =
                N'تحصيل نقدي عند إصدار فاتورة رقم ' + CAST(@NewInvoiceID AS NVARCHAR(20));
            DECLARE @NewTxnID INT, @NewBalance DECIMAL(18,2);

            EXEC dbo.sp_Treasury_Add
                 @TransactionTypeID = @SaleTransactionTypeID,
                 @PaymentMethodID   = @PaymentMethodID,
                 @SignedAmount      = @PaidAmount,
                 @InvoiceID         = @NewInvoiceID,
                 @EmployeeID        = @EmployeeID,
                 @CreatedBy         = @UserID,
                 @Notes             = @TreasuryNotes,
                 @NewTransactionID  = @NewTxnID OUTPUT,
                 @NewBalance        = @NewBalance OUTPUT;

            IF @CustomerID IS NOT NULL
                UPDATE dbo.CUSTOMERS SET Last_Payment_Date = CAST(GETDATE() AS DATE)
                WHERE Customer_ID = @CustomerID;
        END

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG
            (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Amount, Remarks, New_Value)
        VALUES (N'SalesInvoice', @NewInvoiceID, N'Create', @UserID, GETDATE(), @FinalAmount,
                N'إنشاء فاتورة بيع جديدة', CAST(@FinalAmount AS NVARCHAR(50)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_SalesInvoice_GetAll]
    @From       DATETIME2 = NULL,
    @To         DATETIME2 = NULL,
    @CustomerID INT       = NULL,
    @EmployeeID INT       = NULL,
    @StatusID   INT       = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT si.*,
           ISNULL(cu.Customer_Name, N'عميل نقدي') AS Customer_Name,
           e.Full_Name  AS Employee_Name,
           ps.Status_Name
    FROM dbo.SALES_INVOICES si
    LEFT JOIN dbo.CUSTOMERS      cu ON si.Customer_ID       = cu.Customer_ID
    LEFT JOIN dbo.EMPLOYEES      e  ON si.Employee_ID       = e.Employee_ID
    LEFT JOIN dbo.PAYMENT_STATUS ps ON si.Payment_Status_ID = ps.Status_ID
    WHERE (@From       IS NULL OR si.Date_Time >= @From)
      AND (@To         IS NULL OR si.Date_Time <= DATEADD(SECOND, -1, DATEADD(DAY, 1, @To)))
      AND (@CustomerID IS NULL OR si.Customer_ID = @CustomerID)
      AND (@EmployeeID IS NULL OR si.Employee_ID = @EmployeeID)
      AND (@StatusID   IS NULL OR si.Payment_Status_ID = @StatusID)
    ORDER BY si.Date_Time DESC
    OPTION (RECOMPILE);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_SalesInvoice_GetByID]
    @InvoiceID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT si.*,
           ISNULL(cu.Customer_Name, N'عميل نقدي') AS Customer_Name,
           e.Full_Name  AS Employee_Name,
           ps.Status_Name
    FROM dbo.SALES_INVOICES si
    LEFT JOIN dbo.CUSTOMERS      cu ON si.Customer_ID       = cu.Customer_ID
    LEFT JOIN dbo.EMPLOYEES      e  ON si.Employee_ID       = e.Employee_ID
    LEFT JOIN dbo.PAYMENT_STATUS ps ON si.Payment_Status_ID = ps.Status_ID
    WHERE si.Invoice_ID = @InvoiceID;

    SELECT id.*, i.Part_Name
    FROM dbo.INVOICE_DETAILS id
    JOIN dbo.INVENTORY i ON id.Part_ID = i.Part_ID
    WHERE id.Invoice_ID = @InvoiceID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_SalesInvoice_UpdatePayment]
    @InvoiceID                   INT,
    @AdditionalPaid              DECIMAL(18,2),
    @NewStatusID                 INT,
    @PaymentMethodID             INT,
    @CollectionTransactionTypeID INT,
    @UserID                      INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @AdditionalPaid <= 0
        THROW 50040, N'قيمة الدفعة يجب أن تكون أكبر من صفر.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @CustomerID INT, @FinalAmount DECIMAL(18,2), @CurrentPaid DECIMAL(18,2);

        SELECT @CustomerID  = Customer_ID,
               @FinalAmount = Final_Amount,
               @CurrentPaid = Paid_Amount
        FROM dbo.SALES_INVOICES WITH (UPDLOCK, ROWLOCK)
        WHERE Invoice_ID = @InvoiceID;

        IF @FinalAmount IS NULL
            THROW 50041, N'الفاتورة غير موجودة.', 1;

        IF (@CurrentPaid + @AdditionalPaid) > @FinalAmount
            THROW 50042, N'المبلغ المدفوع يتجاوز المتبقي على الفاتورة.', 1;

        UPDATE dbo.SALES_INVOICES
        SET Paid_Amount = Paid_Amount + @AdditionalPaid,
            Payment_Status_ID = @NewStatusID
        WHERE Invoice_ID = @InvoiceID;

        IF @CustomerID IS NOT NULL
        BEGIN
            UPDATE dbo.CUSTOMERS WITH (UPDLOCK)
            SET Total_Balance     = Total_Balance - @AdditionalPaid,
                Last_Payment_Date = CAST(GETDATE() AS DATE)
            WHERE Customer_ID = @CustomerID;
        END

        DECLARE @Notes NVARCHAR(500) = N'تحصيل دفعة على فاتورة بيع رقم ' + CAST(@InvoiceID AS NVARCHAR(20));
        DECLARE @NewTxnID INT, @NewBalance DECIMAL(18,2);

        EXEC dbo.sp_Treasury_Add
             @TransactionTypeID = @CollectionTransactionTypeID,
             @PaymentMethodID   = @PaymentMethodID,
             @SignedAmount      = @AdditionalPaid,
             @InvoiceID         = @InvoiceID,
             @CreatedBy         = @UserID,
             @Notes             = @Notes,
             @NewTransactionID  = @NewTxnID OUTPUT,
             @NewBalance        = @NewBalance OUTPUT;

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG
            (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Amount, Remarks, New_Value)
        VALUES (N'SalesInvoice', @InvoiceID, N'PaymentUpdate', @UserID, GETDATE(), @AdditionalPaid,
                N'تسجيل دفعة إضافية', CAST(@AdditionalPaid AS NVARCHAR(50)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
-------------------------------------------------------------------------------------
-- 2.15 sp_StaffWallet_AdjustBalance : إضافة Transaction ومنع الرصيد السالب
-------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_StaffWallet_AdjustBalance]
    @EmployeeID INT,
    @Delta      DECIMAL(18,2),
    @UserID     INT,
    @Reason     NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @CurrentBalance DECIMAL(18,2);

        SELECT @CurrentBalance = Current_Balance
        FROM dbo.STAFF_WALLETS WITH (ROWLOCK, UPDLOCK)
        WHERE Employee_ID = @EmployeeID;

        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR(N'لا توجد محفظة لهذا الموظف.', 16, 1);
        END

        IF (@CurrentBalance + @Delta) < 0
        BEGIN
            RAISERROR(N'الرصيد غير كافٍ في محفظة الموظف.', 16, 1);
        END

        UPDATE dbo.STAFF_WALLETS
        SET Current_Balance = Current_Balance + @Delta, Last_Update = GETDATE()
        WHERE Employee_ID = @EmployeeID;

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Remarks, Old_Value, New_Value)
        VALUES (N'StaffWallet', @EmployeeID, N'BalanceAdjust', @UserID, GETDATE(), @Reason,
                CAST(@CurrentBalance AS NVARCHAR(50)), CAST(@CurrentBalance + @Delta AS NVARCHAR(50)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_StaffWallet_Create]
    @EmployeeID   INT,
    @WalletNumber NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.STAFF_WALLETS WHERE Employee_ID = @EmployeeID)
    BEGIN
        RAISERROR(N'يوجد محفظة بالفعل لهذا الموظف.', 16, 1);
        RETURN;
    END
    INSERT INTO dbo.STAFF_WALLETS (Employee_ID, Wallet_Number, Current_Balance, Last_Update)
    VALUES (@EmployeeID, @WalletNumber, 0, GETDATE());
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_StaffWallet_GetByEmployee]
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT sw.*, e.Full_Name
    FROM dbo.STAFF_WALLETS sw
    JOIN dbo.EMPLOYEES e ON sw.Employee_ID = e.Employee_ID
    WHERE sw.Employee_ID = @EmployeeID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Supplier_Add]
    @SupplierName    NVARCHAR(150),
    @ContactPerson   NVARCHAR(100) = NULL,
    @PhoneNumber     NVARCHAR(20)  = NULL,
    @SupplierBalance DECIMAL(18,2) = 0,
    @Address         NVARCHAR(250) = NULL,
    @NewSupplierID   INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.SUPPLIERS (Supplier_Name, Contact_Person, Phone_Number, Supplier_Balance, Address, Created_At)
    VALUES (@SupplierName, @ContactPerson, @PhoneNumber, @SupplierBalance, @Address, GETDATE());
    SET @NewSupplierID = CAST(SCOPE_IDENTITY() AS INT);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
-------------------------------------------------------------------------------------
-- 2.14 sp_Supplier_AdjustBalance : نفس فكرة العميل - Transaction + تدقيق
-------------------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE [dbo].[sp_Supplier_AdjustBalance]
    @SupplierID INT,
    @Delta      DECIMAL(18,2),
    @UserID     INT,
    @Reason     NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @CurrentBalance DECIMAL(18,2);

        SELECT @CurrentBalance = Supplier_Balance
        FROM dbo.SUPPLIERS WITH (ROWLOCK, UPDLOCK)
        WHERE Supplier_ID = @SupplierID;

        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR(N'The Supplier Is not Exists.', 16, 1);
        END

        UPDATE dbo.SUPPLIERS SET Supplier_Balance = Supplier_Balance + @Delta WHERE Supplier_ID = @SupplierID;

        INSERT INTO dbo.FINANCIAL_AUDIT_LOG (Entity_Type, Entity_ID, Action_Type, User_ID, Action_Date, Remarks, Old_Value, New_Value)
        VALUES (N'Supplier', @SupplierID, N'ManualBalanceAdjust', @UserID, GETDATE(), @Reason,
                CAST(@CurrentBalance AS NVARCHAR(50)), CAST(@CurrentBalance + @Delta AS NVARCHAR(50)));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Supplier_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.SUPPLIERS ORDER BY Supplier_Name;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Supplier_GetByID]
    @SupplierID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.SUPPLIERS WHERE Supplier_ID = @SupplierID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Supplier_Search]
    @Keyword NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @kw NVARCHAR(202) = N'%' + @Keyword + N'%';
    SELECT * FROM dbo.SUPPLIERS
    WHERE Supplier_Name LIKE @kw OR Phone_Number LIKE @kw OR Contact_Person LIKE @kw
    ORDER BY Supplier_Name;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Supplier_Update]
    @SupplierID    INT,
    @SupplierName  NVARCHAR(150),
    @ContactPerson NVARCHAR(100) = NULL,
    @PhoneNumber   NVARCHAR(20)  = NULL,
    @Address       NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.SUPPLIERS SET
        Supplier_Name  = @SupplierName,
        Contact_Person = @ContactPerson,
        Phone_Number   = @PhoneNumber,
        Address        = @Address
    WHERE Supplier_ID = @SupplierID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Treasury_Add]
    @TransactionTypeID       INT,
    @PaymentMethodID         INT,
    @SignedAmount            DECIMAL(18,2),        -- موجب = وارد / سالب = صادر
    @InvoiceID               INT = NULL,
    @POID                    INT = NULL,
    @ExpenseID               INT = NULL,
    @PayrollID               INT = NULL,
    @AdvanceID               INT = NULL,
    @EmployeeID              INT = NULL,
    @CreatedBy               INT = NULL,
    @Notes                   NVARCHAR(500) = NULL,
    @ReversalOfTransactionID INT = NULL,           -- جديد: لربط الحركة العكسية بالأصلية
    @NewTransactionID        INT OUTPUT,
    @NewBalance              DECIMAL(18,2) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @SignedAmount = 0
        THROW 50001, N'قيمة الحركة لا يمكن أن تكون صفرًا.', 1;

    DECLARE @OwnTransaction BIT = 0;
    IF @@TRANCOUNT = 0
    BEGIN
        BEGIN TRANSACTION;
        SET @OwnTransaction = 1;
    END

    BEGIN TRY
        DECLARE @LockResult INT;
        EXEC @LockResult = sp_getapplock
             @Resource    = 'TreasuryBalance',
             @LockMode    = 'Exclusive',
             @LockOwner   = 'Transaction',
             @LockTimeout = 10000;

        IF @LockResult < 0
            THROW 50002, N'تعذر الوصول للخزينة حاليًا، حاول مرة أخرى.', 1;

        DECLARE @CurrentBalance DECIMAL(18,2) = dbo.fn_Treasury_GetCurrentBalance();
        SET @NewBalance = @CurrentBalance + @SignedAmount;

        IF @NewBalance < 0
            THROW 50003, N'الرصيد غير كافٍ لإتمام هذه العملية.', 1;

        INSERT INTO dbo.TREASURY_LOG
            (Transaction_Type_ID, Payment_Method_ID, Amount,
             Invoice_ID, PO_ID, Expense_ID, Payroll_ID, Advance_ID, Employee_ID,
             Created_By, Action_Date, Balance_After, Notes, Reversal_Of_Transaction_ID)
        VALUES
            (@TransactionTypeID, @PaymentMethodID, @SignedAmount,
             @InvoiceID, @POID, @ExpenseID, @PayrollID, @AdvanceID, @EmployeeID,
             @CreatedBy, GETDATE(), @NewBalance, @Notes, @ReversalOfTransactionID);

        SET @NewTransactionID = CAST(SCOPE_IDENTITY() AS INT);

        IF @OwnTransaction = 1 COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @OwnTransaction = 1 AND XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_Treasury_GetAll]
    @From     DATETIME2 = NULL,
    @To       DATETIME2 = NULL,
    @TypeID   INT       = NULL,
    @MethodID INT       = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT tl.*, tt.Type_Name, pm.Method_Name
    FROM dbo.TREASURY_LOG tl
    JOIN dbo.TRANSACTION_TYPES tt ON tl.Transaction_Type_ID = tt.Transaction_Type_ID
    JOIN dbo.PAYMENT_METHODS   pm ON tl.Payment_Method_ID   = pm.Payment_Method_ID
    WHERE (@From     IS NULL OR tl.Action_Date >= @From)
      AND (@To       IS NULL OR tl.Action_Date <= @To)
      AND (@TypeID   IS NULL OR tl.Transaction_Type_ID = @TypeID)
      AND (@MethodID IS NULL OR tl.Payment_Method_ID   = @MethodID)
    ORDER BY tl.Action_Date DESC
    OPTION (RECOMPILE);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_User_Add]
    @EmployeeID    INT,
    @Username      NVARCHAR(50),
    @PasswordHash  NVARCHAR(256),
    @IsActive      BIT = 1,
    @Permissions   INT = 0,
    @NewUserID     INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM dbo.USERS
        WHERE Username = @Username
    )
    BEGIN
        RAISERROR(N'The Username already exists.', 16, 1);
        RETURN;
    END;

    INSERT INTO dbo.USERS
    (
        Employee_ID,
        Username,
        Password_Hash,
        Is_Active,
        Created_At,
        Permissions
    )
    VALUES
    (
        @EmployeeID,
        @Username,
        @PasswordHash,
        @IsActive,
        GETDATE(),
        @Permissions
    );

    SET @NewUserID = CAST(SCOPE_IDENTITY() AS INT);
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_User_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.*, e.Full_Name
    FROM dbo.USERS u
    JOIN dbo.EMPLOYEES e ON u.Employee_ID = e.Employee_ID
    ORDER BY u.Username;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_User_GetByEmployeeID]
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.*, e.Full_Name
    FROM dbo.USERS u
    JOIN dbo.EMPLOYEES e ON u.Employee_ID = e.Employee_ID
    WHERE u.Employee_ID = @EmployeeID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_User_GetByID]
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.*, e.Full_Name
    FROM dbo.USERS u
    JOIN dbo.EMPLOYEES e ON u.Employee_ID = e.Employee_ID
    WHERE u.User_ID = @UserID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_User_GetByUsername]
    @Username NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.*, e.Full_Name
    FROM dbo.USERS u
    JOIN dbo.EMPLOYEES e ON u.Employee_ID = e.Employee_ID
    WHERE u.Username = @Username AND u.Is_Active = 1;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_User_SetActive]
    @UserID   INT,
    @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.USERS SET Is_Active = @IsActive WHERE User_ID = @UserID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_User_UpdatePassword]
    @UserID      INT,
    @NewHash     NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.USERS SET Password_Hash = @NewHash WHERE User_ID = @UserID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_User_UpdatePermissions]
    @UserID      INT,
    @Permissions INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.USERS
    SET Permissions = @Permissions
    WHERE User_ID = @UserID;
END
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_User_UsernameExists]
    @Username      NVARCHAR(50),
    @ExcludeUserID INT = NULL,
    @Exists        BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT @Exists = CASE WHEN EXISTS (
        SELECT 1 FROM dbo.USERS
        WHERE Username = @Username
          AND (@ExcludeUserID IS NULL OR User_ID <> @ExcludeUserID)
    ) THEN 1 ELSE 0 END;
END
GO

/* ============================================================
   Added for the client-ready build.
   The compatibility screen lists every record, and there was no
   procedure that returned all of them (only by part / by car).
   ============================================================ */
CREATE OR ALTER PROCEDURE [dbo].[sp_CarCompatibility_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT cc.*, i.Part_Name
    FROM dbo.CAR_COMPATIBILITY cc
    JOIN dbo.INVENTORY i ON cc.Part_ID = i.Part_ID
    ORDER BY i.Part_Name, cc.Car_Make, cc.Car_Model;
END
GO

/* ============================================================
   Added for the client-ready build.
   Server-side search + paging for the inventory list, so the screen
   no longer has to load every part into memory to filter it.
   @TotalCount returns the number of matching rows before paging.
   ============================================================ */
CREATE OR ALTER PROCEDURE [dbo].[sp_Inventory_SearchPaged]
    @Keyword     NVARCHAR(200) = NULL,
    @CategoryID  INT           = NULL,
    @BrandID     INT           = NULL,
    @StockFilter NVARCHAR(10)  = NULL,   -- 'low' | 'zero' | NULL
    @PageNumber  INT           = 1,
    @PageSize    INT           = 50,
    @TotalCount  INT           = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber IS NULL OR @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize   IS NULL OR @PageSize   < 1 SET @PageSize   = 50;
    IF @PageSize   > 500 SET @PageSize = 500;

    DECLARE @kw NVARCHAR(202) = N'%' + ISNULL(@Keyword, N'') + N'%';

    SELECT @TotalCount = COUNT(*)
    FROM dbo.INVENTORY i
    WHERE i.Is_Deleted = 0
      AND (@Keyword IS NULL OR i.Part_Name LIKE @kw OR i.Barcode LIKE @kw OR i.Technical_Number LIKE @kw)
      AND (@CategoryID IS NULL OR i.Category_ID = @CategoryID)
      AND (@BrandID    IS NULL OR i.Brand_ID    = @BrandID)
      AND (
            @StockFilter IS NULL
         OR (@StockFilter = 'low'  AND i.Current_Stock <= i.Min_Limit AND i.Current_Stock > 0)
         OR (@StockFilter = 'zero' AND i.Current_Stock = 0)
          );

    SELECT i.*, c.Category_Name, b.Brand_Name, u.Unit_Name, s.Supplier_Name
    FROM dbo.INVENTORY i
    LEFT JOIN dbo.CATEGORIES c ON i.Category_ID = c.Category_ID
    LEFT JOIN dbo.BRANDS     b ON i.Brand_ID    = b.Brand_ID
    LEFT JOIN dbo.UNITS      u ON i.Unit_ID     = u.Unit_ID
    LEFT JOIN dbo.SUPPLIERS  s ON i.Supplier_ID = s.Supplier_ID
    WHERE i.Is_Deleted = 0
      AND (@Keyword IS NULL OR i.Part_Name LIKE @kw OR i.Barcode LIKE @kw OR i.Technical_Number LIKE @kw)
      AND (@CategoryID IS NULL OR i.Category_ID = @CategoryID)
      AND (@BrandID    IS NULL OR i.Brand_ID    = @BrandID)
      AND (
            @StockFilter IS NULL
         OR (@StockFilter = 'low'  AND i.Current_Stock <= i.Min_Limit AND i.Current_Stock > 0)
         OR (@StockFilter = 'zero' AND i.Current_Stock = 0)
          )
    -- بند ٩٨: ترقيم الصفحات لازم يكون ثابت. الأسماء المتساوية من غير مفتاح فاصل
    -- كانت ممكن تتكرر في صفحة وتغيب من اللي بعدها.
    ORDER BY i.Part_Name, i.Part_ID
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY
    OPTION (RECOMPILE);
END
GO
