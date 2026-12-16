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
        public static bool HasUnsavedInput(Control root)
        {
            if (root == null)
                return false;

            if (root is IUnsavedState state && state.HasUnsavedInput)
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

                if (HasUnsavedInput(child))
                    return true;
            }

            return false;
        }
    }
}
