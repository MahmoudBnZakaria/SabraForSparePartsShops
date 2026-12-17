using Microsoft.Data.SqlClient;
using Sabra.DataLayer;


namespace Sabra.LogicLayer
{
    public abstract class clsBusinessBase
    {
        protected static OperationResult Execute(Func<OperationResult> action)
        {
            try { return action(); }
            catch (LookupMissingException ex)
            {
                clsLogger.Warning(ex.Message, "lookup");
                return OperationResult.Fail(ex.Message, FailureKind.Validation);
            }
            catch (SqlException ex)
            {
                clsLogger.Error($"SQL error {ex.Number}: {ex.Message}", ex, "sql");
                return OperationResult.Fail(Translate(ex), FailureKind.Connection);
            }
            catch (Exception ex)
            {
                clsLogger.Error(ex, "business");
                return OperationResult.Fail("حدث خطأ غير متوقع: " + ex.Message, FailureKind.Unexpected);
            }
        }

        protected static OperationResult<T> Execute<T>(Func<OperationResult<T>> action)
        {
            try { return action(); }
            catch (LookupMissingException ex)
            {
                clsLogger.Warning(ex.Message, "lookup");
                return OperationResult<T>.Fail(ex.Message, FailureKind.Validation);
            }
            catch (SqlException ex)
            {
                clsLogger.Error($"SQL error {ex.Number}: {ex.Message}", ex, "sql");
                return OperationResult<T>.Fail(Translate(ex), FailureKind.Connection);
            }
            catch (Exception ex)
            {
                clsLogger.Error(ex, "business");
                return OperationResult<T>.Fail("حدث خطأ غير متوقع: " + ex.Message, FailureKind.Unexpected);
            }
        }

        protected static string Translate(SqlException ex)
        {
            switch (ex.Number)
            {
                case 2627:
                case 2601: return "البيانات دي مسجلة قبل كده (تكرار غير مسموح).";
                case 547: return "العملية دي مرتبطة ببيانات تانية في النظام ولا يمكن تنفيذها.";
                case 1205: return "حصل تعارض مع عملية تانية، جرّب تاني.";
                case 53:
                case 4060:
                case 18456: return "تعذر الاتصال بقاعدة البيانات، راجع إعدادات الاتصال.";
                case -2: return "استغرقت العملية وقتًا طويلًا وتم إيقافها، جرّب تاني.";
                default: return ex.Message;
            }
        }

        protected static OperationResult RequireLogin()
            => clsAppSession.IsLoggedIn ? OperationResult.Ok() : OperationResult.Fail("يجب تسجيل الدخول أولاً.");

        protected static OperationResult RequirePermission(Permission permission, string action)
            => clsAppSession.IsLoggedIn
               ? (clsAppSession.Has(permission) ? OperationResult.Ok() : OperationResult.Fail($"مالكش صلاحية {action}."))
               : OperationResult.Fail("يجب تسجيل الدخول أولاً.");

        /// <summary>
        /// حراسة للقراءات اللي بترجع نتيجة: بترجع نتيجة فاشلة لو المستخدم مش داخل
        /// أو مش عنده الصلاحية، وبترجع null لو مسموح — عشان تتكتب في سطر واحد مع ??.
        /// </summary>
        protected static OperationResult<T> PermissionFailure<T>(Permission permission, string action)
        {
            var guard = RequirePermission(permission, action);
            return guard.Success ? null : OperationResult<T>.Fail(guard.Message);
        }
    }

}
