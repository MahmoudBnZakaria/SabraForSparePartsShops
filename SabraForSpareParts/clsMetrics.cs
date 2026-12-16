using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// مقاييس موحدة لكل الشاشات: حشو الشاشة، المسافة بين الصفوف، حشو الكارت،
    /// ومقاس الكارت. قبل كده كل شاشة كانت بتحط أرقامها (١٠، ١٤، ١٦، ٢٨)
    /// فالمسافات كانت مختلفة من شاشة لشاشة.
    /// </summary>
    internal static class clsMetrics
    {
        /// <summary>حشو الشاشة من كل ناحية.</summary>
        public const int ScreenPadding = 12;

        /// <summary>المسافة بين صف وصف.</summary>
        public const int RowGap = 8;

        /// <summary>الحشو داخل الكارت.</summary>
        public const int CardPadding = 12;

        /// <summary>عرض كارت ثابت (كروت المستخدمين والموظفين).</summary>
        public const int CardWidth = 320;

        /// <summary>ارتفاع كارت ثابت.</summary>
        public const int CardHeight = 235;

        /// <summary>ارتفاع كارت الإحصائيات الصغير.</summary>
        public const int StatCardHeight = 96;

        /// <summary>ارتفاع صف شريط الفلاتر المفعّلة.</summary>
        public const int ChipRowHeight = 34;

        /// <summary>ارتفاع شريط التابات نفسه.</summary>
        public const int TabHeight = 32;

        /// <summary>أقل عرض مقبول للنافذة الرئيسية.</summary>
        public const int MinWindowWidth = 1120;

        /// <summary>أقل ارتفاع مقبول للنافذة الرئيسية.</summary>
        public const int MinWindowHeight = 700;

        /// <summary>حشو الشاشة.</summary>
        public static Padding Screen => new Padding(ScreenPadding);

        /// <summary>هامش صف: مسافة تحته بس.</summary>
        public static Padding Row => new Padding(0, 0, 0, RowGap);

        /// <summary>هامش كارت: نص المسافة من كل ناحية.</summary>
        public static Padding Card => new Padding(RowGap / 2);

        /// <summary>ارتفاع صف كارت إحصائي (الكارت + هوامشه).</summary>
        public static int StatCardRow => StatCardHeight + RowGap;

        /// <summary>ارتفاع صف كارت عادي (الكارت + هوامشه).</summary>
        public static int CardRow => CardHeight + RowGap;
    }
}
