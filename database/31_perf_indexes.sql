/* =====================================================================================
   Sabra for Spare Parts — 31_perf_indexes.sql  (اختياري)
   -------------------------------------------------------------------------------------
   فهارس مبنية على الاستعلامات اللي البرنامج بينفّذها فعلاً.

   ليه الملف ده موجود؟
   الفهارس الحالية في 02_schema.sql كلها على عمود واحد، ومن غير INCLUDE. يعني أي تقرير
   بيجمع كمية أو تكلفة من INVOICE_DETAILS بيعمل Key Lookup على الصف الكامل لكل سطر، وأي
   تقرير بيقرأ فاتورة بيع بيعمل Lookup لكل فاتورة عشان يجيب المبالغ. الملف ده بيضيف
   الفهارس اللي بتغطي الاستعلامات دي، وبيشيل فهارس مكررة بتتكتب مع كل صف من غير أي فايدة.

   آمن للتشغيل أكتر من مرة (كل بيان محمي بـ IF NOT EXISTS / IF EXISTS).
   مش بيغيّر أي بيانات — فهارس بس. بس بياخد وقت ومكان على الديسك أول مرة.

   الترتيب: شغّله بعد 02_schema.sql وأي وقت بعدها. مش لازم يكون قبل 30_demo_database.sql.
   ===================================================================================== */

USE [SabraForSparePartsDatabase];
GO
SET NOCOUNT ON;
GO

/* =====================================================================================
   الجزء أ — فهارس جديدة (دي اللي بتحس بالفرق)
   ===================================================================================== */

/* أ-١  INVOICE_DETAILS(Part_ID) مع الأعمدة اللي التقارير بتحتاجها.
   بيخدم: V_Top_Selling_Parts، V_Fast_Moving_Stock، V_Dead_Stock، V_Reorder_Suggestion،
   V_Inventory_Detail — كلهم بيجمعوا SUM(Quantity) و SUM(Quantity*Unit_Cost) لكل صنف.
   قبل كده: كل سطر كان بيتعمل له Key Lookup للصف الكامل (المفتاح العنقودي Detail_ID).
   بعد كده: كل الأعمدة المطلوبة موجودة في الفهرس نفسه → مسح فهرس بس. */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_InvDetails_Part_Covering' AND object_id = OBJECT_ID(N'dbo.INVOICE_DETAILS'))
    CREATE NONCLUSTERED INDEX [IX_InvDetails_Part_Covering]
        ON [dbo].[INVOICE_DETAILS] ([Part_ID] ASC)
        INCLUDE ([Invoice_ID], [Quantity], [Line_Total], [Unit_Cost]);
GO

/* أ-٢  INVOICE_DETAILS(Invoice_ID) مع الأعمدة المحسوبة.
   بيخدم: V_Invoice_Profit (SUM(Quantity*Unit_Cost) لكل فاتورة)، V_Daily_Profit،
   وشاشة تفاصيل الفاتورة (sp_SalesInvoice_GetByID). */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_InvDetails_Invoice_Covering' AND object_id = OBJECT_ID(N'dbo.INVOICE_DETAILS'))
    CREATE NONCLUSTERED INDEX [IX_InvDetails_Invoice_Covering]
        ON [dbo].[INVOICE_DETAILS] ([Invoice_ID] ASC)
        INCLUDE ([Part_ID], [Quantity], [Line_Total], [Unit_Cost]);
GO

/* أ-٣  SALES_INVOICES(Date_Time) بكل المبالغ.
   بيخدم: sp_SalesInvoice_GetAll (شاشة الفواتير)، V_Sales_Summary، V_Invoice_Profit،
   V_Daily_Profit. الاستعلامات دي بتقرأ Total_Amount و Discount و Paid_Amount لكل فاتورة
   في الفترة، والفهرس الحالي بيغطي Final_Amount بس → Lookup لكل فاتورة. */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_SalesInv_DateTime_Covering' AND object_id = OBJECT_ID(N'dbo.SALES_INVOICES'))
    CREATE NONCLUSTERED INDEX [IX_SalesInv_DateTime_Covering]
        ON [dbo].[SALES_INVOICES] ([Date_Time] ASC)
        INCLUDE ([Customer_ID], [Employee_ID], [Total_Amount], [Discount], [Paid_Amount], [Payment_Status_ID]);
GO

/* أ-٤  TREASURY_LOG(Action_Date) بكل الأعمدة اللي التدفق النقدي بيقراها.
   بيخدم: V_Daily_Cash_Flow (اللي بيعمل ROW_NUMBER على كل الحركات)، V_Treasury_Flow،
   sp_Treasury_GetAll. الفهرس الحالي IX_Treasury_ActionDate_ID بيغطي Balance_After بس. */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Treasury_ActionDate_Covering' AND object_id = OBJECT_ID(N'dbo.TREASURY_LOG'))
    CREATE NONCLUSTERED INDEX [IX_Treasury_ActionDate_Covering]
        ON [dbo].[TREASURY_LOG] ([Action_Date] ASC)
        INCLUDE ([Amount], [Balance_After], [Invoice_ID], [Expense_ID], [PO_ID], [Payroll_ID], [Advance_ID]);
GO

/* أ-٥  AUDIT_LOG(Action_Date DESC, Part_ID) — شاشة سجل النشاط.
   بتفلتر بتاريخ و/أو صنف وبتعرض الأحدث الأول. الفهرس الحالي على Action_Date لوحده،
   وواحد تاني على Part_ID لوحده — مفيش فهرس بيخدم الاتنين مع بعض. */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AuditLog_Date_Part' AND object_id = OBJECT_ID(N'dbo.AUDIT_LOG'))
    CREATE NONCLUSTERED INDEX [IX_AuditLog_Date_Part]
        ON [dbo].[AUDIT_LOG] ([Action_Date] DESC, [Part_ID] ASC)
        INCLUDE ([Movement_Type_ID], [Quantity_Change], [User_ID]);
GO

/* أ-٦  PAYROLL(Month_Year) — شاشة المرتبات بتفلتر بالشهر.
   الفهرس الحالي (Employee_ID, Month_Year) مش بيفيد فلتر على الشهر لوحده. */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Payroll_MonthYear' AND object_id = OBJECT_ID(N'dbo.PAYROLL'))
    CREATE NONCLUSTERED INDEX [IX_Payroll_MonthYear]
        ON [dbo].[PAYROLL] ([Month_Year] ASC)
        INCLUDE ([Employee_ID], [Amount_Paid], [Deductions], [Bonuses], [Payment_Date]);
GO

/* أ-٧  RETURNS(Return_Date) — شاشة المرتجعات بتفلتر بالفترة. */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Returns_Date' AND object_id = OBJECT_ID(N'dbo.RETURNS'))
    CREATE NONCLUSTERED INDEX [IX_Returns_Date]
        ON [dbo].[RETURNS] ([Return_Date] ASC)
        INCLUDE ([Invoice_ID], [Part_ID], [Quantity], [Status_ID]);
GO

/* =====================================================================================
   الجزء ب — حذف فهارس مكررة أو بلا فايدة
   -------------------------------------------------------------------------------------
   كل واحد من دول بيتكتب مع كل INSERT/UPDATE على الجدول، وبياكل مكان، ومش بيخدم أي
   استعلام زيادة عن الفهرس اللي جنبه. حذفهم بيسرّع الكتابة (فواتير، حركات خزنة، أصناف).
   لو مش مرتاح، علّق السطور دي وشغّل الجزء أ لوحده — مش هيحصل أي مشكلة.
   ===================================================================================== */

/* ب-١  IX_Treasury_ActionDate — مكرر: نفس عمود البداية بتاع IX_Treasury_ActionDate_Covering
   اللي فوق، والـINCLUDE بتاعه أوسع. (IX_Treasury_Date كمان نفس العمود بالاتجاه التاني،
   وSQL Server بيقرأ الفهرس للأمام والخلف، فمش محتاج نسختين.) */
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Treasury_ActionDate' AND object_id = OBJECT_ID(N'dbo.TREASURY_LOG'))
    DROP INDEX [IX_Treasury_ActionDate] ON [dbo].[TREASURY_LOG];
GO

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Treasury_Date' AND object_id = OBJECT_ID(N'dbo.TREASURY_LOG'))
    DROP INDEX [IX_Treasury_Date] ON [dbo].[TREASURY_LOG];
GO

/* ب-٢  IX_PO_Date — مكرر مع IX_PurchaseOrders_OrderDate (نفس العمود، فرق الاتجاه بس). */
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PO_Date' AND object_id = OBJECT_ID(N'dbo.PURCHASE_ORDERS'))
    DROP INDEX [IX_PO_Date] ON [dbo].[PURCHASE_ORDERS];
GO

/* ب-٣  IX_SalesInv_DateTime — مكرر مع IX_SalesInvoices_DateTime (اللي فيه INCLUDE)،
   وIX_SalesInv_DateTime_Covering فوق بيغطي الباقي. */
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_SalesInv_DateTime' AND object_id = OBJECT_ID(N'dbo.SALES_INVOICES'))
    DROP INDEX [IX_SalesInv_DateTime] ON [dbo].[SALES_INVOICES];
GO

/* ب-٤  IX_InvDetails_Part — بيتم استبداله بـ IX_InvDetails_Part_Covering (نفس العمود + INCLUDE). */
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_InvDetails_Part' AND object_id = OBJECT_ID(N'dbo.INVOICE_DETAILS'))
   AND EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_InvDetails_Part_Covering' AND object_id = OBJECT_ID(N'dbo.INVOICE_DETAILS'))
    DROP INDEX [IX_InvDetails_Part] ON [dbo].[INVOICE_DETAILS];
GO

/* ب-٥  IX_FinancialAuditLog_Entity — نسخة تانية من IX_FinancialAudit_Entity
   (نفس الأعمدة: Entity_Type, Entity_ID). */
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_FinancialAuditLog_Entity' AND object_id = OBJECT_ID(N'dbo.FINANCIAL_AUDIT_LOG'))
   AND EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_FinancialAudit_Entity' AND object_id = OBJECT_ID(N'dbo.FINANCIAL_AUDIT_LOG'))
    DROP INDEX [IX_FinancialAuditLog_Entity] ON [dbo].[FINANCIAL_AUDIT_LOG];
GO

/* ب-٦  IX_Inventory_IsDeleted — فهرس على عمود Bit بقيمتين: المحسّن غالباً هيختار
   مسح الجدول بدله، فمش بيُستخدم، وبيتكتب مع كل صنف. */
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Inventory_IsDeleted' AND object_id = OBJECT_ID(N'dbo.INVENTORY'))
    DROP INDEX [IX_Inventory_IsDeleted] ON [dbo].[INVENTORY];
GO

PRINT N'تم تحديث الفهارس. شغّل الاستعلامات اللي في التقرير قبل وبعد عشان تشوف الفرق.';
GO
