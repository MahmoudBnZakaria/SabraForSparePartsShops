using System;
using System.Globalization;

namespace SabraForSpareParts
{
    /// <summary>
    /// كل التنسيق في مكان واحد: التاريخ، المبلغ، الكمية، والعملة.
    /// قبل كده كان في ٣ صيغ تواريخ و٣ صيغ عملة وأرقام من غير تنسيق خالص.
    /// </summary>
    public static class clsFormat
    {
        /// <summary>صيغة التاريخ المعتمدة في الواجهة.</summary>
        public const string DatePattern = "dd/MM/yyyy";

        /// <summary>صيغة التاريخ والوقت.</summary>
        public const string DateTimePattern = "dd/MM/yyyy HH:mm";

        /// <summary>رمز العملة اللي بيظهر للمستخدم.</summary>
        public const string CurrencySymbol = "ج";

        /// <summary>تاريخ للعرض.</summary>
        public static string Date(DateTime value) =>
            value.ToString(DatePattern, CultureInfo.InvariantCulture);

        public static string Date(DateTime? value) =>
            value.HasValue ? Date(value.Value) : "—";

        public static string DateTime(DateTime value) =>
            value.ToString(DateTimePattern, CultureInfo.InvariantCulture);

        /// <summary>مبلغ مالي: رقمين عشريين + رمز العملة.</summary>
        public static string Money(decimal value) =>
            value.ToString("N2", CultureInfo.CurrentCulture) + " " + CurrencySymbol;

        public static string Money(decimal? value) =>
            value.HasValue ? Money(value.Value) : "—";

        /// <summary>مبلغ من غير رمز العملة (جوه جداول فيها عمود عملة).</summary>
        public static string Amount(decimal value) =>
            value.ToString("N2", CultureInfo.CurrentCulture);

        /// <summary>كمية (قطع): أرقام صحيحة بفواصل.</summary>
        public static string Quantity(decimal value) =>
            value.ToString("N0", CultureInfo.CurrentCulture);

        public static string Quantity(int value) =>
            value.ToString("N0", CultureInfo.CurrentCulture);

        /// <summary>نسبة مئوية.</summary>
        public static string Percent(decimal value) =>
            value.ToString("N1", CultureInfo.CurrentCulture) + "%";
    }
}
