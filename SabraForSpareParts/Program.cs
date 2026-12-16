// ================================================================
//  PROGRAM ENTRY POINT
// ================================================================
using Sabra.DataLayer;
using SabraForSpareParts;
using System.Text;

static class Program
{
    [STAThread]
    static void Main()
    {
        // معالج أخطاء عام: أي خطأ مش متوقع بيتسجل في اللوج، والمستخدم بيشوف
        // رسالة مفهومة فيها مسار اللوج — بدل ما البرنامج يقفل فجأة من غير أثر.
        Application.ThreadException += (_, e) => HandleFatal(e.Exception, "ui-thread");
        AppDomain.CurrentDomain.UnhandledException += (_, e) => HandleFatal(e.ExceptionObject as Exception, "appdomain");
        TaskScheduler.UnobservedTaskException += (_, e) => HandleFatal(e.Exception, "task");

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        try
        {
            // الإعدادات بتتقري قبل أي حاجة، لأن شاشة الدخول بتضرب الداتابيز على طول.
            clsConnectionManager.Load(out var configError);

            clsLogger.Info(
                $"بدء التشغيل — الإصدار {Application.ProductVersion} — {clsConnectionManager.DescribeConnection()} — المصدر: {clsConnectionManager.Source}",
                "startup");

            if (!string.IsNullOrWhiteSpace(configError))
                clsLogger.Warning("مشكلة في ملف الإعدادات: " + configError, "startup");

            if (!clsConnectionManager.TestConnection(out var connectionError))
            {
                clsLogger.Warning("الاتصال بالداتابيز فشل عند بدء التشغيل: " + connectionError, "startup");

                var problem = string.IsNullOrWhiteSpace(configError)
                    ? connectionError
                    : $"{configError} — {connectionError}";

                using var setup = new frmConnectionSetup(problem);
                if (setup.ShowDialog() != DialogResult.OK)
                {
                    clsLogger.Info("المستخدم أغلق شاشة إعداد الاتصال، البرنامج قفل.", "startup");
                    return;
                }
            }

            EnsureArabicFont();

            // العامل المستقل للنسخ الاحتياطي بيبدأ مع التطبيق نفسه، مش مع شاشة النسخ:
            // الشاشة ممكن ما تتفتحش خالص والنسخة التلقائية لازم تفضل شغالة.
            clsBackupScheduler.Start();
            Application.ApplicationExit += (_, _) => clsBackupScheduler.Stop();

            Application.Run(new frmLogin());
        }
        catch (Exception ex)
        {
            HandleFatal(ex, "startup");
        }
        finally
        {
            clsLogger.Info("البرنامج قفل.", "shutdown");
        }
    }

    /// <summary>
    /// البرنامج كله متبني على خط Cairo (٥٩٢ استخدام). لو الجهاز مش متسطب عليه الخط،
    /// ويندوز بيستبدله بخط تاني بمقاسات مختلفة فالشاشات بتتكسر. بنقولها للمستخدم
    /// بوضوح ونسجلها في اللوج بدل ما يفضل يدور ليه الشكل غريب.
    /// </summary>
    private static void EnsureArabicFont()
    {
        const string fontFamily = clsAppFonts.FamilyName;

        try
        {
            // الخط بييجي مع البرنامج في مجلد Fonts وبيتحمّل للعملية نفسها،
            // فمش محتاجين تسطيب في ويندوز ولا صلاحيات أدمن.
            clsAppFonts.EnsureLoaded();

            if (clsAppFonts.IsAvailable(fontFamily) || clsAppFonts.LoadedCount > 0)
            {
                if (!clsAppFonts.IsInstalled(fontFamily))
                    clsLogger.Info("خط Cairo بيتحمّل من مجلد البرنامج (مش متسطب في ويندوز) — ده طبيعي.", "fonts");

                return;
            }

            clsLogger.Warning(
                $"خط {fontFamily} مش متسطب على الجهاز — الشاشات هتظهر بخط بديل وممكن تتكسر.",
                "startup");

            MessageBox.Show(
                $"خط {fontFamily} مش متسطب على الجهاز.\n\n" +
                "البرنامج كله متبني على الخط ده، ولحد ما يتسطب الشاشات هتظهر بخط بديل " +
                "والنصوص ممكن تتقطع أو تخرج برة مكانها.\n\n" +
                "سطّب خط Cairo على الجهاز (ملف الخط في مجلد البرنامج) وبعدين افتح البرنامج تاني.",
                "خط ناقص",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            clsLogger.Warning("تعذر فحص خط Cairo: " + ex.Message, "startup");
        }
    }

    private static void HandleFatal(Exception? exception, string source)
    {
        if (exception == null)
            return;

        clsLogger.Error(exception, source);

        try
        {
            var message = new StringBuilder()
                .AppendLine("حصل خطأ غير متوقع، والبرنامج محتاج يتقفل.")
                .AppendLine()
                .AppendLine(exception.Message)
                .AppendLine()
                .AppendLine($"الخطأ اتسجل في الملف ده وابعت الملف للدعم:")
                .AppendLine(clsLogger.CurrentLogFile)
                .ToString();

            MessageBox.Show(
                message,
                "خطأ غير متوقع",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception dialogFailure)
        {
            // لو حتى الرسالة فشلت، اللوج اتحفظ بالفعل.
            clsLogger.Error(dialogFailure, "fatal-dialog");
        }
    }
}
