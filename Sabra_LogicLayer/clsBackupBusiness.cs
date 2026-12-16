using Sabra.DataLayer;
using Sabra.DataLayer.DataAccess;
using Sabra.DataLayer.Models;

namespace Sabra.LogicLayer
{
    /// <summary>
    /// النسخ الاحتياطي والاسترجاع.
    ///
    /// القاعدة اللي الشاشة بتعتمد عليها: أي عملية بتقول "تمت" لازم تكون حصلت فعلاً.
    /// النسخة بتتعمل بـBACKUP DATABASE وبتتأكد بـRESTORE VERIFYONLY قبل ما نرجع نجاح،
    /// والاسترجاع بيتأكد إن الملف سليم قبل ما يلمس الداتابيز الحالية.
    /// </summary>
    public class clsBackupBusiness : clsBusinessBase
    {
        private readonly clsBackupDAL _dal = new clsBackupDAL();

        /// <summary>
        /// النسخ الاحتياطي والاسترجاع صلاحية إدارية. إخفاء الشاشة من القائمة مش حماية:
        /// أي مسار تنقّل بيفتحها لازم يعدّي من الفحص ده، خصوصًا الاسترجاع لأنه بيمسح الداتابيز الحالية.
        /// </summary>
        private static OperationResult RequireBackupAdmin()
            => RequirePermission(Permission.UsersAdmin, "النسخ الاحتياطي والاسترجاع");

        /// <summary>مجلد النسخ الافتراضي: تحت LOCALAPPDATA، مضمون إن البرنامج يقدر يكتب فيه.</summary>
        public string GetDefaultBackupFolder()
            => Path.Combine(clsConnectionManager.LocalAppDataFolder, "Backups");

        public OperationResult<clsDatabaseStatus> GetStatus() => Execute(() =>
        {
            var status = _dal.GetStatus();
            return OperationResult<clsDatabaseStatus>.Ok(status);
        });

        /// <summary>
        /// بيعمل نسخة احتياطية كاملة ويتأكد منها.
        /// بيرجع بيانات النسخة (المسار، الحجم، إنها اتأكدت) عشان الشاشة تعرضها للمستخدم.
        /// </summary>
        public OperationResult<clsBackupResult> CreateBackup(string folder, Action<int> progress = null) => Execute(() =>
        {
            var guard = RequireBackupAdmin();
            if (!guard.Success) return OperationResult<clsBackupResult>.Fail(guard.Message);

            if (string.IsNullOrWhiteSpace(folder))
                return OperationResult<clsBackupResult>.Fail("لازم تحدد مكان حفظ النسخة الاحتياطية.");

            try
            {
                Directory.CreateDirectory(folder);

                // نتأكد إن البرنامج نفسه يقدر يكتب في المجلد قبل ما نضرب الداتابيز.
                var probe = Path.Combine(folder, $".sabra_write_test_{Guid.NewGuid():N}.tmp");
                File.WriteAllText(probe, "test");
                File.Delete(probe);
            }
            catch (Exception ex)
            {
                return OperationResult<clsBackupResult>.Fail(
                    $"البرنامج مش قادر يكتب في المجلد: {folder}\n{ex.Message}");
            }

            var result = _dal.Backup(folder, progress);

            clsLogger.Info(
                $"نسخة احتياطية: {result.FilePath} ({result.SizeBytes} بايت) — فحص السلامة: {(result.Verified ? "ناجح" : "فاشل")} — المدة: {result.Duration.TotalSeconds:0.0} ثانية",
                "backup");

            if (!result.Verified)
                return OperationResult<clsBackupResult>.Fail(
                    $"النسخة اتعملت في {result.FilePath} لكن فحص السلامة فشل. متعتمدش على النسخة دي.");

            return OperationResult<clsBackupResult>.Ok(
                result,
                $"تم إنشاء النسخة الاحتياطية والتأكد منها: {Path.GetFileName(result.FilePath)} ({result.SizeText}).");
        });

        public OperationResult<bool> VerifyBackup(string backupFilePath) => Execute(() =>
        {
            var guard = RequireBackupAdmin();
            if (!guard.Success) return OperationResult<bool>.Fail(guard.Message);

            if (!File.Exists(backupFilePath))
                return OperationResult<bool>.Fail("ملف النسخة الاحتياطية غير موجود.");

            var ok = _dal.Verify(backupFilePath);
            return ok
                ? OperationResult<bool>.Ok(true, "الملف نسخة سليمة وقابلة للاسترجاع.")
                : OperationResult<bool>.Fail("الملف مش نسخة سليمة.");
        });

        /// <summary>
        /// استرجاع نسخة فوق الداتابيز الحالية.
        /// بيفحص الملف الأول، وبيفشل قبل أي لمس للداتابيز لو الملف مش سليم.
        /// </summary>
        public OperationResult RestoreBackup(string backupFilePath, Action<string> progress = null) => Execute(() =>
        {
            var guard = RequireBackupAdmin();
            if (!guard.Success) return guard;

            if (string.IsNullOrWhiteSpace(backupFilePath) || !File.Exists(backupFilePath))
                return OperationResult.Fail("ملف النسخة الاحتياطية غير موجود.");

            // فحص قبل الاسترجاع: ملف تالف كان هيقفل الداتابيز في نص العملية.
            if (!_dal.Verify(backupFilePath))
                return OperationResult.Fail("الملف مش نسخة سليمة، فالاسترجاع اتوقف قبل ما يلمس الداتابيز.");

            clsLogger.Warning($"بدء استرجاع نسخة: {backupFilePath}", "restore");

            _dal.Restore(backupFilePath, progress);

            clsLogger.Warning($"تم الاسترجاع من: {backupFilePath}", "restore");

            clsLookupCache.Clear();

            return OperationResult.Ok(
                "تم استرجاع النسخة بنجاح. اقفل البرنامج وافتحه تاني قبل ما تكمل شغل.");
        });

        public OperationResult<List<clsBackupFileItem>> ListBackups(string folder) => Execute(() =>
        {
            var guard = RequireBackupAdmin();
            if (!guard.Success) return OperationResult<List<clsBackupFileItem>>.Fail(guard.Message);

            var items = _dal.ListBackupFiles(folder);
            return OperationResult<List<clsBackupFileItem>>.Ok(items);
        });

        /// <summary>بيسيب أحدث <paramref name="keepCount"/> نسخة ويمسح الباقي.</summary>
        public OperationResult<int> CleanupOldBackups(string folder, int keepCount) => Execute(() =>
        {
            var guard = RequireBackupAdmin();
            if (!guard.Success) return OperationResult<int>.Fail(guard.Message);

            var deleted = _dal.CleanupOldBackups(folder, keepCount);
            return OperationResult<int>.Ok(deleted);
        });
    }
}
