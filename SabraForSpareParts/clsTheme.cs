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

        /// <summary>إطار حقول الفلترة (#E2E8F0) زي الموك أب.</summary>
        public static readonly Color BorderField = Color.FromArgb(226, 232, 240);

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

        #region الموك أب الجديد — رموز موحّدة

        /// <summary>بيكاش الخطوط بالمقاس بالظبط من غير تقريب للسلم.</summary>
        private static readonly Dictionary<string, Font> _exactFontCache =
            new Dictionary<string, Font>(StringComparer.Ordinal);

        private static Font CachedExactFont(string family, float size, FontStyle style)
        {
            string key = $"{family}|{size:0.##}|{(int)style}";

            lock (_exactFontCache)
            {
                if (_exactFontCache.TryGetValue(key, out var cached) && !cached.IsDisposed())
                    return cached;

                var font = new Font(family, size, style, GraphicsUnit.Point, 0);

                _exactFontCache[key] = font;

                return font;
            }
        }

        /// <summary>خط بالمقاس المطلوب بالظبط (للشاشات اللي بتحسب مقاسات الموك أب).</summary>
        public static Font FontExact(float size, FontStyle style = FontStyle.Regular)
            => CachedExactFont(Family, size, style);

        /// <summary>وزن 600: Cairo SemiBold لو متاح، وإلا Cairo عريض.</summary>
        public static Font FontSemiBold(float size)
            => clsAppFonts.IsAvailable(clsAppFonts.SemiBoldFamilyName)
                ? CachedExactFont(clsAppFonts.SemiBoldFamilyName, size, FontStyle.Regular)
                : CachedExactFont(Family, size, FontStyle.Bold);

        #region المسافات

        /// <summary>مسافات الموك أب: ٤ للتفاصيل الصغيرة، ٨/١٦/٢٤ للهيكل.</summary>
        public const int Space4 = 4;
        public const int Space8 = 8;
        public const int Space12 = 12;
        public const int Space16 = 16;
        public const int Space24 = 24;

        #endregion

        #region أنصاف الأقطار

        public const int RadiusCard = 12;
        public const int RadiusField = 10;
        public const int RadiusIcon = 8;
        public const int RadiusBadge = 999;

        #endregion

        #region ألوان الموك أب اللي كانت ناقصة

        /// <summary>#CBD5E1 — حدود حقول الإدخال والأزرار الشفافة.</summary>
        public static readonly Color FieldBorder = Color.FromArgb(203, 213, 225);

        /// <summary>#1D4ED8 — الأساسي الغامق: حلقة التركيز والنص على خلفية فاتحة.</summary>
        public static readonly Color PrimaryDeep = Color.FromArgb(29, 78, 216);

        /// <summary>#BFDBFE — حدود الشرائح.</summary>
        public static readonly Color ChipBorder = Color.FromArgb(191, 219, 254);

        /// <summary>#FCFDFE — الصفوف الزوجية في الجريد.</summary>
        public static readonly Color RowAlt = Color.FromArgb(252, 253, 254);

        /// <summary>#EFF6FF — الصف المحدد والشرائح.</summary>
        public static readonly Color SelectedRow = Color.FromArgb(239, 246, 255);

        /// <summary>#15803D — نص أخضر مقروء على خلفية فاتحة.</summary>
        public static readonly Color SuccessInk = Color.FromArgb(21, 128, 61);

        /// <summary>#ECFDF5 — خلفية أخضر فاتحة (بادج متوفر).</summary>
        public static readonly Color SuccessSurface = Color.FromArgb(236, 253, 245);

        /// <summary>#A7F3D0 — حدود أخضر فاتحة.</summary>
        public static readonly Color SuccessBorder = Color.FromArgb(167, 243, 208);

        /// <summary>#B45309 — نص كهرماني.</summary>
        public static readonly Color WarningInk = Color.FromArgb(180, 83, 9);

        /// <summary>#FFFBEB — خلفية كهرماني فاتحة.</summary>
        public static readonly Color WarningSurface = Color.FromArgb(255, 251, 235);

        /// <summary>#B91C1C — نص أحمر غامق.</summary>
        public static readonly Color DangerInk = Color.FromArgb(185, 28, 28);

        /// <summary>#FEF2F2 — خلفية أحمر فاتحة.</summary>
        public static readonly Color DangerSurface = Color.FromArgb(254, 242, 242);

        /// <summary>#475569 — نص هيدر الجريد.</summary>
        public static readonly Color GridHeaderText = Color.FromArgb(71, 85, 105);

        /// <summary>#334155 — نص خلايا الجريد.</summary>
        public static readonly Color GridCellText = Color.FromArgb(51, 65, 85);

        #endregion

        /// <summary>
        /// سلّم الخطوط بالظبط زي الموك أب (24 عنوان / 13.5 خلية / 12.5 هيدر…).
        /// الشاشات الجديدة بتقرأ من هنا بدل ما تكتب مقاس بإيدها.
        /// </summary>
        internal static class Type
        {
            public static Font ScreenTitle => FontExact(24F, FontStyle.Bold);
            public static Font Subtitle => FontSemiBold(13F);
            public static Font Button => FontSemiBold(14F);
            public static Font CardLabel => FontSemiBold(13F);
            public static Font CardValue => FontExact(30F, FontStyle.Bold);
            public static Font CardValueLarge => FontExact(38F, FontStyle.Bold);
            public static Font CardUnit => FontSemiBold(13F);
            public static Font CardHint => FontExact(11.5F, FontStyle.Regular);
            public static Font GridHeader => FontExact(12.5F, FontStyle.Bold);
            public static Font GridCell => FontExact(13.5F, FontStyle.Regular);
            public static Font GridCellStrong => FontSemiBold(13.5F);
            public static Font Badge => FontExact(12F, FontStyle.Bold);
            public static Font Chip => FontSemiBold(12.5F);
            public static Font Search => FontExact(13.5F, FontStyle.Regular);
            public static Font Footer => FontExact(12.5F, FontStyle.Regular);
            public static Font MenuItem => FontSemiBold(13.5F);
        }

        #endregion
    }
}
