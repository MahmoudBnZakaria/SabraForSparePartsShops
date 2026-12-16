/* =====================================================================================
   09_migrate_permissions.sql
   -------------------------------------------------------------------------------------
   ترحيل صلاحيات المستخدمين من النظام القديم (٨ وحدات) للنظام الجديد (٢٧ صلاحية شاشة).

   السكربت في جزئين:
     الجزء ١ — «مراجعة»: بيطبع لكل مستخدم القيمة القديمة والقيمة الجديدة المتوقعة.
                مفيش أي تعديل على الداتابيز في الجزء ده. محمود يراجعه الأول.
     الجزء ٢ — «تنفيذ»: بيعمل التحديث في ترانزاكشن واحدة، وبعدها بيطبع التوزيع النهائي.

   قاعدة التحويل (اتحاد الشاشات اللي الوحدة القديمة كانت بتفتحها وبس):
     Sales(1)        → NewInvoice | InvoicesList | Returns | Customers | CustomerStatement
     Inventory(2)    → InventoryList | AddPart | InventoryAlerts | CarCompatibility | InventoryTransaction
     Purchases(4)    → NewPurchaseOrder | PurchaseOrdersList | ReceiveGoods | Suppliers | SupplierStatement
     Treasury(8)     → Treasury | Expenses | CashFlow
     Payroll(16)     → Salaries | Advances | Employees
     Reports(32)     → Reports | CashFlow
     UsersAdmin(64)  → Users | Settings | Backup | ActivityLog | Employees
     VoidAndReverse(128) → مفيش شاشة مقابلة، فبيتدمج في Reports
     أي مستخدم = 255  → كل الصلاحيات (0x7FFFFFF)
     + Main لكل مستخدم نشط.

   ملاحظة على العلامة: البت ٢٧ (0x08000000) بيتحط كعلامة إن القيمة بالشكل الجديد،
   عشان البرنامج يفرّق بين Sales القديمة (=1) و Main الجديدة (=1). من غير العلامة
   دي أي مستخدم قديم كان هيتقرا غلط.
   ===================================================================================== */

SET NOCOUNT ON;
GO

/* ============================ الجزء ١ — مراجعة قبل التنفيذ ============================ */

;WITH Old AS (
    SELECT u.User_ID,
           u.Username,
           u.Is_Active,
           u.Permissions AS OldValue
    FROM dbo.Users u
)
SELECT User_ID,
       Username,
       Is_Active,
       OldValue,
       -- القيمة الجديدة المتوقعة
       CAST(
           134217728  -- العلامة (1 << 27)
         | CASE WHEN OldValue = 255 THEN 134217727 ELSE
               1  -- Main لكل مستخدم
             | CASE WHEN (OldValue & 1)   = 1 THEN 12736   ELSE 0 END  -- Sales
             | CASE WHEN (OldValue & 2)   = 2 THEN 62      ELSE 0 END  -- Inventory
             | CASE WHEN (OldValue & 4)   = 4 THEN 52736   ELSE 0 END  -- Purchases
             | CASE WHEN (OldValue & 8)   = 8 THEN 2293760 ELSE 0 END  -- Treasury
             | CASE WHEN (OldValue & 16)  = 16 THEN 4980736 ELSE 0 END -- Payroll
             | CASE WHEN (OldValue & 32)  = 32 THEN 3145728 ELSE 0 END -- Reports
             | CASE WHEN (OldValue & 64)  = 64 THEN 130023424 ELSE 0 END -- UsersAdmin
             | CASE WHEN (OldValue & 128) = 128 THEN 1048576 ELSE 0 END -- VoidAndReverse → Reports
           END AS INT) AS NewValue,
       -- الشاشات اللي هتتفتح للقيمة الجديدة (للمراجعة)
       CASE WHEN OldValue = 255 THEN N'كل الشاشات' ELSE
           STUFF(
             CASE WHEN (OldValue & 1)   = 1 THEN N'، فاتورة جديدة، قائمة الفواتير، المرتجعات، العملاء، كشف عميل' ELSE N'' END +
             CASE WHEN (OldValue & 2)   = 2 THEN N'، المخزون، إضافة قطعة، تنبيهات، توافق، سجل الحركة' ELSE N'' END +
             CASE WHEN (OldValue & 4)   = 4 THEN N'، أمر شراء، أوامر الشراء، استلام، موردين، كشف مورد' ELSE N'' END +
             CASE WHEN (OldValue & 8)   = 8 THEN N'، الخزنة، المصروفات، التدفق النقدي' ELSE N'' END +
             CASE WHEN (OldValue & 16)  = 16 THEN N'، الرواتب، السلف، الموظفين' ELSE N'' END +
             CASE WHEN (OldValue & 32)  = 32 THEN N'، التقارير، التدفق النقدي' ELSE N'' END +
             CASE WHEN (OldValue & 64)  = 64 THEN N'، المستخدمين، الإعدادات، النسخ الاحتياطي، سجل الأنشطة، الموظفين' ELSE N'' END +
             CASE WHEN (OldValue & 128) = 128 THEN N'، التقارير (بدل إلغاء الحركات)' ELSE N'' END,
             1, 2, N'')
       END AS ScreensAfter
FROM Old
ORDER BY User_ID;
GO

PRINT N'=== راجع الجدول اللي فوق. لو مظبوط، شغّل الجزء ٢ (اللي بعده) ===';
GO

/* =====================================================================================
   ⛔⛔⛔  الجزء ٢ (التنفيذ) مش آمن على بيانات حقيقية — متشغّلوش.  ⛔⛔⛔
   -------------------------------------------------------------------------------------
   السبب بالأرقام (من بيانات محمود الحقيقية):
       m.ibrahim   = 134217727   (= كل الـ٢٧ بت، مش قيمة من نظام الثمانية)
       s.abdallah  = 134217727
       y.hassan    = 2111        (فيها بتات مش موجودة في النظامين)
       m.kamal     = 4068769
       والـseed الأصلي بيحط للمدير 2147483647 (int.MaxValue).
   يعني القيم المخزنة مش produced by the old 8-unit system، والتحويل في الجزء ٢
   هيدّي صلاحيات غلط لأي مستخدم. الصح: تتظبط بالـ٢٧ checkbox من شاشة المستخدمين.
   ===================================================================================== */

/* ============================ الجزء ٢ — التنفيذ ============================ */
-- ⛔ متشيلش التعليق من البلوك ده (شوف التحذير اللي فوق).
/*
BEGIN TRY
    BEGIN TRANSACTION;

    UPDATE dbo.Users
    SET Permissions =
        CASE WHEN Permissions = 255 THEN 134217727 ELSE
            CASE WHEN Permissions & 1   = 1 THEN 12736   ELSE 0 END |
            CASE WHEN Permissions & 2   = 2 THEN 62      ELSE 0 END |
            CASE WHEN Permissions & 4   = 4 THEN 52736   ELSE 0 END |
            CASE WHEN Permissions & 8   = 8 THEN 2293760 ELSE 0 END |
            CASE WHEN Permissions & 16  = 16 THEN 4980736 ELSE 0 END |
            CASE WHEN Permissions & 32  = 32 THEN 3145728 ELSE 0 END |
            CASE WHEN Permissions & 64  = 64 THEN 130023424 ELSE 0 END |
            CASE WHEN Permissions & 128 = 128 THEN 1048576 ELSE 0 END |
            1
        END
        -- العلامة: القيمة بقت بالشكل الجديد
        | 134217728
    WHERE Permissions & 134217728 = 0;   -- بنحوّل اللي لسه قديم بس

    PRINT N'عدد المستخدمين اللي اتحولوا: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

    COMMIT TRANSACTION;

    -- التوزيع النهائي
    SELECT User_ID, Username, Is_Active, Permissions AS NewValue
    FROM dbo.Users
    ORDER BY User_ID;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    PRINT N'حصل خطأ، مفيش أي تغيير اتعمل: ' + ERROR_MESSAGE();
    THROW;
END CATCH
*/
GO
