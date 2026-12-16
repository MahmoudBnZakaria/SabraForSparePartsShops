namespace SabraForSpareParts
{
    /// <summary>
    /// نصوص حالات الأصناف وأوامر الشراء في مكان واحد.
    ///
    /// المقارنة لسه بالنص (مفيش عمود جديد في الداتابيز)، بس النص نفسه بقى
    /// ثابت واحد، فأي تعديل في الداتابيز بيتظبط من هنا بدل ما يدور في الكود.
    /// </summary>
    internal static class clsStatusNames
    {
        /// <summary>القطعة رجعت للمخزون سليمة.</summary>
        public const string BackToStock = "سليمة";

        /// <summary>القطعة تالفة.</summary>
        public const string Damaged = "تالفة";

        /// <summary>أمر شراء لسه قيد الانتظار.</summary>
        public const string Pending = "قيد الانتظار";

        /// <summary>فاتورة مدفوعة بالكامل.</summary>
        public const string Paid = "مسدد";

        /// <summary>فاتورة مدفوعة جزئيًا.</summary>
        public const string PartiallyPaid = "جزئي";

        /// <summary>فاتورة آجلة.</summary>
        public const string Deferred = "آجل";

        /// <summary>مقارنة نصية موحّدة (بدون حساسية لحالة الحروف والمسافات).</summary>
        public static bool Is(string? value, string expected)
            => string.Equals((value ?? string.Empty).Trim(), expected, System.StringComparison.OrdinalIgnoreCase);
    }
}
