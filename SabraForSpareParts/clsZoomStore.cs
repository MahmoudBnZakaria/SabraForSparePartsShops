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

                File.WriteAllText(
                    FilePath,
                    JsonSerializer.Serialize(
                        values,
                        new JsonSerializerOptions { WriteIndented = true }));
            }
            catch
            {
                // الزووم راحة عين، مش بيانات — لو الملف مش قابل للكتابة مفيش داعي نزعّل المستخدم.
            }
        }

        private static Dictionary<string, int> Read()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return new Dictionary<string, int>();

                string text = File.ReadAllText(FilePath);

                return JsonSerializer.Deserialize<Dictionary<string, int>>(text)
                       ?? new Dictionary<string, int>();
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
