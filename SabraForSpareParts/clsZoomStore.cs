using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SabraForSpareParts
{
    /// <summary>
    /// نسبة الزووم لكل مستخدم، محفوظة على الجهاز في %AppData%\Sabra\zoom.json.
    /// آخر نسبة المستخدم سابها هي اللي ترجع أول ما يفتح البرنامج تاني.
    /// </summary>
    internal static class clsZoomStore
    {
        public const int Min = 50;
        public const int Max = 200;

        private static readonly string FolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Sabra");

        private static readonly string FilePath = Path.Combine(FolderPath, "zoom.json");

        public static int Get(string userName)
        {
            var values = Read();

            if (values.TryGetValue(Key(userName), out int percent))
                return Math.Clamp(percent, Min, Max);

            return 100;
        }

        public static void Set(string userName, int percent)
        {
            try
            {
                var values = Read();

                values[Key(userName)] = Math.Clamp(percent, Min, Max);

                Directory.CreateDirectory(FolderPath);

                // كتابة ذرّية: ملف مؤقت ثم استبدال، فملف الزووم ما يتلفش لو الكتابة اتقطعت.
                string tempPath = FilePath + "." + Guid.NewGuid().ToString("N") + ".tmp";

                File.WriteAllText(
                    tempPath,
                    JsonSerializer.Serialize(
                        values,
                        new JsonSerializerOptions { WriteIndented = true }));

                if (File.Exists(FilePath))
                    File.Replace(tempPath, FilePath, FilePath + ".bak", true);
                else
                    File.Move(tempPath, FilePath);
            }
            catch (Exception ex)
            {
                // الزووم راحة عين، مش بيانات، فمش بنزعّل المستخدم — بس بنسجّل
                // إن الحفظ فشل بدل ما يبان كأن الإعداد اتحفظ.
                Sabra.DataLayer.clsLogger.Warning(
                    "تعذر حفظ نسبة الزووم: " + ex.Message, "zoom");
            }
        }

        private static Dictionary<string, int> Read()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return new Dictionary<string, int>();

                string text = File.ReadAllText(FilePath);

                var values = JsonSerializer.Deserialize<Dictionary<string, int>>(text)
                             ?? new Dictionary<string, int>();

                // قراءة بتتحقق من النطاق: قيمة قديمة أو بايظة ما تخرجش عن Min/Max.
                foreach (string key in values.Keys.ToList())
                    values[key] = Math.Clamp(values[key], Min, Max);

                return values;
            }
            catch
            {
                return new Dictionary<string, int>();
            }
        }

        private static string Key(string userName)
        {
            return string.IsNullOrWhiteSpace(userName) ? "default" : userName.Trim();
        }
    }
}
