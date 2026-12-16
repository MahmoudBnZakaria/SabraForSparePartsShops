using System;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// الشاشات اللي بتحتفظ بإدخال مش متحفظ بتقول كده بنفسها.
    /// (زي فاتورة لسه بتتكتب أو أمر شراء لسه مبيتشحنش.)
    /// </summary>
    public interface IUnsavedState
    {
        bool HasUnsavedInput { get; }
    }

    /// <summary>
    /// فحص الإدخال غير المحفوظ قبل أي عملية بتعيد بناء الشاشة (زي الزووم).
    /// </summary>
    internal static class clsUnsavedState
    {
        /// <summary>
        /// لقطة لقيم الكنترولز اللي مش بتتتبع لوحدها (كومبو / تاريخ / رقم) وقت ما الشاشة تتحمل،
        /// عشان نقدر نعرف هل المستخدم غيّر حاجة بعد كده.
        /// </summary>
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Control, Dictionary<Control, string>> Baselines
            = new System.Runtime.CompilerServices.ConditionalWeakTable<Control, Dictionary<Control, string>>();

        public static void CaptureBaseline(Control root)
        {
            if (root == null)
                return;

            var snapshot = new Dictionary<Control, string>();
            Capture(root, snapshot);

            Baselines.Remove(root);
            Baselines.Add(root, snapshot);
        }

        private static void Capture(Control parent, Dictionary<Control, string> snapshot)
        {
            foreach (Control child in parent.Controls)
            {
                string value = ValueOf(child);

                if (value != null)
                    snapshot[child] = value;

                Capture(child, snapshot);
            }
        }

        private static string ValueOf(Control control)
        {
            switch (control)
            {
                case ComboBox combo:
                    return combo.SelectedValue?.ToString() ?? combo.Text;

                case DateTimePicker picker:
                    return picker.Value.ToString("O");

                case NumericUpDown numeric:
                    return numeric.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);

                default:
                    return null;
            }
        }

        private static bool BaselineChanged(Control root)
        {
            if (!Baselines.TryGetValue(root, out Dictionary<Control, string> snapshot))
                return false;

            foreach (var pair in snapshot)
            {
                Control control = pair.Key;

                if (control == null || control.IsDisposed)
                    continue;

                if (ValueOf(control) != pair.Value)
                    return true;
            }

            return false;
        }

        public static bool HasUnsavedInput(Control root)
        {
            if (root == null)
                return false;

            if (root is IUnsavedState state && state.HasUnsavedInput)
                return true;

            // كومبو أو تاريخ أو رقم اتغيروا بعد التحميل.
            if (BaselineChanged(root))
                return true;

            foreach (Control child in root.Controls)
            {
                if (!child.Visible)
                    continue;

                if (child is SabraTextBox sabraTextBox && sabraTextBox.IsUserModified)
                    return true;

                if (child is TextBoxBase textBox && textBox.Modified)
                    return true;

                if (child is DataGridView grid && grid.IsCurrentCellInEditMode)
                    return true;

                // التشيك بوكس: مش جزء من الـbaseline (اللي بيغطي كومبو/تاريخ/رقم).
                if (child is CheckBox checkBox && checkBox.Checked != (bool)(checkBox.Tag as bool? ?? checkBox.Checked))
                    return true;

                // محرّر التاريخ المركّب: القيمة اللي المستخدم غيّرها.
                if (child.GetType().Name == "SabraDateTimePicker" &&
                    child.Tag is DateTime originalDate &&
                    child.GetType().GetProperty("Value")?.GetValue(child) is DateTime currentDate &&
                    currentDate != originalDate)
                    return true;

                if (HasUnsavedInput(child))
                    return true;
            }

            return false;
        }
    }
}
