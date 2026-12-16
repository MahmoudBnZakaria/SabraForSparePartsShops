using Sabra.LogicLayer;
using System.Collections.Generic;

namespace SabraForSpareParts
{
    /// <summary>
    /// ربط كل شاشة (MenuScreen) بصلاحيتها الدقيقة (ScreenPermission) — خريطة ١:١.
    /// الصلاحيات نفسها متعرّفة في Sabra_LogicLayer/clsScreenPermissions.cs
    /// عشان طبقة المنطق والواجهة يستخدموا نفس البتات بالظبط.
    /// </summary>
    public static class ScreenPermissionMap
    {
        private static readonly Dictionary<MenuScreen, ScreenPermission> Map =
            new Dictionary<MenuScreen, ScreenPermission>
        {
            { MenuScreen.Main,                 ScreenPermission.Main },
            { MenuScreen.InventoryList,        ScreenPermission.InventoryList },
            { MenuScreen.AddPart,              ScreenPermission.AddPart },
            { MenuScreen.InventoryAlerts,      ScreenPermission.InventoryAlerts },
            { MenuScreen.CarCompatibility,     ScreenPermission.CarCompatibility },
            { MenuScreen.InventoryTransaction, ScreenPermission.InventoryTransaction },
            { MenuScreen.NewInvoice,           ScreenPermission.NewInvoice },
            { MenuScreen.InvoicesList,         ScreenPermission.InvoicesList },
            { MenuScreen.Returns,              ScreenPermission.Returns },
            { MenuScreen.NewPurchaseOrder,     ScreenPermission.NewPurchaseOrder },
            { MenuScreen.PurchaseOrdersList,   ScreenPermission.PurchaseOrdersList },
            { MenuScreen.ReceiveGoods,         ScreenPermission.ReceiveGoods },
            { MenuScreen.Customers,            ScreenPermission.Customers },
            { MenuScreen.CustomerStatement,    ScreenPermission.CustomerStatement },
            { MenuScreen.Suppliers,            ScreenPermission.Suppliers },
            { MenuScreen.SupplierStatement,    ScreenPermission.SupplierStatement },
            { MenuScreen.Treasury,             ScreenPermission.Treasury },
            { MenuScreen.Expenses,             ScreenPermission.Expenses },
            { MenuScreen.Salaries,             ScreenPermission.Salaries },
            { MenuScreen.Advances,             ScreenPermission.Advances },
            { MenuScreen.Reports,              ScreenPermission.Reports },
            { MenuScreen.CashFlow,             ScreenPermission.CashFlow },
            { MenuScreen.Employees,            ScreenPermission.Employees },
            { MenuScreen.Users,                ScreenPermission.Users },
            { MenuScreen.Settings,             ScreenPermission.Settings },
            { MenuScreen.Backup,               ScreenPermission.Backup },
            { MenuScreen.ActivityLog,          ScreenPermission.ActivityLog }
        };

        public static ScreenPermission RequiredFor(MenuScreen screen) =>
            Map.TryGetValue(screen, out ScreenPermission permission)
                ? permission
                : ScreenPermission.None;

        /// <summary>اسم الصلاحية بالعربي لصاحب المحل.</summary>
        public static string Label(ScreenPermission permission) => permission switch
        {
            ScreenPermission.Main => "الرئيسية",
            ScreenPermission.InventoryList => "قائمة المخزون",
            ScreenPermission.AddPart => "إضافة قطعة",
            ScreenPermission.InventoryAlerts => "تنبيهات المخزون",
            ScreenPermission.CarCompatibility => "توافق السيارات",
            ScreenPermission.InventoryTransaction => "سجل حركة المخزون",
            ScreenPermission.NewInvoice => "فاتورة جديدة",
            ScreenPermission.InvoicesList => "قائمة الفواتير",
            ScreenPermission.Returns => "المرتجعات",
            ScreenPermission.NewPurchaseOrder => "أمر شراء جديد",
            ScreenPermission.PurchaseOrdersList => "قائمة أوامر الشراء",
            ScreenPermission.ReceiveGoods => "استلام بضاعة",
            ScreenPermission.Customers => "العملاء",
            ScreenPermission.CustomerStatement => "كشف حساب عميل",
            ScreenPermission.Suppliers => "الموردين",
            ScreenPermission.SupplierStatement => "كشف حساب مورد",
            ScreenPermission.Treasury => "الخزنة",
            ScreenPermission.Expenses => "المصروفات",
            ScreenPermission.Salaries => "الرواتب",
            ScreenPermission.Advances => "السلف",
            ScreenPermission.Reports => "التقارير",
            ScreenPermission.CashFlow => "التدفق النقدي",
            ScreenPermission.Employees => "الموظفين",
            ScreenPermission.Users => "المستخدمين",
            ScreenPermission.Settings => "الإعدادات",
            ScreenPermission.Backup => "النسخ الاحتياطي",
            ScreenPermission.ActivityLog => "سجل الأنشطة",
            _ => permission.ToString()
        };
    }
}
