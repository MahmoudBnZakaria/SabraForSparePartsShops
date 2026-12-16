using System;

namespace Sabra.LogicLayer
{
    /// <summary>
    /// صلاحية دقيقة لكل شاشة (٢٧ شاشة). البتات ٠..٢٦.
    /// دي نفس الصلاحيات اللي في Permissions.cs في الواجهة، بس متعرّفة هنا
    /// عشان طبقة المنطق تقدر تتحقق منها من غير ما تعتمد على الواجهة.
    /// </summary>
    [Flags]
    public enum ScreenPermission
    {
        None = 0,
        Main = 1 << 0,
        InventoryList = 1 << 1,
        AddPart = 1 << 2,
        InventoryAlerts = 1 << 3,
        CarCompatibility = 1 << 4,
        InventoryTransaction = 1 << 5,
        NewInvoice = 1 << 6,
        InvoicesList = 1 << 7,
        Returns = 1 << 8,
        NewPurchaseOrder = 1 << 9,
        PurchaseOrdersList = 1 << 10,
        ReceiveGoods = 1 << 11,
        Customers = 1 << 12,
        CustomerStatement = 1 << 13,
        Suppliers = 1 << 14,
        SupplierStatement = 1 << 15,
        Treasury = 1 << 16,
        Expenses = 1 << 17,
        Salaries = 1 << 18,
        Advances = 1 << 19,
        Reports = 1 << 20,
        CashFlow = 1 << 21,
        Employees = 1 << 22,
        Users = 1 << 23,
        Settings = 1 << 24,
        Backup = 1 << 25,
        ActivityLog = 1 << 26
    }

    /// <summary>
    /// تحويل الصلاحيات القديمة (٨ وحدات) للصلاحيات الدقيقة الجديدة.
    /// القاعدة: اتحاد الشاشات اللي الوحدة القديمة كانت بتفتحها وبس.
    /// </summary>
    public static class clsScreenPermissions
    {
        /// <summary>
        /// علامة إن القيمة في الداتابيز بقت بالشكل الجديد. البت ٢٧ مش مستخدم في أي صلاحية،
        /// ووجودها بيمنع أي لبس بين القيم القديمة (Sales = 1) والجديدة (Main = 1).
        /// </summary>
        public const int GranularMarker = 1 << 27;

        /// <summary>كل الصلاحيات الدقيقة (٠x7FFFFFF) زي ما اتفق في سكربت الترحيل.</summary>
        public const int AllScreens = (1 << 27) - 1;

        /// <summary>
        /// القيم القديمة (الثمانية وحدات) كلها ≤ 255. أي قيمة فيها بت فوق الثمانية
        /// يبقى مش من النظام القديم، فبنعتبرها بالشكل الجديد.
        /// </summary>
        public static bool IsGranular(int stored) =>
            (stored & GranularMarker) != 0 || (stored & ~0xFF) != 0;

        /// <summary>البتات المعروفة بس (الـ٢٧ صلاحية)، وأي بت تاني بيتشال.</summary>
        public static int Normalize(int stored) =>
            IsGranular(stored)
                ? (stored & AllScreens)
                : FromLegacy(stored);

        /// <summary>
        /// true لو القيمة المخزنة فيها بتات مش من الـ٢٧ صلاحية المعروفة
        /// (زي 2147483647 أو 2111 اللي طلعوا في بيانات محمود).
        /// </summary>
        public static bool HasUnknownBits(int stored) =>
            (stored & ~AllScreens & ~GranularMarker) != 0;

        /// <summary>بيحول قيمة الصلاحيات القديمة لاتحاد الشاشات المقابل ليها.</summary>
        public static int FromLegacy(int legacy)
        {
            if (legacy == 0)
                return (int)ScreenPermission.Main;

            if ((legacy & 0xFF) == 0xFF)
                return AllScreens;

            int result = (int)ScreenPermission.Main;

            if ((legacy & 1) != 0)      // Sales
                result |= (int)(ScreenPermission.NewInvoice | ScreenPermission.InvoicesList |
                                ScreenPermission.Returns | ScreenPermission.Customers |
                                ScreenPermission.CustomerStatement);

            if ((legacy & 2) != 0)      // Inventory
                result |= (int)(ScreenPermission.InventoryList | ScreenPermission.AddPart |
                                ScreenPermission.InventoryAlerts | ScreenPermission.CarCompatibility |
                                ScreenPermission.InventoryTransaction);

            if ((legacy & 4) != 0)      // Purchases
                result |= (int)(ScreenPermission.NewPurchaseOrder | ScreenPermission.PurchaseOrdersList |
                                ScreenPermission.ReceiveGoods | ScreenPermission.Suppliers |
                                ScreenPermission.SupplierStatement);

            if ((legacy & 8) != 0)      // Treasury
                result |= (int)(ScreenPermission.Treasury | ScreenPermission.Expenses |
                                ScreenPermission.CashFlow);

            if ((legacy & 16) != 0)     // Payroll
                result |= (int)(ScreenPermission.Salaries | ScreenPermission.Advances |
                                ScreenPermission.Employees);

            if ((legacy & 32) != 0)     // Reports
                result |= (int)(ScreenPermission.Reports | ScreenPermission.CashFlow);

            if ((legacy & 64) != 0)     // UsersAdmin
                result |= (int)(ScreenPermission.Users | ScreenPermission.Settings |
                                ScreenPermission.Backup | ScreenPermission.ActivityLog |
                                ScreenPermission.Employees);

            // VoidAndReverse (128): مالوش شاشة مقابل. اتدمج في Reports
            // عشان مفيش مستخدم يفتقد قدرة كان عنده، والتفريق التفصيلي
            // لازم يتحدد يدوي من شاشة المستخدمين.
            if ((legacy & 128) != 0)
                result |= (int)ScreenPermission.Reports;

            return result;
        }

        public static bool Has(int stored, ScreenPermission permission)
        {
            if (permission == ScreenPermission.None)
                return true;

            return (Normalize(stored) & (int)permission) == (int)permission;
        }
    }
}
