/* =====================================================================================
   Sabra for Spare Parts — 30_demo_database.sql
   -------------------------------------------------------------------------------------
   بيانات تجريبية كبيرة لتجربة الأداء على جهازك.

   الملف ده مش جزء من التثبيت العادي. شغّله بعد 01 و 02 و 03 و 05 (ويُفضّل بعد 06 و 08
   و 10 و 11 كمان) على قاعدة بيانات فاضية أو على قاعدة بيانات تجريبية تقدر تمسح بياناتها.

   بيولّد (على @Scale = 1):
     - 12 مورد
     - 10 موظفين (غير المستخدم admin اللي موجود أصلاً)
     - 240 صنف
     - 50 عميل
     - 45 أمر شراء باستلام كامل (بتدخل منها كل الكميات للمخزون)
     - 320 فاتورة بيع على 14 شهر
     - 60 مصروف
     - 80 مرتب (8 شهور × 10 موظفين)
     - 15 سلفة (بعضها مصروف من الخزنة)
     - 25 مرتجع
     - 40 تسوية جرد
     - 40 تغيير سعر
     - 300 سطر توافق سيارات
     - حوالي 1,500 حركة مخزون وحوالي 600 حركة خزنة

   عايز تضغط الداتابيز أكتر؟ غيّر @Scale لـ 10 (يبقى 2,400 صنف و 3,200 فاتورة) أو 20.
   الوقت المتوقع على SQL Express محلي: @Scale = 1 في حدود 20-40 ثانية، و@Scale = 10
   في حدود 3-6 دقايق.

   ⚠ تحذير: السكريبت بيمسح كل البيانات التجارية (فواتير، مخزون، عملاء، موردين، خزنة،
   مصروفات، مرتبات، سلف، مرتجعات، سجلات التدقيق) قبل ما يبدأ. المستخدمين والبيانات
   المرجعية بس هما اللي بيفضلوا. متشغّلوش على قاعدة فيها شغل حقيقي.
   ===================================================================================== */

USE [SabraForSparePartsDatabase];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

/* =====================================================================================
   كل المنطق في batch واحد (مفيش GO في النص) عشان متغيّرات الإعدادات تفضل موجودة.
   ===================================================================================== */
DECLARE @Scale          INT           = 1;          -- 1 / 5 / 10 / 20
DECLARE @Months         INT           = 14;         -- طول الفترة الزمنية للفواتير
DECLARE @PartsCount     INT           = 240 * @Scale;
DECLARE @CustomersCount INT           = 50  * @Scale;
DECLARE @SuppliersCount INT           = 12;
DECLARE @EmployeesCount INT           = 10;
DECLARE @POCount        INT           = 45  * @Scale;
DECLARE @InvoiceCount   INT           = 320 * @Scale;
DECLARE @ExpenseCount   INT           = 60  * @Scale;
DECLARE @PayrollMonths  INT           = 8;
DECLARE @AdvanceCount   INT           = 15  * @Scale;
DECLARE @ReturnsCount   INT           = 25  * @Scale;
DECLARE @AdjustCount    INT           = 40  * @Scale;
DECLARE @PriceChangeCount INT         = 40  * @Scale;
DECLARE @CompatCount    INT           = 300 * @Scale;

DECLARE @StartDate DATE = DATEADD(MONTH, -@Months, CAST(GETDATE() AS DATE));
DECLARE @EndDate   DATE = CAST(GETDATE() AS DATE);

IF @Scale > 50
BEGIN
    RAISERROR(N'@Scale أكبر من 50 — السكريبت هياخد وقت طويل جدًا. غيّرها لرقم أصغر.', 16, 1);
    RETURN;
END

/* -------------------------------------------------------------------------------------
   1) تنظيف البيانات التجارية القديمة (بالترتيب اللي بيحترم المفاتيح الأجنبية)
   ------------------------------------------------------------------------------------- */
PRINT N'>>> مسح البيانات التجارية القديمة...';

-- الخزنة مربوطة بالسلف والمصروفات من الاتجاهين، فبنفك الربط ده الأول
UPDATE dbo.ADVANCES SET Treasury_ID = NULL;
UPDATE dbo.EXPENSES SET Treasury_ID = NULL;

DELETE FROM dbo.FINANCIAL_AUDIT_LOG;
DELETE FROM dbo.AUDIT_LOG;
DELETE FROM dbo.RETURNS;
DELETE FROM dbo.TREASURY_LOG;
DELETE FROM dbo.INVOICE_DETAILS;
DELETE FROM dbo.SALES_INVOICES;
DELETE FROM dbo.PURCHASE_ORDER_DETAILS;
DELETE FROM dbo.PURCHASE_ORDERS;
DELETE FROM dbo.EXPENSES;
DELETE FROM dbo.PAYROLL;
DELETE FROM dbo.ADVANCES;
DELETE FROM dbo.STAFF_WALLETS;
DELETE FROM dbo.PRICE_HISTORY;
DELETE FROM dbo.CAR_COMPATIBILITY;
DELETE FROM dbo.CUSTOMERS;
DELETE FROM dbo.INVENTORY;
DELETE FROM dbo.SUPPLIERS;
DELETE FROM dbo.EMPLOYEES WHERE Employee_ID NOT IN (SELECT Employee_ID FROM dbo.USERS);

-- (B4) الهويات بتكمل من آخر قيمة بعد المسح، فأول تشغيل بيطلع معرّفات من 1 والتاني من 13
-- وهكذا — وده اللي كان بيخلّي أوامر الشراء في التشغيل التاني تطلع صفر صفوف. بنرجّع
-- العدّاد للصفر لكل جدول اتمسح بالكامل، عشان كل تشغيل يطلع نفس البيانات التجريبية.
-- (EMPLOYEES مستثنى عن قصد: فيه صفوف بتفضل لأنها مربوطة بـ USERS.)
DBCC CHECKIDENT ('dbo.FINANCIAL_AUDIT_LOG',   RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.AUDIT_LOG',             RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.RETURNS',               RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.TREASURY_LOG',          RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.INVOICE_DETAILS',       RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.SALES_INVOICES',        RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.PURCHASE_ORDER_DETAILS',RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.PURCHASE_ORDERS',       RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.EXPENSES',              RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.PAYROLL',               RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.ADVANCES',              RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.STAFF_WALLETS',         RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.PRICE_HISTORY',         RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.CAR_COMPATIBILITY',     RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.CUSTOMERS',             RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.INVENTORY',             RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.SUPPLIERS',             RESEED, 0) WITH NO_INFOMSGS;

/* -------------------------------------------------------------------------------------
   2) التقاط المعرّفات من البيانات المرجعية بالاسم (مش بالرقم) — لو الأسامي اتغيّرت
      السكريبت بيقف برسالة واضحة بدل ما يكتب صفوف غلط.
   ------------------------------------------------------------------------------------- */
DECLARE @UserID INT = (SELECT MIN(User_ID) FROM dbo.USERS);

DECLARE @PM_Cash      INT = (SELECT Payment_Method_ID FROM dbo.PAYMENT_METHODS WHERE Method_Name = N'نقدي');
DECLARE @PM_Wallet    INT = (SELECT Payment_Method_ID FROM dbo.PAYMENT_METHODS WHERE Method_Name = N'محفظة إلكترونية');
DECLARE @PM_Transfer  INT = (SELECT Payment_Method_ID FROM dbo.PAYMENT_METHODS WHERE Method_Name = N'تحويل بنكي');

DECLARE @TT_Collect   INT = (SELECT Transaction_Type_ID FROM dbo.TRANSACTION_TYPES WHERE Type_Name = N'تحصيل فاتورة');
DECLARE @TT_Supplier  INT = (SELECT Transaction_Type_ID FROM dbo.TRANSACTION_TYPES WHERE Type_Name = N'سداد مورد');
DECLARE @TT_Expense   INT = (SELECT Transaction_Type_ID FROM dbo.TRANSACTION_TYPES WHERE Type_Name = N'مصروف');
DECLARE @TT_Payroll   INT = (SELECT Transaction_Type_ID FROM dbo.TRANSACTION_TYPES WHERE Type_Name = N'صرف مرتبات');
DECLARE @TT_Deposit   INT = (SELECT Transaction_Type_ID FROM dbo.TRANSACTION_TYPES WHERE Type_Name = N'إيداع يدوي');

DECLARE @MT_Sale      INT = (SELECT Movement_Type_ID FROM dbo.MOVEMENT_TYPES WHERE Type_Name = N'بيع');
DECLARE @MT_Purchase  INT = (SELECT Movement_Type_ID FROM dbo.MOVEMENT_TYPES WHERE Type_Name = N'شراء');
DECLARE @MT_Return    INT = (SELECT Movement_Type_ID FROM dbo.MOVEMENT_TYPES WHERE Type_Name = N'مرتجع بيع');
DECLARE @MT_Count     INT = (SELECT Movement_Type_ID FROM dbo.MOVEMENT_TYPES WHERE Type_Name = N'تسوية جرد');
DECLARE @MT_Damaged   INT = (SELECT Movement_Type_ID FROM dbo.MOVEMENT_TYPES WHERE Type_Name = N'تالف');

DECLARE @PS_Paid      INT = (SELECT Status_ID FROM dbo.PAYMENT_STATUS WHERE Status_Name = N'مدفوع بالكامل');
DECLARE @PS_Partial   INT = (SELECT Status_ID FROM dbo.PAYMENT_STATUS WHERE Status_Name = N'مدفوع جزئياً');
DECLARE @PS_Credit    INT = (SELECT Status_ID FROM dbo.PAYMENT_STATUS WHERE Status_Name = N'آجل');

DECLARE @PO_Open      INT = (SELECT Status_ID FROM dbo.PURCHASE_ORDER_STATUS WHERE Status_Name = N'مفتوح');
DECLARE @PO_Received  INT = (SELECT Status_ID FROM dbo.PURCHASE_ORDER_STATUS WHERE Status_Name = N'مستلم بالكامل');

DECLARE @AS_Approved  INT = (SELECT Status_ID FROM dbo.ADVANCE_STATUS WHERE Status_Name = N'موافق عليها');
DECLARE @IS_Good      INT = (SELECT Status_ID FROM dbo.ITEM_STATUS WHERE Status_Name = N'سليمة ترجع للمخزون');
DECLARE @IS_Check     INT = (SELECT Status_ID FROM dbo.ITEM_STATUS WHERE Status_Name = N'قيد الفحص');

IF @UserID IS NULL OR @PM_Cash IS NULL OR @TT_Collect IS NULL OR @MT_Sale IS NULL
   OR @PS_Paid IS NULL OR @PO_Open IS NULL OR @AS_Approved IS NULL OR @IS_Good IS NULL
BEGIN
    RAISERROR(N'البيانات المرجعية ناقصة. شغّل database/05_seed_reference_data.sql الأول وبعدين أعد تشغيل السكريبت ده.', 16, 1);
    RETURN;
END

/* -------------------------------------------------------------------------------------
   3) الموردين
   ------------------------------------------------------------------------------------- */
PRINT N'>>> الموردين...';

DECLARE @SupplierNames TABLE (n INT PRIMARY KEY, Name NVARCHAR(150), Contact NVARCHAR(100), Phone NVARCHAR(20), Addr NVARCHAR(250));
INSERT INTO @SupplierNames (n, Name, Contact, Phone, Addr) VALUES
 ( 1, N'أبناء الحاج سيد لقطع الغيار',  N'سيد عبد الرحمن',  N'01001234501', N'شبرا الخيمة - القاهرة'),
 ( 2, N'الشركة المصرية للتوريدات',      N'محمد الشريف',     N'01123456702', N'المعادي - القاهرة'),
 ( 3, N'مصنع النصر للفلاتر',            N'أحمد فتحي',       N'01234567803', N'العاشر من رمضان'),
 ( 4, N'توكيل بوش مصر',                 N'كريم منصور',      N'01098765404', N'مدينة نصر - القاهرة'),
 ( 5, N'الوحدة لقطع الغيار الكورية',    N'هاني رمضان',      N'01187654305', N'الفيوم'),
 ( 6, N'مركز الزيوت والخدمة',           N'علاء الدين',      N'01276543206', N'6 أكتوبر - الجيزة'),
 ( 7, N'مؤسسة الأمانة للتجارة',         N'مصطفى كامل',      N'01065432107', N'طنطا - الغربية'),
 ( 8, N'الجيزة لقطع غيار السيارات',     N'إبراهيم سعد',     N'01154321008', N'الوراق - الجيزة'),
 ( 9, N'شركة النور للكهرباء',           N'ياسر عبد الله',   N'01243210909', N'شبرا - القاهرة'),
 (10, N'التوحيد لقطع الغيار الياباني',  N'شريف عادل',       N'01032109810', N'الإسكندرية'),
 (11, N'السلام للتعليق والمقصات',       N'نادر حسين',       N'01121098711', N'المنصورة - الدقهلية'),
 (12, N'بورسعيد للتوريدات',             N'طارق سمير',       N'01210987612', N'بورسعيد');

DECLARE @SupplierTbl TABLE (n INT PRIMARY KEY, SupplierID INT);
DECLARE @i INT = 1, @newID INT;
DECLARE @note NVARCHAR(500);
DECLARE @sName NVARCHAR(150), @sContact NVARCHAR(100), @sPhone NVARCHAR(20), @sAddr NVARCHAR(250);

WHILE @i <= @SuppliersCount
BEGIN
    SET @sName = NULL;
    SELECT @sName = Name, @sContact = Contact, @sPhone = Phone, @sAddr = Addr
    FROM @SupplierNames WHERE n = ((@i - 1) % 12) + 1;

    SET @newID = NULL;
    EXEC dbo.sp_Supplier_Add
         @SupplierName    = @sName,
         @ContactPerson   = @sContact,
         @PhoneNumber     = @sPhone,
         @SupplierBalance = 0,
         @Address         = @sAddr,
         @NewSupplierID   = @newID OUTPUT;

    INSERT INTO @SupplierTbl (n, SupplierID) VALUES (@i, @newID);
    SET @i = @i + 1;
END

/* -------------------------------------------------------------------------------------
   4) الموظفين (المستخدم admin وموظفه موجودين بالفعل — مش بنلمسهم)
   ------------------------------------------------------------------------------------- */
PRINT N'>>> الموظفين...';

DECLARE @Pos_Cashier INT = (SELECT Position_ID FROM dbo.EMPLOYEE_POSITIONS WHERE Position_Name = N'كاشير');
DECLARE @Pos_Store   INT = (SELECT Position_ID FROM dbo.EMPLOYEE_POSITIONS WHERE Position_Name = N'أمين مخزن');
DECLARE @Pos_Acc     INT = (SELECT Position_ID FROM dbo.EMPLOYEE_POSITIONS WHERE Position_Name = N'محاسب');
DECLARE @Pos_Tech    INT = (SELECT Position_ID FROM dbo.EMPLOYEE_POSITIONS WHERE Position_Name = N'فني');

DECLARE @EmpNames TABLE (n INT PRIMARY KEY, FullName NVARCHAR(150), PosID INT, Salary DECIMAL(18,2), Hire DATE, Phone NVARCHAR(20), NatID NVARCHAR(20));
INSERT INTO @EmpNames (n, FullName, PosID, Salary, Hire, Phone, NatID) VALUES
 ( 1, N'أحمد محمود عبد العال',   @Pos_Cashier, 6500,  '2023-03-01', N'01011112201', N'29303011200101'),
 ( 2, N'محمد سعيد حسن',          @Pos_Cashier, 6200,  '2023-07-15', N'01011112202', N'29407151200202'),
 ( 3, N'خالد إبراهيم فؤاد',      @Pos_Store,   7000,  '2022-11-10', N'01111112203', N'29211101200303'),
 ( 4, N'عمرو صلاح الدين',        @Pos_Store,   6800,  '2024-01-20', N'01211112204', N'29501201200404'),
 ( 5, N'حسام الدين عادل',        @Pos_Acc,     8500,  '2022-05-05', N'01111112205', N'29105051200505'),
 ( 6, N'وليد رمضان علي',         @Pos_Tech,    5800,  '2023-09-01', N'01011112206', N'29309011200606'),
 ( 7, N'سامح عبد الحميد',        @Pos_Tech,    5600,  '2024-04-12', N'01211112207', N'29604121200707'),
 ( 8, N'أيمن مصطفى كامل',        @Pos_Tech,    5400,  '2024-08-03', N'01111112208', N'29708031200808'),
 ( 9, N'شادي نبيل زكي',          @Pos_Cashier, 6000,  '2025-02-17', N'01011112209', N'29802171200909'),
 (10, N'رامي جمال الدين',        @Pos_Tech,    5300,  '2025-06-01', N'01211112210', N'29906011201010');

DECLARE @EmpTbl TABLE (n INT PRIMARY KEY, EmployeeID INT, Salary DECIMAL(18,2));
DECLARE @eName NVARCHAR(150), @ePos INT, @eSal DECIMAL(18,2), @eHire DATE, @ePhone NVARCHAR(20), @eNat NVARCHAR(20);

SET @i = 1;
WHILE @i <= @EmployeesCount
BEGIN
    SET @eName = NULL;
    SELECT @eName = FullName, @ePos = PosID, @eSal = Salary, @eHire = Hire, @ePhone = Phone, @eNat = NatID
    FROM @EmpNames WHERE n = ((@i - 1) % 10) + 1;

    SET @newID = NULL;
    EXEC dbo.sp_Employee_Add
         @PositionID    = @ePos,
         @FullName      = @eName,
         @BasicSalary   = @eSal,
         @HireDate      = @eHire,
         @PhoneNumber   = @ePhone,
         @NationalID    = @eNat,
         @IsActive      = 1,
         @NewEmployeeID = @newID OUTPUT;

    INSERT INTO @EmpTbl (n, EmployeeID, Salary) VALUES (@i, @newID, @eSal);
    SET @i = @i + 1;
END

/* -------------------------------------------------------------------------------------
   5) الأصناف (240 × @Scale)
   ------------------------------------------------------------------------------------- */
PRINT N'>>> الأصناف...';

DECLARE @BrandTbl TABLE (n INT PRIMARY KEY, BrandID INT, BrandName NVARCHAR(100));
INSERT INTO @BrandTbl (n, BrandID, BrandName)
SELECT ROW_NUMBER() OVER (ORDER BY Brand_ID), Brand_ID, Brand_Name FROM dbo.BRANDS;

DECLARE @CatTbl TABLE (n INT PRIMARY KEY, CatID INT, CatName NVARCHAR(100));
INSERT INTO @CatTbl (n, CatID, CatName)
SELECT ROW_NUMBER() OVER (ORDER BY Category_ID), Category_ID, Category_Name FROM dbo.CATEGORIES;

DECLARE @UnitTbl TABLE (n INT PRIMARY KEY, UnitID INT, UnitName NVARCHAR(50));
INSERT INTO @UnitTbl (n, UnitID, UnitName)
SELECT ROW_NUMBER() OVER (ORDER BY Unit_ID), Unit_ID, Unit_Name FROM dbo.UNITS;

DECLARE @Base TABLE (CatName NVARCHAR(100), Base NVARCHAR(100));
INSERT INTO @Base (CatName, Base) VALUES
 (N'فلاتر',     N'فلتر زيت'), (N'فلاتر', N'فلتر هواء'), (N'فلاتر', N'فلتر بنزين'),
 (N'فلاتر',     N'فلتر تكييف'), (N'فلاتر', N'فلتر جاز'),
 (N'زيوت',      N'زيت محرك 5W-30'), (N'زيوت', N'زيت محرك 10W-40'), (N'زيوت', N'زيت فتيس'),
 (N'زيوت',      N'زيت فرامل'), (N'زيوت', N'شحم متعدد الأغراض'),
 (N'فرامل',     N'تيل فرامل أمامي'), (N'فرامل', N'تيل فرامل خلفي'), (N'فرامل', N'طنبورة فرامل'),
 (N'فرامل',     N'اسطوانة فرامل'), (N'فرامل', N'خرطوم فرامل'),
 (N'كهرباء',    N'بطارية 70 أمبير'), (N'كهرباء', N'بوجيه'), (N'كهرباء', N'طقم كشاف'),
 (N'كهرباء',    N'دينامو'), (N'كهرباء', N'مارش'), (N'كهرباء', N'حساس شكمان'),
 (N'تعليق',     N'مساعد أمامي'), (N'تعليق', N'مقص أمامي'), (N'تعليق', N'بيض مقص'),
 (N'تعليق',     N'جلبة مقص'), (N'تعليق', N'ياي أمامي'), (N'تعليق', N'كبالن'),
 (N'محرك',      N'سير كاتينة'), (N'محرك', N'طرمبة مياه'), (N'محرك', N'جوان وش سلندر'),
 (N'محرك',      N'وش سلندر'), (N'محرك', N'بستم'), (N'محرك', N'شمعات'),
 (N'بودي',      N'اكصدام أمامي'), (N'بودي', N'رفرف أمامي'), (N'بودي', N'شبكة'),
 (N'بودي',      N'مرايا جانبية'), (N'بودي', N'كبوت'),
 (N'إكسسوارات', N'فرش أرضية'), (N'إكسسوارات', N'غطاء عجلة'), (N'إكسسوارات', N'حامل موبايل'),
 (N'إكسسوارات', N'معطر جو'), (N'إكسسوارات', N'لمبات LED');

DECLARE @PartTbl TABLE (n INT PRIMARY KEY, PartID INT, PurchasePrice DECIMAL(18,2),
                        SellingPrice DECIMAL(18,2), SupplierID INT, CatName NVARCHAR(100));

DECLARE @bName NVARCHAR(100), @catName2 NVARCHAR(100), @baseName NVARCHAR(100);
DECLARE @catID INT, @brandID INT, @unitID INT, @supID INT;
DECLARE @purchase DECIMAL(18,2), @markup DECIMAL(5,2), @selling DECIMAL(18,2);
DECLARE @minLimit INT, @barcode NVARCHAR(50), @tech NVARCHAR(50), @pname NVARCHAR(200);

SET @i = 1;
WHILE @i <= @PartsCount
BEGIN
    SELECT TOP 1 @baseName = Base, @catName2 = CatName FROM @Base ORDER BY CHECKSUM(NEWID());
    SELECT TOP 1 @brandID = BrandID, @bName = BrandName FROM @BrandTbl ORDER BY CHECKSUM(NEWID());
    SELECT TOP 1 @catID = CatID FROM @CatTbl WHERE CatName = @catName2;

    -- الوحدة حسب نوع القطعة
    IF @catName2 = N'زيوت'
        SELECT @unitID = UnitID FROM @UnitTbl WHERE UnitName = N'لتر';
    ELSE IF @catName2 = N'إكسسوارات'
        SELECT TOP 1 @unitID = UnitID FROM @UnitTbl WHERE UnitName IN (N'قطعة', N'علبة') ORDER BY CHECKSUM(NEWID());
    ELSE
        SELECT @unitID = UnitID FROM @UnitTbl WHERE UnitName = N'قطعة';

    -- سعر الشراء حسب فئة القطعة (نطاقات واقعية بالجنيه)
    SET @purchase =
        CASE @catName2
            WHEN N'فلاتر'     THEN 45  + (ABS(CHECKSUM(NEWID())) % 210)
            WHEN N'زيوت'      THEN 130 + (ABS(CHECKSUM(NEWID())) % 780)
            WHEN N'فرامل'     THEN 95  + (ABS(CHECKSUM(NEWID())) % 610)
            WHEN N'كهرباء'    THEN 260 + (ABS(CHECKSUM(NEWID())) % 3200)
            WHEN N'تعليق'     THEN 160 + (ABS(CHECKSUM(NEWID())) % 1050)
            WHEN N'محرك'      THEN 220 + (ABS(CHECKSUM(NEWID())) % 4200)
            WHEN N'بودي'      THEN 310 + (ABS(CHECKSUM(NEWID())) % 2200)
            ELSE                   30  + (ABS(CHECKSUM(NEWID())) % 370)
        END;

    SET @markup   = 15 + (ABS(CHECKSUM(NEWID())) % 31);          -- 15% .. 45%
    SET @selling  = dbo.fn_CalculateSellingPrice(@purchase, @markup);
    SET @minLimit = 2 + (ABS(CHECKSUM(NEWID())) % 11);           -- 2 .. 12
    SET @pname    = @baseName + N' ' + @bName + N' ' + CAST(1000 + @i AS NVARCHAR(10));
    SET @tech     = N'SP-' + RIGHT(N'000000' + CAST((@i * 37) % 999983 AS NVARCHAR(10)), 6);
    SET @barcode  = N'62' + RIGHT(N'00000000000' + CAST(2000000000 + @i AS NVARCHAR(12)), 11);

    SELECT @supID = SupplierID FROM @SupplierTbl WHERE n = ((@i - 1) % @SuppliersCount) + 1;

    SET @newID = NULL;
    EXEC dbo.sp_Inventory_Add
         @Barcode         = @barcode,
         @TechnicalNumber = @tech,
         @PartName        = @pname,
         @CategoryID      = @catID,
         @BrandID         = @brandID,
         @UnitID          = @unitID,
         @PurchasePrice   = @purchase,
         @MarkupPercent   = @markup,
         @SellingPrice    = @selling,
         @CurrentStock    = 0,          -- المخزون بيدخل من أوامر الشراء تحت
         @MinLimit        = @minLimit,
         @CrossRefID      = NULL,
         @SupplierID      = @supID,
         @NewPartID       = @newID OUTPUT;

    INSERT INTO @PartTbl (n, PartID, PurchasePrice, SellingPrice, SupplierID, CatName)
    VALUES (@i, @newID, @purchase, @selling, @supID, @catName2);

    SET @i = @i + 1;
END

/* -------------------------------------------------------------------------------------
   6) العملاء (50 × @Scale)
   ------------------------------------------------------------------------------------- */
PRINT N'>>> العملاء...';

DECLARE @CT_Cash INT = (SELECT Customer_Type_ID FROM dbo.CUSTOMER_TYPES WHERE Type_Name = N'عميل نقدي');
DECLARE @CT_Credit INT = (SELECT Customer_Type_ID FROM dbo.CUSTOMER_TYPES WHERE Type_Name = N'عميل آجل');
DECLARE @CT_Shop INT = (SELECT Customer_Type_ID FROM dbo.CUSTOMER_TYPES WHERE Type_Name = N'ورشة');
DECLARE @CT_Company INT = (SELECT Customer_Type_ID FROM dbo.CUSTOMER_TYPES WHERE Type_Name = N'شركة');

DECLARE @First TABLE (n INT PRIMARY KEY, Name NVARCHAR(50));
INSERT INTO @First (n, Name) VALUES
 (1,N'محمد'),(2,N'أحمد'),(3,N'مصطفى'),(4,N'خالد'),(5,N'إبراهيم'),(6,N'عمرو'),(7,N'حسن'),
 (8,N'علي'),(9,N'سامي'),(10,N'طارق'),(11,N'ياسر'),(12,N'شريف'),(13,N'كريم'),(14,N'نادر'),
 (15,N'فادي'),(16,N'منى'),(17,N'هدى'),(18,N'سارة'),(19,N'نهى'),(20,N'ياسمين');

DECLARE @Family TABLE (n INT PRIMARY KEY, Name NVARCHAR(50));
INSERT INTO @Family (n, Name) VALUES
 (1,N'عبد الرحمن'),(2,N'السيد'),(3,N'حسين'),(4,N'عبد الله'),(5,N'الشاذلي'),(6,N'فهمي'),
 (7,N'رمضان'),(8,N'سليمان'),(9,N'الجندي'),(10,N'عبد الحميد'),(11,N'شعراوي'),(12,N'منصور');

DECLARE @ShopNames TABLE (n INT PRIMARY KEY, Name NVARCHAR(150));
INSERT INTO @ShopNames (n, Name) VALUES
 (1,N'ورشة الأمل للسيارات'),(2,N'ورشة النصر'),(3,N'مركز الصفا للخدمة السريعة'),
 (4,N'شركة الدلتا للنقل'),(5,N'ورشة أبو آدم'),(6,N'مركز السلام لخدمة السيارات'),
 (7,N'شركة النيل للتوزيع'),(8,N'ورشة الحاج متولي'),(9,N'مركز الفتح'),(10,N'ورشة النجوم');

DECLARE @CustTbl TABLE (n INT PRIMARY KEY, CustomerID INT, CreditLimit DECIMAL(18,2), TypeName NVARCHAR(50));

DECLARE @custName NVARCHAR(150), @custPhone NVARCHAR(20), @custType INT, @custLimit DECIMAL(18,2), @typeName NVARCHAR(50);
DECLARE @fn NVARCHAR(50), @fam NVARCHAR(50), @roll INT;

SET @i = 1;
WHILE @i <= @CustomersCount
BEGIN
    SET @roll = ABS(CHECKSUM(NEWID())) % 100;

    IF @roll < 25
    BEGIN
        SELECT TOP 1 @fn = Name FROM @First ORDER BY CHECKSUM(NEWID());
        SELECT TOP 1 @fam = Name FROM @Family ORDER BY CHECKSUM(NEWID());
        SET @custName = @fn + N' ' + @fam;
        SET @custType = @CT_Cash;
        SET @custLimit = 0;
        SET @typeName = N'عميل نقدي';
    END
    ELSE IF @roll < 60
    BEGIN
        SELECT TOP 1 @fn = Name FROM @First ORDER BY CHECKSUM(NEWID());
        SELECT TOP 1 @fam = Name FROM @Family ORDER BY CHECKSUM(NEWID());
        SET @custName = @fn + N' ' + @fam;
        SET @custType = @CT_Credit;
        SET @custLimit = 20000 + (ABS(CHECKSUM(NEWID())) % 60000);
        SET @typeName = N'عميل آجل';
    END
    ELSE IF @roll < 90
    BEGIN
        SELECT TOP 1 @custName = Name FROM @ShopNames ORDER BY CHECKSUM(NEWID());
        SET @custName = @custName + N' ' + CAST(10 + @i AS NVARCHAR(10));
        SET @custType = @CT_Shop;
        SET @custLimit = 50000 + (ABS(CHECKSUM(NEWID())) % 100000);
        SET @typeName = N'ورشة';
    END
    ELSE
    BEGIN
        SELECT TOP 1 @custName = Name FROM @ShopNames WHERE Name LIKE N'شركة%' ORDER BY CHECKSUM(NEWID());
        SET @custName = @custName + N' ' + CAST(10 + @i AS NVARCHAR(10));
        SET @custType = @CT_Company;
        SET @custLimit = 100000 + (ABS(CHECKSUM(NEWID())) % 200000);
        SET @typeName = N'شركة';
    END

    SET @custPhone = N'01' + CAST((ABS(CHECKSUM(NEWID())) % 3) AS NVARCHAR(1)) +
                     RIGHT(N'00000000' + CAST(ABS(CHECKSUM(NEWID())) % 100000000 AS NVARCHAR(8)), 8);

    SET @newID = NULL;
    EXEC dbo.sp_Customer_Add
         @CustomerName   = @custName,
         @PhoneNumber    = @custPhone,
         @CustomerTypeID = @custType,
         @CreditLimit    = @custLimit,
         @NewCustomerID  = @newID OUTPUT;

    INSERT INTO @CustTbl (n, CustomerID, CreditLimit, TypeName) VALUES (@i, @newID, @custLimit, @typeName);
    SET @i = @i + 1;
END

/* -------------------------------------------------------------------------------------
   7) رأس مال افتتاحي في الخزنة
   ------------------------------------------------------------------------------------- */
PRINT N'>>> إيداع افتتاحي في الخزنة...';

DECLARE @OpenCash DECIMAL(18,2) = 350000;
DECLARE @txnID INT, @bal DECIMAL(18,2);

EXEC dbo.sp_Treasury_Add
     @TransactionTypeID = @TT_Deposit,
     @PaymentMethodID   = @PM_Cash,
     @SignedAmount      = @OpenCash,
     @CreatedBy         = @UserID,
     @Notes             = N'رأس مال افتتاحي (بيانات تجريبية)',
     @NewTransactionID  = @txnID OUTPUT,
     @NewBalance        = @bal OUTPUT;

/* -------------------------------------------------------------------------------------
   8) أوامر الشراء + الاستلام (المخزون بيدخل من هنا)
   ------------------------------------------------------------------------------------- */
PRINT N'>>> أوامر الشراء والاستلام...';

DECLARE @poLines TABLE (PartID INT PRIMARY KEY, Qty INT, Price DECIMAL(18,2));
DECLARE @poTvp   dbo.PODetailTableType;
DECLARE @poID INT, @poTotal DECIMAL(18,2), @poPaid DECIMAL(18,2), @poSup INT, @poDate DATETIME2;
DECLARE @poEmp INT, @poRecvAt DATETIME2;
DECLARE @nLines INT, @lineCount INT, @paidRoll INT, @need DECIMAL(18,2);

SET @i = 1;
WHILE @i <= @POCount
BEGIN
    -- (B4) كان بيسحب رقم سطر (1..12) ويستخدمه كمفتاح مورد حقيقي. ده كان بيشتغل بالحظ
    -- أول مرة بس (الموردين الجداد بياخدوا 1..12)، وفي التشغيل التاني بيبقى 13..24
    -- فالفلتر تحت بيلاقي صفر سطور والسكريبت بيكمّل بأوامر شراء ومخزون وفواتير صفر.
    SELECT @poSup = SupplierID FROM @SupplierTbl
    WHERE n = 1 + (ABS(CHECKSUM(NEWID())) % @SuppliersCount);
    SET @poDate = DATEADD(HOUR, 9 + (ABS(CHECKSUM(NEWID())) % 9),
                  DATEADD(DAY, ABS(CHECKSUM(NEWID())) % 45, CAST(@StartDate AS DATETIME2)));

    DELETE FROM @poLines;
    SET @nLines = 3 + (ABS(CHECKSUM(NEWID())) % 6);   -- 3..8 سطور

    INSERT INTO @poLines (PartID, Qty, Price)
    SELECT TOP (@nLines)
           p.PartID,
           5 + (ABS(CHECKSUM(NEWID())) % 36),
           ROUND(p.PurchasePrice * (0.95 + (ABS(CHECKSUM(NEWID())) % 11) / 100.0), 2)
    FROM @PartTbl p
    WHERE p.SupplierID = @poSup
    ORDER BY CHECKSUM(NEWID());

    SELECT @lineCount = COUNT(*) FROM @poLines;

    IF @lineCount > 0
    BEGIN
        SELECT @poTotal = SUM(Qty * Price) FROM @poLines;

        SET @paidRoll = ABS(CHECKSUM(NEWID())) % 100;
        SET @poPaid =
            CASE WHEN @paidRoll < 40 THEN @poTotal
                 WHEN @paidRoll < 70 THEN ROUND(@poTotal * 0.5, 2)
                 ELSE 0 END;

        DELETE FROM @poTvp;
        INSERT INTO @poTvp (Part_ID, Quantity, Unit_Price)
        SELECT PartID, Qty, Price FROM @poLines;

        SELECT TOP 1 @poEmp = EmployeeID FROM @EmpTbl ORDER BY CHECKSUM(NEWID());
        SET @poRecvAt = DATEADD(DAY, 2, @poDate);
        SET @note     = N'أمر شراء تجريبي رقم ' + CAST(@i AS NVARCHAR(10));

        -- (H2) الدفعة المقدمة بقت بتترحّل للخزنة جوه sp_PurchaseOrder_Add، فبنغذّي الخزنة
        -- قبل الاستدعاء بدل ما نرحّل السداد بإيدينا بعده (كان ده سبب اختلاف الدفترين).
        IF @poPaid > 0 AND dbo.fn_Treasury_GetCurrentBalance() < @poPaid + 20000
        BEGIN
            SET @need = @poPaid + 150000 - dbo.fn_Treasury_GetCurrentBalance();
            EXEC dbo.sp_Treasury_Add
                 @TransactionTypeID = @TT_Deposit,
                 @PaymentMethodID   = @PM_Cash,
                 @SignedAmount      = @need,
                 @CreatedBy         = @UserID,
                 @Notes             = N'تغذية خزنة (بيانات تجريبية)',
                 @NewTransactionID  = @txnID OUTPUT,
                 @NewBalance        = @bal OUTPUT;
        END

        SET @poID = NULL;
        EXEC dbo.sp_PurchaseOrder_Add
             @SupplierID = @poSup,
             @EmployeeID = @poEmp,
             @OrderDate  = @poDate,
             @PaidAmount = @poPaid,
             @StatusID   = @PO_Open,
             @UserID     = @UserID,
             @Notes      = @note,
             @Details    = @poTvp,
             @NewPOID    = @poID OUTPUT,
             @PaymentMethodID          = @PM_Transfer,
             @PaymentTransactionTypeID = @TT_Supplier;

        -- استلام كامل بعد يومين: بيزوّد المخزون ويسجل حركة "شراء" في سجل المخزون
        EXEC dbo.sp_PurchaseOrder_Receive
             @POID                   = @poID,
             @ReceivedStatusID       = @PO_Received,
             @PurchaseMovementTypeID = @MT_Purchase,
             @UserID                 = @UserID,
             @ReceivedAt             = @poRecvAt;

        -- (H2) مفيش ترحيل سداد هنا خلاص: sp_PurchaseOrder_Add بيرحّل الدفعة المقدمة
        -- بنفسه جوه معاملته (نفس الصف، نفس @POID)، فالترحيل القديم ده بقى تكرار.
    END

    SET @i = @i + 1;
END

/* -------------------------------------------------------------------------------------
   9) فواتير البيع (320 × @Scale) على @Months شهر
   ------------------------------------------------------------------------------------- */
PRINT N'>>> فواتير البيع...';

DECLARE @invTvp  dbo.InvoiceDetailTableType;
DECLARE @invLines TABLE (PartID INT PRIMARY KEY, Qty INT, Price DECIMAL(18,2));
DECLARE @totalDays INT = DATEDIFF(DAY, @StartDate, @EndDate);
DECLARE @invDate DATETIME2, @invCust INT, @invEmp INT, @invTotal DECIMAL(18,2), @invDisc DECIMAL(18,2);
DECLARE @invPaid DECIMAL(18,2), @invStatus INT, @invMethod INT, @invID INT;
DECLARE @custRoll INT, @payRoll2 INT, @discRoll INT, @nInvLines INT, @lineQty INT, @partStock INT;
DECLARE @created INT = 0, @skipped INT = 0;

SET @i = 1;
WHILE @i <= @InvoiceCount
BEGIN
    SET @invDate = DATEADD(MINUTE, (ABS(CHECKSUM(NEWID())) % 700) + 30,
                    DATEADD(DAY, (@i * @totalDays) / @InvoiceCount, CAST(@StartDate AS DATETIME2)));

    DELETE FROM @invLines;
    SET @nInvLines = 1 + (ABS(CHECKSUM(NEWID())) % 5);   -- 1..5 أصناف

    INSERT INTO @invLines (PartID, Qty, Price)
    SELECT TOP (@nInvLines)
           Part_ID,
           1 + (ABS(CHECKSUM(NEWID())) % 3),
           Selling_Price
    FROM dbo.INVENTORY
    WHERE Is_Deleted = 0 AND Current_Stock >= 4
    ORDER BY CHECKSUM(NEWID());

    IF EXISTS (SELECT 1 FROM @invLines)
    BEGIN
        -- الكمية ماتزيدش عن المخزون الفعلي للقطعة
        UPDATE l
        SET l.Qty = CASE WHEN l.Qty > inv.Current_Stock THEN inv.Current_Stock ELSE l.Qty END
        FROM @invLines l
        JOIN dbo.INVENTORY inv ON inv.Part_ID = l.PartID;

        DELETE FROM @invLines WHERE Qty <= 0;

        IF EXISTS (SELECT 1 FROM @invLines)
        BEGIN
            SELECT @invTotal = SUM(Qty * Price) FROM @invLines;

            SET @discRoll = ABS(CHECKSUM(NEWID())) % 100;
            SET @invDisc = CASE WHEN @discRoll < 25
                                THEN ROUND(@invTotal * ((ABS(CHECKSUM(NEWID())) % 5) / 100.0), 2)
                                ELSE 0 END;

            SET @custRoll = ABS(CHECKSUM(NEWID())) % 100;
            IF @custRoll < 20
                SET @invCust = NULL;   -- عميل نقدي عابر
            ELSE
                SELECT TOP 1 @invCust = CustomerID FROM @CustTbl ORDER BY CHECKSUM(NEWID());

            SET @payRoll2 = ABS(CHECKSUM(NEWID())) % 100;
            IF @invCust IS NULL
            BEGIN
                -- بيع نقدي: لازم مدفوع بالكامل
                SET @invPaid   = @invTotal - @invDisc;
                SET @invStatus = @PS_Paid;
                SET @invMethod = @PM_Cash;
            END
            ELSE IF @payRoll2 < 75
            BEGIN
                SET @invPaid   = @invTotal - @invDisc;
                SET @invStatus = @PS_Paid;
                SET @invMethod = CASE WHEN (ABS(CHECKSUM(NEWID())) % 100) < 70 THEN @PM_Cash
                                      WHEN (ABS(CHECKSUM(NEWID())) % 100) < 75 THEN @PM_Wallet
                                      ELSE @PM_Transfer END;
            END
            ELSE IF @payRoll2 < 90
            BEGIN
                SET @invPaid   = ROUND((@invTotal - @invDisc) * 0.5, 2);
                SET @invStatus = @PS_Partial;
                SET @invMethod = @PM_Cash;
            END
            ELSE
            BEGIN
                SET @invPaid   = 0;
                SET @invStatus = @PS_Credit;
                SET @invMethod = @PM_Cash;
            END

            SET @invEmp = (SELECT TOP 1 EmployeeID FROM @EmpTbl ORDER BY CHECKSUM(NEWID()));

            DELETE FROM @invTvp;
            INSERT INTO @invTvp (Part_ID, Quantity, Unit_Price)
            SELECT PartID, Qty, Price FROM @invLines;

            SET @invID = NULL;
            BEGIN TRY
                EXEC dbo.sp_SalesInvoice_Add
                     @CustomerID            = @invCust,
                     @EmployeeID            = @invEmp,
                     @DateTime              = @invDate,
                     @Discount              = @invDisc,
                     @PaidAmount            = @invPaid,
                     @PaymentStatusID       = @invStatus,
                     @SaleMovementTypeID    = @MT_Sale,
                     @UserID                = @UserID,
                     @PaymentMethodID       = @invMethod,
                     @SaleTransactionTypeID = @TT_Collect,
                     @EnforceCreditLimit    = 0,
                     @Details               = @invTvp,
                     @NewInvoiceID          = @invID OUTPUT;

                SET @created = @created + 1;
            END TRY
            BEGIN CATCH
                -- فاتورة واحدة فشلت (مخزون اتغير، عميل اتقفل...) مش لازم توقف السكريبت كله
                SET @skipped = @skipped + 1;
            END CATCH
        END
    END

    SET @i = @i + 1;
END

PRINT N'    فواتير اتسجلت: ' + CAST(@created AS NVARCHAR(10)) + N' — اتخطت: ' + CAST(@skipped AS NVARCHAR(10));

/* -------------------------------------------------------------------------------------
   10) المصروفات (60 × @Scale)
   ------------------------------------------------------------------------------------- */
PRINT N'>>> المصروفات...';

DECLARE @ExpCats TABLE (n INT PRIMARY KEY, CatID INT, CatName NVARCHAR(100));
INSERT INTO @ExpCats (n, CatID, CatName)
SELECT ROW_NUMBER() OVER (ORDER BY Category_ID), Category_ID, Category_Name FROM dbo.EXPENSE_CATEGORIES;

DECLARE @expCat INT, @expAmount DECIMAL(18,2), @expDate DATETIME2, @expID INT, @expPayBy INT;

SET @i = 1;
WHILE @i <= @ExpenseCount
BEGIN
    SELECT TOP 1 @expCat = CatID FROM @ExpCats ORDER BY CHECKSUM(NEWID());

    SET @expAmount = 150 + (ABS(CHECKSUM(NEWID())) % 3500);
    SET @expDate   = DATEADD(HOUR, 11 + (ABS(CHECKSUM(NEWID())) % 8),
                       DATEADD(DAY, ABS(CHECKSUM(NEWID())) % @totalDays, CAST(@StartDate AS DATETIME2)));
    SET @expPayBy  = (SELECT TOP 1 EmployeeID FROM @EmpTbl ORDER BY CHECKSUM(NEWID()));

    IF dbo.fn_Treasury_GetCurrentBalance() < @expAmount + 5000
    BEGIN
        SET @need = @expAmount + 50000 - dbo.fn_Treasury_GetCurrentBalance();
        EXEC dbo.sp_Treasury_Add
             @TransactionTypeID = @TT_Deposit, @PaymentMethodID = @PM_Cash, @SignedAmount = @need,
             @CreatedBy = @UserID, @Notes = N'تغذية خزنة (بيانات تجريبية)',
             @NewTransactionID = @txnID OUTPUT, @NewBalance = @bal OUTPUT;
    END

    SET @note  = N'مصروف تجريبي رقم ' + CAST(@i AS NVARCHAR(10));
    SET @expID = NULL;
    EXEC dbo.sp_Expense_Add
         @CategoryID               = @expCat,
         @Amount                   = @expAmount,
         @ExpenseDate              = @expDate,
         @PaidBy                   = @expPayBy,
         @PaymentMethodID          = @PM_Cash,
         @ExpenseTransactionTypeID = @TT_Expense,
         @UserID                   = @UserID,
         @Notes                    = @note,
         @NewExpenseID             = @expID OUTPUT;

    SET @i = @i + 1;
END

/* -------------------------------------------------------------------------------------
   11) المرتبات (آخر 8 شهور لكل موظف)
   ------------------------------------------------------------------------------------- */
PRINT N'>>> المرتبات...';

DECLARE @m INT = 1, @payMonth DATE, @payMonthYear NVARCHAR(7), @payID INT, @empID INT, @empSalary DECIMAL(18,2);
DECLARE @e INT = 1, @payBonus DECIMAL(18,2), @payDate DATE;

WHILE @m <= @PayrollMonths
BEGIN
    SET @payMonth = DATEADD(MONTH, -(@m - 1), DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1));
    SET @payMonthYear = CONVERT(CHAR(7), @payMonth, 120);

    SET @e = 1;
    WHILE @e <= @EmployeesCount
    BEGIN
        SELECT @empID = EmployeeID, @empSalary = Salary FROM @EmpTbl WHERE n = @e;

        IF dbo.fn_Treasury_GetCurrentBalance() < @empSalary + 5000
        BEGIN
            SET @need = @empSalary + 100000 - dbo.fn_Treasury_GetCurrentBalance();
            EXEC dbo.sp_Treasury_Add
                 @TransactionTypeID = @TT_Deposit, @PaymentMethodID = @PM_Cash, @SignedAmount = @need,
                 @CreatedBy = @UserID, @Notes = N'تغذية خزنة (بيانات تجريبية)',
                 @NewTransactionID = @txnID OUTPUT, @NewBalance = @bal OUTPUT;
        END

        SET @payBonus = CASE WHEN (ABS(CHECKSUM(NEWID())) % 100) < 15
                             THEN 200 + (ABS(CHECKSUM(NEWID())) % 800) ELSE 0 END;
        SET @payDate  = DATEADD(DAY, 27, @payMonth);

        SET @note     = N'مرتب شهر ' + @payMonthYear;
        SET @payID = NULL;
        EXEC dbo.sp_Payroll_Add
             @EmployeeID               = @empID,
             @AmountPaid               = @empSalary,
             @Deductions               = 0,
             @Bonuses                  = @payBonus,
             @PaymentDate              = @payDate,
             @MonthYear                = @payMonthYear,
             @PaymentMethodID          = @PM_Transfer,
             @PayrollTransactionTypeID = @TT_Payroll,
             @UserID                   = @UserID,
             @Notes                    = @note,
             @NewPayrollID             = @payID OUTPUT;

        SET @e = @e + 1;
    END

    SET @m = @m + 1;
END

/* -------------------------------------------------------------------------------------
   12) السلف
   ------------------------------------------------------------------------------------- */
PRINT N'>>> السلف...';

DECLARE @advID INT, @advAmount DECIMAL(18,2), @advDate DATETIME2, @advEmp INT;

SET @i = 1;
WHILE @i <= @AdvanceCount
BEGIN
    SET @advAmount = 500 + (ABS(CHECKSUM(NEWID())) % 2500);
    SET @advDate   = DATEADD(DAY, ABS(CHECKSUM(NEWID())) % @totalDays, CAST(@StartDate AS DATETIME2));

    SELECT TOP 1 @advEmp = EmployeeID FROM @EmpTbl ORDER BY CHECKSUM(NEWID());

    SET @advID = NULL;
    EXEC dbo.sp_Advance_Add
         @EmployeeID   = @advEmp,
         @Amount       = @advAmount,
         @AdvanceDate  = @advDate,
         @StatusID     = @AS_Approved,
         @UserID       = @UserID,
         @NewAdvanceID = @advID OUTPUT;

    -- 70% من السلف بتتصرف فعلاً من الخزنة
    IF (ABS(CHECKSUM(NEWID())) % 100) < 70
    BEGIN
        IF dbo.fn_Treasury_GetCurrentBalance() < @advAmount + 5000
        BEGIN
            SET @need = @advAmount + 50000 - dbo.fn_Treasury_GetCurrentBalance();
            EXEC dbo.sp_Treasury_Add
                 @TransactionTypeID = @TT_Deposit, @PaymentMethodID = @PM_Cash, @SignedAmount = @need,
                 @CreatedBy = @UserID, @Notes = N'تغذية خزنة (بيانات تجريبية)',
                 @NewTransactionID = @txnID OUTPUT, @NewBalance = @bal OUTPUT;
        END

        EXEC dbo.sp_Advance_Pay
             @AdvanceID        = @advID,
             @PaymentMethodID  = @PM_Cash,
             @UserID           = @UserID,
             @NewTransactionID = @txnID OUTPUT;
    END

    SET @i = @i + 1;
END

/* -------------------------------------------------------------------------------------
   13) المرتجعات
   ------------------------------------------------------------------------------------- */
PRINT N'>>> المرتجعات...';

DECLARE @retDone TABLE (InvoiceID INT, PartID INT, PRIMARY KEY (InvoiceID, PartID));
DECLARE @retInv INT, @retPart INT, @retQty INT, @retID INT, @retDate DATETIME2, @auditFrom INT, @tries INT = 0;

SET @i = 1;
WHILE @i <= @ReturnsCount AND @tries < @ReturnsCount * 5
BEGIN
    SET @tries = @tries + 1;
    SET @retInv = NULL;

    SELECT TOP 1 @retInv = id.Invoice_ID, @retPart = id.Part_ID, @retQty = 1
    FROM dbo.INVOICE_DETAILS id
    JOIN dbo.SALES_INVOICES si ON si.Invoice_ID = id.Invoice_ID
    WHERE si.Date_Time < DATEADD(DAY, -7, GETDATE())
      AND id.Quantity >= 1
      AND NOT EXISTS (SELECT 1 FROM @retDone d WHERE d.InvoiceID = id.Invoice_ID AND d.PartID = id.Part_ID)
    ORDER BY CHECKSUM(NEWID());

    IF @retInv IS NOT NULL
    BEGIN
        SET @retDate = DATEADD(DAY, 2 + (ABS(CHECKSUM(NEWID())) % 15),
                         (SELECT CAST(Date_Time AS DATETIME2) FROM dbo.SALES_INVOICES WHERE Invoice_ID = @retInv));
        IF @retDate > GETDATE() SET @retDate = GETDATE();

        SELECT @auditFrom = ISNULL(MAX(Log_ID), 0) FROM dbo.AUDIT_LOG;

        SET @retID = NULL;
        BEGIN TRY
            EXEC dbo.sp_Returns_Add
                 @InvoiceID             = @retInv,
                 @PartID                = @retPart,
                 @Quantity              = @retQty,
                 @Reason                = N'العميل رجع القطعة (بيانات تجريبية)',
                 @StatusID              = @IS_Good,
                 @ReturnDate            = @retDate,
                 @RestockOnAccept       = 1,
                 @AcceptedStatusID      = @IS_Good,
                 @RestockMovementTypeID = @MT_Return,
                 @UserID                = @UserID,
                 @NewReturnID           = @retID OUTPUT;

            INSERT INTO @retDone (InvoiceID, PartID) VALUES (@retInv, @retPart);

            -- حركة المخزون اللي اتسجلت جوه الإجراء بتاخد وقت التنفيذ، فبنصحح تاريخها لتاريخ المرتجع
            UPDATE dbo.AUDIT_LOG SET Action_Date = @retDate WHERE Log_ID > @auditFrom;

            SET @i = @i + 1;
        END TRY
        BEGIN CATCH
            -- مرتجع مرفوض (كمية أكبر من المباع مثلاً) — بنجرب فاتورة تانية
            INSERT INTO @retDone (InvoiceID, PartID) VALUES (@retInv, @retPart);
        END CATCH
    END
    ELSE
        BREAK;
END

/* -------------------------------------------------------------------------------------
   14) تسويات الجرد (بتخلق حالات نقص مخزون حقيقية للاختبار)
   ------------------------------------------------------------------------------------- */
PRINT N'>>> تسويات الجرد...';

DECLARE @adjPart INT, @adjStock INT, @adjMin INT, @adjDelta INT, @adjDate DATETIME2;

SET @i = 1;
WHILE @i <= @AdjustCount
BEGIN
    SET @adjPart = NULL;

    SELECT TOP 1 @adjPart = Part_ID, @adjStock = Current_Stock, @adjMin = Min_Limit
    FROM dbo.INVENTORY
    WHERE Is_Deleted = 0
    ORDER BY CHECKSUM(NEWID());

    IF @adjStock > @adjMin
        SET @adjDelta = -(@adjStock - @adjMin + (ABS(CHECKSUM(NEWID())) % 4));   -- ينزل تحت الحد الأدنى
    ELSE
        SET @adjDelta = 5 + (ABS(CHECKSUM(NEWID())) % 16);                       -- جرد زايد

    IF @adjStock + @adjDelta < 0 SET @adjDelta = -@adjStock;
    IF @adjDelta = 0 SET @adjDelta = 1;

    SET @adjDate = DATEADD(DAY, ABS(CHECKSUM(NEWID())) % @totalDays, CAST(@StartDate AS DATETIME2));

    SELECT @auditFrom = ISNULL(MAX(Log_ID), 0) FROM dbo.AUDIT_LOG;

    EXEC dbo.sp_Inventory_AdjustStock
         @PartID         = @adjPart,
         @Delta          = @adjDelta,
         @MovementTypeID = @MT_Count,
         @UserID         = @UserID,
         @Remarks        = N'تسوية جرد (بيانات تجريبية)';

    UPDATE dbo.AUDIT_LOG SET Action_Date = @adjDate WHERE Log_ID > @auditFrom;

    SET @i = @i + 1;
END

/* -------------------------------------------------------------------------------------
   15) تغييرات الأسعار
   ------------------------------------------------------------------------------------- */
PRINT N'>>> تغييرات الأسعار...';

DECLARE @phPart INT, @phPrice DECIMAL(18,2);

SET @i = 1;
WHILE @i <= @PriceChangeCount
BEGIN
    SET @phPart = NULL;

    SELECT TOP 1 @phPart = Part_ID, @phPrice = Selling_Price
    FROM dbo.INVENTORY WHERE Is_Deleted = 0 ORDER BY CHECKSUM(NEWID());

    SET @phPrice = ROUND(@phPrice * (1.05 + (ABS(CHECKSUM(NEWID())) % 11) / 100.0), 2);

    EXEC dbo.sp_Inventory_UpdatePrice
         @PartID         = @phPart,
         @NewSellingPrice = @phPrice,
         @UserID         = @UserID;

    SET @i = @i + 1;
END

/* -------------------------------------------------------------------------------------
   16) توافق السيارات (300 × @Scale سطر)
   ------------------------------------------------------------------------------------- */
PRINT N'>>> توافق السيارات...';

DECLARE @Makes TABLE (n INT PRIMARY KEY, Make NVARCHAR(100), Model NVARCHAR(100), Years NVARCHAR(20));
INSERT INTO @Makes (n, Make, Model, Years) VALUES
 ( 1,N'تويوتا',   N'كورولا',   N'2014-2019'),
 ( 2,N'تويوتا',   N'ياريس',    N'2012-2018'),
 ( 3,N'تويوتا',   N'هايلكس',   N'2016-2021'),
 ( 4,N'هيونداي',  N'إلنترا',   N'2016-2020'),
 ( 5,N'هيونداي',  N'أكسنت',    N'2013-2019'),
 ( 6,N'هيونداي',  N'توسان',    N'2015-2020'),
 ( 7,N'كيا',      N'سيراتو',   N'2015-2020'),
 ( 8,N'كيا',      N'ريو',      N'2012-2017'),
 ( 9,N'كيا',      N'سبورتاج',  N'2016-2021'),
 (10,N'نيسان',    N'صني',      N'2013-2019'),
 (11,N'نيسان',    N'قشقاي',    N'2015-2020'),
 (12,N'نيسان',    N'تيدا',     N'2010-2016'),
 (13,N'شيفروليه', N'أوبترا',   N'2010-2016'),
 (14,N'شيفروليه', N'لانوس',    N'2008-2015'),
 (15,N'شيفروليه', N'أفيو',     N'2012-2018'),
 (16,N'فيات',     N'بونتو',    N'2010-2017'),
 (17,N'فيات',     N'لينيا',    N'2009-2016'),
 (18,N'ميتسوبيشي',N'لانسر',    N'2010-2017'),
 (19,N'ميتسوبيشي',N'باجيرو',   N'2014-2020'),
 (20,N'سكودا',    N'أوكتافيا', N'2013-2019'),
 (21,N'سكودا',    N'فابيا',    N'2011-2018'),
 (22,N'رينو',     N'لوجان',    N'2013-2020'),
 (23,N'رينو',     N'ميجان',    N'2010-2016'),
 (24,N'بيجو',     N'301',      N'2014-2020'),
 (25,N'بيجو',     N'308',      N'2012-2019'),
 (26,N'أوبل',     N'أسترا',    N'2010-2016'),
 (27,N'فولكس',    N'جولف',     N'2012-2019'),
 (28,N'فولكس',    N'بولو',     N'2011-2018'),
 (29,N'مرسيدس',   N'C180',     N'2012-2019'),
 (30,N'بي إم دبليو', N'318',   N'2011-2018');

INSERT INTO dbo.CAR_COMPATIBILITY (Part_ID, Car_Make, Car_Model, Year_Range)
SELECT TOP (@CompatCount) p.PartID, m.Make, m.Model, m.Years
FROM @PartTbl p
CROSS JOIN @Makes m
WHERE ((p.n * 31 + m.n) % 17) = 0
ORDER BY p.n, m.n;

/* -------------------------------------------------------------------------------------
   17) تصحيح التواريخ
   -------------------------------------------------------------------------------------
   إجراءات البرنامج بتسجل تاريخ حركة الخزنة وسجل المخزون بـ GETDATE() (وقت التنفيذ) مش
   بتاريخ العملية نفسها. عشان التقارير بالفترة تطلع صح على البيانات التجريبية، بنصحح
   التواريخ هنا ونعيد حساب الرصيد الجاري بعدها.
   (ده كمان بيوريكم فرق حقيقي في البرنامج: فاتورة بتاريخ الشهر اللي فات بتحصيلها بيتسجل
    في الخزنة بتاريخ النهارده — شوف تقرير التدفق النقدي.)
   ------------------------------------------------------------------------------------- */
PRINT N'>>> تصحيح تواريخ الخزنة وسجلات التدقيق...';

UPDATE tl SET Action_Date = si.Date_Time
FROM dbo.TREASURY_LOG tl
JOIN dbo.SALES_INVOICES si ON si.Invoice_ID = tl.Invoice_ID;

UPDATE tl SET Action_Date = CAST(e.Expense_Date AS DATETIME2)
FROM dbo.TREASURY_LOG tl
JOIN dbo.EXPENSES e ON e.Expense_ID = tl.Expense_ID;

UPDATE tl SET Action_Date = po.Order_Date
FROM dbo.TREASURY_LOG tl
JOIN dbo.PURCHASE_ORDERS po ON po.PO_ID = tl.PO_ID;

UPDATE tl SET Action_Date = CAST(p.Payment_Date AS DATETIME2)
FROM dbo.TREASURY_LOG tl
JOIN dbo.PAYROLL p ON p.Payroll_ID = tl.Payroll_ID;

UPDATE tl SET Action_Date = CAST(a.Advance_Date AS DATETIME2)
FROM dbo.TREASURY_LOG tl
JOIN dbo.ADVANCES a ON a.Advance_ID = tl.Advance_ID;

-- الإيداعات اليدوية (رأس المال والتغذية) مالهاش كيان مرتبط: بنحطها في أول الفترة
UPDATE dbo.TREASURY_LOG
SET Action_Date = DATEADD(HOUR, 8, CAST(@StartDate AS DATETIME2))
WHERE Invoice_ID IS NULL AND Expense_ID IS NULL AND PO_ID IS NULL
  AND Payroll_ID IS NULL AND Advance_ID IS NULL;

-- سجل المخزون: حركات البيع بتاخد تاريخ الفاتورة
UPDATE al SET Action_Date = si.Date_Time
FROM dbo.AUDIT_LOG al
JOIN dbo.SALES_INVOICES si
  ON al.Remarks = N'بيع - فاتورة رقم ' + CAST(si.Invoice_ID AS NVARCHAR(20));

-- سجل التدقيق المالي: تاريخ الحركة = تاريخ الكيان المرتبط
UPDATE f SET Action_Date = si.Date_Time
FROM dbo.FINANCIAL_AUDIT_LOG f
JOIN dbo.SALES_INVOICES si ON f.Entity_Type = N'SalesInvoice' AND f.Entity_ID = si.Invoice_ID;

UPDATE f SET Action_Date = CAST(e.Expense_Date AS DATETIME2)
FROM dbo.FINANCIAL_AUDIT_LOG f
JOIN dbo.EXPENSES e ON f.Entity_Type = N'Expense' AND f.Entity_ID = e.Expense_ID;

UPDATE f SET Action_Date = po.Order_Date
FROM dbo.FINANCIAL_AUDIT_LOG f
JOIN dbo.PURCHASE_ORDERS po ON f.Entity_Type = N'PurchaseOrder' AND f.Entity_ID = po.PO_ID;

UPDATE f SET Action_Date = CAST(p.Payment_Date AS DATETIME2)
FROM dbo.FINANCIAL_AUDIT_LOG f
JOIN dbo.PAYROLL p ON f.Entity_Type = N'Payroll' AND f.Entity_ID = p.Payroll_ID;

UPDATE f SET Action_Date = CAST(a.Advance_Date AS DATETIME2)
FROM dbo.FINANCIAL_AUDIT_LOG f
JOIN dbo.ADVANCES a ON f.Entity_Type = N'Advance' AND f.Entity_ID = a.Advance_ID;

UPDATE f SET Action_Date = CAST(r.Return_Date AS DATETIME2)
FROM dbo.FINANCIAL_AUDIT_LOG f
JOIN dbo.RETURNS r ON f.Entity_Type = N'Return' AND f.Entity_ID = r.Return_ID;

-- إعادة حساب الرصيد الجاري في الخزنة بالترتيب الزمني الصح
;WITH Ordered AS
(
    SELECT Transation_ID,
           SUM(Amount) OVER (ORDER BY Action_Date, Transation_ID
                             ROWS UNBOUNDED PRECEDING) AS Running
    FROM dbo.TREASURY_LOG
)
UPDATE tl
SET tl.Balance_After = o.Running
FROM dbo.TREASURY_LOG tl
JOIN Ordered o ON o.Transation_ID = tl.Transation_ID;

-- تواريخ الإنشاء بتاعة الصفوف
UPDATE dbo.SALES_INVOICES SET Created_At = Date_Time;
UPDATE dbo.PURCHASE_ORDERS SET Created_At = Order_Date;
UPDATE dbo.RETURNS         SET Created_At = CAST(Return_Date AS DATETIME2);
UPDATE dbo.EXPENSES        SET Created_At = CAST(Expense_Date AS DATETIME2);
UPDATE dbo.ADVANCES        SET Created_At = CAST(Advance_Date AS DATETIME2);
UPDATE dbo.PAYROLL         SET Created_At = CAST(Payment_Date AS DATETIME2);
UPDATE dbo.CUSTOMERS       SET Created_At = CAST(@StartDate AS DATETIME2);
UPDATE dbo.INVENTORY       SET Created_At = CAST(@StartDate AS DATETIME2),
                               Updated_At = CAST(@EndDate AS DATETIME2);

/* -------------------------------------------------------------------------------------
   18) ملخص
   ------------------------------------------------------------------------------------- */
PRINT N'';
PRINT N'>>> تم. ملخص البيانات اللي اتولدت:';

SELECT N'الموردين'            AS [الجدول], COUNT(*) AS [عدد الصفوف] FROM dbo.SUPPLIERS
UNION ALL SELECT N'الموظفين',            COUNT(*) FROM dbo.EMPLOYEES
UNION ALL SELECT N'الأصناف',             COUNT(*) FROM dbo.INVENTORY
UNION ALL SELECT N'العملاء',             COUNT(*) FROM dbo.CUSTOMERS
UNION ALL SELECT N'أوامر الشراء',        COUNT(*) FROM dbo.PURCHASE_ORDERS
UNION ALL SELECT N'سطور أوامر الشراء',   COUNT(*) FROM dbo.PURCHASE_ORDER_DETAILS
UNION ALL SELECT N'فواتير البيع',        COUNT(*) FROM dbo.SALES_INVOICES
UNION ALL SELECT N'سطور الفواتير',       COUNT(*) FROM dbo.INVOICE_DETAILS
UNION ALL SELECT N'المرتجعات',           COUNT(*) FROM dbo.RETURNS
UNION ALL SELECT N'المصروفات',           COUNT(*) FROM dbo.EXPENSES
UNION ALL SELECT N'المرتبات',            COUNT(*) FROM dbo.PAYROLL
UNION ALL SELECT N'السلف',               COUNT(*) FROM dbo.ADVANCES
UNION ALL SELECT N'حركات الخزنة',        COUNT(*) FROM dbo.TREASURY_LOG
UNION ALL SELECT N'حركات المخزون',       COUNT(*) FROM dbo.AUDIT_LOG
UNION ALL SELECT N'سجل التدقيق المالي',  COUNT(*) FROM dbo.FINANCIAL_AUDIT_LOG
UNION ALL SELECT N'تاريخ الأسعار',       COUNT(*) FROM dbo.PRICE_HISTORY
UNION ALL SELECT N'توافق السيارات',      COUNT(*) FROM dbo.CAR_COMPATIBILITY
ORDER BY 1;

SELECT dbo.fn_Treasury_GetCurrentBalance() AS [رصيد الخزنة الحالي],
       (SELECT COUNT(*) FROM dbo.INVENTORY WHERE Is_Deleted = 0 AND Current_Stock <= Min_Limit) AS [أصناف تحت الحد الأدنى],
       (SELECT COUNT(*) FROM dbo.INVENTORY WHERE Is_Deleted = 0 AND Current_Stock = 0)         AS [أصناف صفر],
       (SELECT COUNT(*) FROM dbo.CUSTOMERS WHERE Total_Balance > 0)                            AS [عملاء عليهم مديونية],
       (SELECT ISNULL(SUM(Total_Balance), 0) FROM dbo.CUSTOMERS)                               AS [إجمالي المديونية],
       (SELECT COUNT(*) FROM dbo.SUPPLIERS WHERE Supplier_Balance > 0)                         AS [موردين لهم مستحقات];

PRINT N'';
PRINT N'افتح البرنامج وجرّب: المخزون، سجل النشاط، فاتورة جديدة، الأصناف المنخفضة، التدفق النقدي.';
PRINT N'لتجربة أضخم: غيّر @Scale لـ 10 وأعد تشغيل السكريبت (بيمسح ويعيد البناء).';
GO
