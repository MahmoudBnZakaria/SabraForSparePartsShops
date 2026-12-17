/* =====================================================================================
   Sabra — إصلاحات التقرير (الأداء والبيانات) — سكربت قابل للتشغيل أكثر من مرة
   =====================================================================================

   الملف ده بيحدّث ٤ إجراءات مخزّنة بس، وبستخدم CREATE OR ALTER،
   فآمن إنك تشغّله أكتر من مرة ومن غير ما تمسح أي بيانات.

   البنود:
   - بند ٩٦  sp_Returns_Add            : قفل على القطعة والفاتورة قبل التحقق من كمية المرتجع.
   - بند ٩٧  sp_SalesInvoice_Add       : منع تسجيل مبلغ مدفوع من غير طريقة دفع ونوع حركة خزنة.
   - بند ١٠  sp_Report_TopSellingParts : بارامترات فترة اختيارية للأكثر مبيعًا.
   - بند ٩٨  sp_Inventory_SearchPaged  : ترتيب ثابت (اسم + رقم قطعة) لترقيم صفحات المخزون.

   طريقة التشغيل: افتح SQL Server Management Studio → اختار قاعدة بيانات صبرة →
   افتح الملف ده → Execute.

   ملاحظات:
   - مفيش أي تعديل على الجداول أو البيانات، فمفيش داعي لأي نسخة احتياطية قبل التنفيذ،
     مع إن النسخة الاحتياطية عادة كويسة قبل أي تشغيل.
   - لو نسخة الداتابيز عندك أقدم من الملف ده، شغّل الأول ملفات 02 و 03 زي المعتاد،
     وبعدها الملف ده (أو اتعامل مع 03 الجديد مباشرة).
   - بعد التنفيذ: شغّل database/99_verify.sql للتأكد إن كل الإجراءات موجودة.
===================================================================================== */

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ---------- sp_Returns_Add ---------- */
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


/* ---------- sp_SalesInvoice_Add ---------- */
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

/* ---------- sp_Report_TopSellingParts ---------- */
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

/* ---------- sp_Inventory_SearchPaged ---------- */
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

