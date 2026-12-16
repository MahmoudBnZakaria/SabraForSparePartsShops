using System;
using System.Drawing;
using System.IO;

namespace SabraForSpareParts
{
    /// <summary>أيقونة البرنامج (مربع أزرق بحرف «ص») من ملف app.ico جانب الملف التنفيذي.</summary>
    internal static class clsAppIcon
    {
        private static Icon _cached;

        public static Icon Load()
        {
            if (_cached != null)
                return _cached;

            try
            {
                string path = Path.Combine(AppContext.BaseDirectory, "app.ico");

                if (File.Exists(path))
                    _cached = new Icon(path);
            }
            catch
            {
                // لو الأيقونة مش موجودة أو تالفة، البرنامج بيفتح بأيقونة ويندوز الافتراضية.
            }

            return _cached;
        }
    }
}
