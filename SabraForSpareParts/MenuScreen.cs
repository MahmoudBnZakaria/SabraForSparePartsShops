using Sabra.LogicLayer;
using System;
using System.Collections.Generic;

namespace SabraForSpareParts
{
    /// <summary>
    /// ربط كل شاشة بالوحدة (Module) اللي بتحميها.
    ///
    /// الصلاحيات في النظام كله enum واحد بس: Sabra.LogicLayer.Permission،
    /// وهو نفسه اللي بيتخزن في Users.Permissions واللي طبقة المنطق بتتحقق منه.
    /// القائمة الجانبية والملاحة بيستخدموا نفس الجدول ده، فمستحيل الواجهة
    /// والمنطق يتفقوا على حاجة ويختلفوا على غيرها.
    /// </summary>
    public static class MenuPermissions
    {
        private static readonly Dictionary<MenuScreen, Permission> Map = new Dictionary<MenuScreen, Permission>
        {
            // الرئيسية مفتوحة لأي مستخدم داخل
            { MenuScreen.Main, Permission.None },

            // المخزون
            { MenuScreen.InventoryList, Permission.Inventory },
            { MenuScreen.AddPart, Permission.Inventory },
            { MenuScreen.InventoryAlerts, Permission.Inventory },
            { MenuScreen.CarCompatibility, Permission.Inventory },
            { MenuScreen.InventoryTransaction, Permission.Inventory },

            // المبيعات
            { MenuScreen.NewInvoice, Permission.Sales },
            { MenuScreen.InvoicesList, Permission.Sales },
            { MenuScreen.Returns, Permission.Sales },
            { MenuScreen.Customers, Permission.Sales },
            { MenuScreen.CustomerStatement, Permission.Sales },

            // المشتريات
            { MenuScreen.NewPurchaseOrder, Permission.Purchases },
            { MenuScreen.PurchaseOrdersList, Permission.Purchases },
            { MenuScreen.ReceiveGoods, Permission.Purchases },
            { MenuScreen.Suppliers, Permission.Purchases },
            { MenuScreen.SupplierStatement, Permission.Purchases },

            // الخزنة
            { MenuScreen.Treasury, Permission.Treasury },
            { MenuScreen.Expenses, Permission.Treasury },
            { MenuScreen.CashFlow, Permission.Treasury },

            // المرتبات
            { MenuScreen.Salaries, Permission.Payroll },
            { MenuScreen.Advances, Permission.Payroll },

            // التقارير
            { MenuScreen.Reports, Permission.Reports },

            // الإدارة
            { MenuScreen.Employees, Permission.UsersAdmin },
            { MenuScreen.Users, Permission.UsersAdmin },
            { MenuScreen.Settings, Permission.UsersAdmin },
            { MenuScreen.Backup, Permission.UsersAdmin },
            { MenuScreen.ActivityLog, Permission.UsersAdmin }
        };

        /// <summary>الوحدة اللي بتحمي الشاشة دي.</summary>
        public static Permission RequiredFor(MenuScreen screen)
            => Map.TryGetValue(screen, out var permission) ? permission : Permission.None;

        /// <summary>هل المستخدم الحالي مسموح له يفتح الشاشة دي؟</summary>
        public static bool IsAllowed(MenuScreen screen)
        {
            var required = RequiredFor(screen);

            return required == Permission.None || clsAppSession.Has(required);
        }

        /// <summary>الشاشات المسموح بها للمستخدم الحالي.</summary>
        public static IEnumerable<MenuScreen> AllowedScreens()
        {
            foreach (MenuScreen screen in Enum.GetValues(typeof(MenuScreen)))
                if (IsAllowed(screen))
                    yield return screen;
        }
    }


    public static class MenuScreenExtensions
        {
            public static string GetDisplayName(this MenuScreen screen)
            {
                return screen switch
                {
                    MenuScreen.Main => "الرئيسية",
                    MenuScreen.InventoryList => "قائمة المخزون",
                    MenuScreen.AddPart => "إضافة قطعة",
                    MenuScreen.InventoryAlerts => "تنبيهات المخزون",
                    MenuScreen.CarCompatibility => "توافق السيارات",
                    MenuScreen.InventoryTransaction => "سجل الحركة",
                    MenuScreen.NewInvoice => "فاتورة جديدة",
                    MenuScreen.InvoicesList => "قائمة الفواتير",
                    MenuScreen.Returns => "المرتجعات",
                    MenuScreen.NewPurchaseOrder => "أمر شراء جديد",
                    MenuScreen.PurchaseOrdersList => "قائمة الأوامر",
                    MenuScreen.ReceiveGoods => "استلام بضاعة",
                    MenuScreen.Customers => "العملاء",
                    MenuScreen.CustomerStatement => "كشف حساب عميل",
                    MenuScreen.Suppliers => "الموردين",
                    MenuScreen.SupplierStatement => "كشف حساب مورد",
                    MenuScreen.Treasury => "الخزانة",
                    MenuScreen.Expenses => "المصروفات",
                    MenuScreen.Salaries => "الرواتب",
                    MenuScreen.Advances => "السلف",
                    MenuScreen.Reports => "التقارير",
                    MenuScreen.CashFlow => "التدفق النقدي (Cash Flow)",
                    MenuScreen.Employees => "الموظفين",
                    MenuScreen.Users => "المستخدمين",
                    MenuScreen.Settings => "الإعدادات",
                    MenuScreen.Backup => "النسخ الاحتياطي",
                    MenuScreen.ActivityLog => "سجل الأنشطة",
                    _ => "غير محدد"
                };
            }
        }



    /// <summary>
    /// كل شاشة (وبالتبعية كل صلاحية) موجودة في القائمة الجانبية ucMenue.
    /// اسم كل قيمة هنا هو نفسه المفروض يتخزن في جدول الصلاحيات بالداتابيز
    /// لو هتستخدم الأوفرلود اللي بياخد قائمة string في ApplyPermissions.
    /// </summary>
    public enum MenuScreen
    {
        Main,                   // الرئيسية
        InventoryList,          // قائمة المخزون
        AddPart,                // إضافة قطعة
        InventoryAlerts,        // تنبيهات المخزون
        CarCompatibility,       // توافق السيارات
        InventoryTransaction,   // سجل الحركة
        NewInvoice,             // فاتورة جديدة
        InvoicesList,           // قائمة الفواتير
        Returns,                // المرتجعات
        NewPurchaseOrder,       // أمر شراء جديد
        PurchaseOrdersList,     // قائمة الأوامر
        ReceiveGoods,           // استلام بضاعة
        Customers,              // العملاء
        CustomerStatement,      // كشف حساب عميل
        Suppliers,              // الموردين
        SupplierStatement,      // كشف حساب مورد
        Treasury,               // الخزانة
        Expenses,               // المصروفات
        Salaries,               // الرواتب
        Advances,               // السلف
        Reports,                // التقارير
        CashFlow,               // Cash Flow
        Employees,              // الموظفين
        Users,                  // المستخدمين
        Settings,               // الإعدادات
        Backup,                 // نسخ احتياطي
        ActivityLog             // سجل الأنشطة
    }

    /// <summary>
    /// بيانات الحدث اللي بيبعته ucMenue لما المستخدم يدوس على أي زرار.
    /// الفورم اللي حاطة الكنترول (frmMain) هي اللي تستقبل الحدث وتقرر
    /// تفتح أنهي شاشة فعليًا.
    /// </summary>
    public class MenuScreenSelectedEventArgs : EventArgs
    {
        public MenuScreen Screen { get; }

        public MenuScreenSelectedEventArgs(MenuScreen screen)
        {
            Screen = screen;
        }
    }
}