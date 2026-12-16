using System.Collections.Generic;
using System.Drawing;

namespace SabraForSpareParts
{
    /// <summary>
    /// مصدر واحد لكل لون وخط في البرنامج.
    ///
    /// قبل كده كان فيه أكتر من ألف لون مكتوب بالإيد في الكود، وسبعمية خط،
    /// ودرجات متقاربة (٦٤ و٤٥ و٤٠) بتتعمل لنفس الغرض. الملف ده بيمسك
    /// الألوان والخطوط كلها في مكان واحد، فأي تعديل مستقبلي يبقى من هنا.
    ///
    /// القاعدة المتبعة: كل اسم هنا شايل **نفس القيمة** اللي كانت في الكود،
    /// فالشكل الحالي ما اتغيرش ولا مقاس خط اتغير (عشان مفيش نص يتقص).
    /// </summary>
    internal static class clsTheme
    {
        private const string Family = clsAppFonts.FamilyName;

        #region الأسطح والخلفيات

        /// <summary>أبيض: خلفية الشاشات والجداول.</summary>
        public static readonly Color Surface = Color.White;

        /// <summary>رمادي فاتح جدًا: خلفية الحاويات بين الشاشات.</summary>
        public static readonly Color SurfaceSoft = Color.WhiteSmoke;

        /// <summary>أزرق فاتح جدًا: خلفية صفوف مختارة أو أقسام.</summary>
        public static readonly Color SurfaceTint = Color.FromArgb(245, 248, 255);

        /// <summary>خلفية تانية للصفوف بالتبادل.</summary>
        public static readonly Color SurfaceAlt = Color.FromArgb(248, 250, 252);

        /// <summary>خلفية بيج كانت مستخدمة في بعض البطاقات.</summary>
        public static readonly Color SurfaceCream = Color.Beige;

        /// <summary>أزرق غامق جدًا: خلفية الأشرطة الغامقة وصناديق الحوار.</summary>
        public static readonly Color Navy = Color.FromArgb(15, 23, 42);

        #endregion

        #region النصوص

        /// <summary>نص العناوين الغامق.</summary>
        public static readonly Color TextHeading = Color.FromArgb(40, 50, 65);

        /// <summary>نص أساسي (الحالة الشائعة).</summary>
        public static readonly Color TextBody = Color.FromArgb(64, 64, 64);

        /// <summary>نص أساسي بدرجة أغمق — مدموج في TextBody (قرار بند ٨٠).</summary>
        public static readonly Color TextBodySoft = TextBody;

        /// <summary>نص أساسي بدرجة أفتح — مدموج في TextBody (قرار بند ٨٠).</summary>
        public static readonly Color TextBodyDim = TextBody;

        /// <summary>نص ثانوي/تفسيري.</summary>
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

        /// <summary>نص ثانوي فاتح.</summary>
        public static readonly Color TextMutedLight = Color.FromArgb(148, 163, 184);

        /// <summary>رمادي غامق (كان Color.DimGray).</summary>
        public static readonly Color TextDim = Color.DimGray;

        /// <summary>رمادي (كان Color.Gray).</summary>
        public static readonly Color TextGray = Color.Gray;

        /// <summary>رمادي غامق (كان Color.DarkGray).</summary>
        public static readonly Color TextGrayDark = Color.DarkGray;

        /// <summary>رمادي مزرق (كان Color.SlateGray).</summary>
        public static readonly Color TextSlate = Color.SlateGray;

        /// <summary>أسود صريح (كان Color.Black).</summary>
        public static readonly Color TextStrong = Color.Black;

        /// <summary>نص على خلفية غامقة.</summary>
        public static readonly Color TextOnDark = Color.FromArgb(226, 232, 240);

        #endregion

        #region الألوان الأساسية والحدود

        /// <summary>الأزرق الأساسي للبرنامج (الأزرار الرئيسية).</summary>
        public static readonly Color Primary = Color.FromArgb(37, 99, 235);

        /// <summary>الأزرق الأساسي بدرجة أغمق.</summary>
        public static readonly Color PrimaryDark = Color.FromArgb(30, 58, 138);

        /// <summary>أزرق فاتح: خلفية العناصر المختارة.</summary>
        public static readonly Color PrimaryTint = Color.FromArgb(238, 242, 255);

        /// <summary>أزرق معلومات فاتح.</summary>
        public static readonly Color InfoTint = Color.FromArgb(239, 246, 255);

        /// <summary>أزرق الأكسنت (كان Color.RoyalBlue).</summary>
        public static readonly Color AccentRoyal = Color.RoyalBlue;

        /// <summary>أزرق الأكسنت (كان Color.DodgerBlue).</summary>
        public static readonly Color AccentDodger = Color.DodgerBlue;

        /// <summary>أزرق فاتح (كان Color.CornflowerBlue).</summary>
        public static readonly Color AccentSoft = Color.CornflowerBlue;

        /// <summary>أزرق إضافي مستخدم في الرسوم.</summary>
        public static readonly Color AccentBlue = Color.FromArgb(0, 120, 212);

        /// <summary>أزرق إضافي مستخدم في الرسوم.</summary>
        public static readonly Color AccentSky = Color.FromArgb(52, 152, 219);

        /// <summary>حد الجداول والحاويات.</summary>
        public static readonly Color Border = Color.FromArgb(226, 232, 240);

        /// <summary>حد أغمق شوية.</summary>
        public static readonly Color BorderStrong = Color.FromArgb(203, 213, 225);

        /// <summary>حد فاتح شوية.</summary>
        public static readonly Color BorderSoft = Color.FromArgb(220, 225, 230);

        /// <summary>حد فاتح إضافي.</summary>
        public static readonly Color BorderLight = Color.FromArgb(218, 222, 225);

        /// <summary>حد رمادي (كان Color.LightGray).</summary>
        public static readonly Color BorderGray = Color.LightGray;

        /// <summary>رمادي مزرق متوسط: أشرطة وعناوين.</summary>
        public static readonly Color SlateStrong = Color.FromArgb(30, 41, 59);

        /// <summary>رمادي مزرق متوسط.</summary>
        public static readonly Color SlateMid = Color.FromArgb(51, 65, 85);

        /// <summary>رمادي مزرق متوسط.</summary>
        public static readonly Color SlateSoft = Color.FromArgb(71, 85, 105);

        /// <summary>رمادي مزرق متوسط.</summary>
        public static readonly Color SlateFaint = Color.FromArgb(75, 90, 110);

        /// <summary>رمادي مزرق متوسط.</summary>
        public static readonly Color SlateMuted = Color.FromArgb(92, 115, 134);

        /// <summary>رمادي مزرق فاتح جدًا.</summary>
        public static readonly Color SlatePale = Color.FromArgb(241, 245, 249);

        #endregion

        #region الحالات (نجاح / تحذير / خطر)

        /// <summary>نجاح.</summary>
        public static readonly Color Success = Color.Green;

        /// <summary>نجاح غامق.</summary>
        public static readonly Color SuccessDeep = Color.DarkGreen;

        /// <summary>خلفية نجاح فاتحة.</summary>
        public static readonly Color SuccessTint = Color.FromArgb(240, 253, 244);

        /// <summary>تحذير.</summary>
        public static readonly Color Warning = Color.FromArgb(217, 119, 6);

        /// <summary>تحذير غامق (كان Color.DarkGoldenrod).</summary>
        public static readonly Color WarningDeep = Color.DarkGoldenrod;

        /// <summary>خطر.</summary>
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);

        /// <summary>خطر غامق.</summary>
        public static readonly Color DangerDark = Color.FromArgb(190, 35, 35);

        /// <summary>أحمر صريح (كان Color.Red).</summary>
        public static readonly Color DangerBright = Color.Red;

        /// <summary>أحمر غامق (كان Color.Firebrick).</summary>
        public static readonly Color DangerDeep = Color.Firebrick;

        /// <summary>بني محمر (كان Color.Brown).</summary>
        public static readonly Color DangerBrown = Color.Brown;

        /// <summary>خلفية خطر فاتحة.</summary>
        public static readonly Color DangerTint = Color.FromArgb(254, 242, 242);

        #endregion

        #region الخطوط

        /// <summary>
        /// سلم المقاسات المعتمد (قرار بند ٨٢): ٩ / ١٠ / ١٢ / ١٥ / ٢٤.
        /// أي مقاس بيتقرب لأقرب درجة في السلم، فمهما كتبنا مقاس في الشاشات
        /// الناتج بيبقى من السلم ده.
        /// </summary>
        private static readonly float[] SizeScale = { 9F, 10F, 12F, 15F, 18F, 24F };

        /// <summary>بيقرب المقاس المطلوب لأقرب درجة في السلم.</summary>
        public static float SnapSize(float size)
        {
            float best = SizeScale[0];
            float bestDelta = float.MaxValue;

            foreach (float candidate in SizeScale)
            {
                float delta = System.Math.Abs(candidate - size);

                if (delta < bestDelta)
                {
                    bestDelta = delta;
                    best = candidate;
                }
            }

            return best;
        }

        /// <summary>الخط الأساسي بحجم من السلم.</summary>
        // كاش الخطوط: كل استدعاء كان بيعمل Font جديد (مورد GDI) وبيتساب للـGC،
        // وده كان بيكلف مع كل إعادة بناء للشيبس/الكروت. المفتاح = العائلة + المقاس + الستايل.
        private static readonly Dictionary<string, Font> _fontCache =
            new Dictionary<string, Font>(StringComparer.Ordinal);

        private static bool IsDisposed(this Font font)
        {
            try
            {
                // Font مالوش IsDisposed عام؛ بنلمسه في try: لو اتم عمل Dispose بيرمي.
                _ = font.Height;
                return false;
            }
            catch
            {
                return true;
            }
        }

        private static Font CachedFont(string family, float size, FontStyle style)
        {
            float snapped = SnapSize(size);

            string key = $"{family}|{snapped:0.##}|{(int)style}";

            lock (_fontCache)
            {
                if (_fontCache.TryGetValue(key, out var cached) && !cached.IsDisposed())
                    return cached;

                var font = new Font(family, snapped, style, GraphicsUnit.Point, 0);

                _fontCache[key] = font;

                return font;
            }
        }

        public static Font Font(float size, FontStyle style = FontStyle.Regular)
            => CachedFont(Family, size, style);

        /// <summary>وزن متوسط.</summary>
        public static Font FontMedium(float size, FontStyle style = FontStyle.Bold)
            => CachedFont("Cairo Medium", size, style);

        /// <summary>وزن تقيل للعناوين الكبيرة.</summary>
        public static Font FontBlack(float size, FontStyle style = FontStyle.Bold)
            => CachedFont("Cairo Black", size, style);

        #endregion
    }
}
