using Sabra.DataLayer;
using Sabra.DataLayer.Models;

namespace Sabra.LogicLayer
{

    public static class clsAppSession
    {
        public static User CurrentUser { get; private set; }
        public static Employee CurrentEmployee { get; private set; }

        public static bool IsLoggedIn => CurrentUser != null;
        public static int UserID => CurrentUser?.UserID ?? 0;
        public static int EmployeeID => CurrentEmployee?.EmployeeID ?? CurrentUser?.EmployeeID ?? 0;

        public static bool IsManager =>
            CurrentEmployee != null &&
            !string.IsNullOrWhiteSpace(CurrentEmployee.PositionName) &&
            (CurrentEmployee.PositionName.Contains("مدير") ||
             CurrentEmployee.PositionName.Contains("Manager"));

        /// <summary>صلاحيات المستخدم الحالي كـBitmask واحد — نفس اللي بيتخزن في Users.Permissions.</summary>
        public static Permission Permissions =>
            IsLoggedIn ? (Permission)CurrentUser.Permissions : Permission.None;

        /// <summary>المدير عنده كل الصلاحيات، وغيره حسب الـ Bitwise في Users.Permissions.</summary>
        public static bool Has(Permission permission)
        {
            if (!IsLoggedIn) return false;
            if (IsManager) return true;

            int stored = CurrentUser.Permissions;

            // لو المستخدم بقى بصلاحيات الشاشات الدقيقة، بنحوّل الوحدة القديمة
            // لاتحاد الشاشات المقابل ليها ونشوف عنده أي واحدة منها.
            if (clsScreenPermissions.IsGranular(stored))
            {
                int screens = clsScreenPermissions.FromLegacy((int)permission);
                return (clsScreenPermissions.Normalize(stored) & screens) != 0;
            }

            return ((Permission)stored & permission) == permission;
        }


        public static void SetSession(User user, Employee employee)
        {
            CurrentUser = user;
            CurrentEmployee = employee;

            // اللوج بيسجل مين عمل إيه، وطبقة البيانات مش شايفة طبقة المنطق.
            clsAppSessionLite.SetUser(user?.Username);
        }

        public static void ClearSession()
        {
            CurrentUser = null;
            CurrentEmployee = null;
            clsAppSessionLite.Clear();
            clsLookupCache.Clear();
        }
    }
}