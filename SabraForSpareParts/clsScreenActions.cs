using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// أفعال الشاشة اللي الاختصارات العامة بتحتاجها (تحديث، جديد، بحث، حذف صف).
    ///
    /// الشاشات في البرنامج مش كلها ليها نفس الأسماء، فبدل ما كل شاشة تعمل
    /// override لاختصار، بندور على الزرار المناسب بالاسم أو بالنص (تحديث/بحث/إضافة)
    /// وبنضغطه. لو الشاشة مالهاش الزرار، الاختصار بيبقى من غير أثر بدل ما يرمي.
    /// </summary>
    internal static class clsScreenActions
    {
        /// <summary>F5: تحديث. بيفضّل زرار التحديث، ولو مش موجود بيستخدم زرار البحث (اللي بيعيد الاستعلام).</summary>
        public static bool Refresh(Control root)
        {
            if (root == null)
                return false;

            return Click(root, "sbtnRefresh", "btnRefresh", "refresh")
                || Click(root, "btnSearch", "sbtnSearch", "search")
                || ClickByText(root, "تحديث", "بحث");
        }

        /// <summary>Ctrl+N: إضافة سجل جديد.</summary>
        public static bool New(Control root)
        {
            if (root == null)
                return false;

            return Click(root, "sbtnAddNew", "btnAddNew", "addnew")
                || Click(root, "sbtnAddPart", "sbtnAddCustomer", "sbtnAddSupplier", "sbtnAddEmployee",
                    "sbtnAddUser", "sbtnAddExpense", "sbtnAddAdvance", "sbtnAddReturn", "sbtnNewPurchaseOrder",
                    "btnAddNewCastomer")
                || ClickByText(root, "إضافة", "جديد", "قطعة جديدة", "فاتورة جديدة");
        }

        /// <summary>Ctrl+F: يروح لخانة البحث.</summary>
        public static bool FocusSearch(Control root)
        {
            if (root == null)
                return false;

            var inputs = FindAll(root)
                .Where(c => IsTextInput(c) && c.CanFocus && c.Visible)
                .ToList();

            Control search = inputs.FirstOrDefault(HasSearchName)
                ?? inputs.FirstOrDefault();

            if (search == null)
                return false;

            return TryFocus(search);
        }

        /// <summary>هل الكنترول ده (أو أبوه القريب) اسمه يدل على خانة بحث؟</summary>
        public static bool HasSearchName(Control control)
        {
            Control current = control;

            for (int depth = 0; current != null && depth < 3; depth++)
            {
                string name = current.Name ?? string.Empty;

                if (Contains(name, "search") || Contains(name, "stxbx"))
                    return true;

                current = current.Parent;
            }

            return false;
        }

        private static bool IsTextInput(Control control)
        {
            return control is TextBoxBase || control.GetType().Name == "SabraTextBox";
        }

        /// <summary>بيدّي التركيز لخانة نص أو للـTextBox اللي جوّه كنترول مخصص.</summary>
        private static bool TryFocus(Control candidate)
        {
            if (candidate == null)
                return false;

            if (candidate is TextBoxBase textBox)
            {
                textBox.Focus();
                textBox.SelectAll();

                return true;
            }

            TextBoxBase inner = FindAll(candidate)
                .OfType<TextBoxBase>()
                .FirstOrDefault(box => box.CanFocus && box.Visible);

            if (inner != null)
            {
                inner.Focus();
                inner.SelectAll();

                return true;
            }

            return candidate.Focus();
        }

        /// <summary>Delete: بيشغّل فعل «حذف» بتاع الصف المحدد (بنفس تأكيد الحذف وصلاحياته).</summary>
        public static bool DeleteRow(DataGridView grid)
        {
            if (grid == null || grid.IsDisposed || grid.CurrentRow == null)
                return false;

            return clsRowMenu.InvokeAction(grid, "delete", "حذف", "إلغاء");
        }

        /// <summary>
        /// الجدول اللي عليه التركيز فعلاً. لو التركيز في خانة كتابة أو زرار
        /// بترجع null — عشان مفتاح Delete مايحذفش صف من جدول المستخدم مش واقف عليه.
        /// </summary>
        public static DataGridView FocusedGrid(Control root)
        {
            if (root == null)
                return null;

            Control active = root;

            while (active is ContainerControl container && container.ActiveControl != null)
                active = container.ActiveControl;

            return active as DataGridView;
        }

        #region البحث عن الزرار

        /// <summary>أقرب شاشة (SabraUserControl) فوق الكنترول ده — عشان ندور جواها بس.</summary>
        public static Control HostScreen(Control control)
        {
            Control current = control;

            while (current != null)
            {
                if (current is SabraUserControl)
                    return current;

                current = current.Parent;
            }

            return control?.FindForm();
        }

        public static bool Click(Control root, params string[] nameFragments)
        {
            foreach (string fragment in nameFragments)
            {
                Button button = FindAll(root)
                    .OfType<Button>()
                    .FirstOrDefault(b => b.CanSelect && b.Visible && b.Enabled && Contains(b.Name, fragment));

                if (button != null)
                {
                    button.PerformClick();

                    return true;
                }
            }

            return false;
        }

        public static bool ClickByText(Control root, params string[] texts)
        {
            foreach (string text in texts)
            {
                Button button = FindAll(root)
                    .OfType<Button>()
                    .FirstOrDefault(b => b.CanSelect && b.Visible && b.Enabled &&
                                         !string.IsNullOrWhiteSpace(b.Text) &&
                                         b.Text.Contains(text, StringComparison.OrdinalIgnoreCase));

                if (button != null)
                {
                    button.PerformClick();

                    return true;
                }
            }

            return false;
        }

        /// <summary>كل الكنترولز تحت الجذر (بما فيهم الجذر نفسه).</summary>
        public static IEnumerable<Control> FindAll(Control root)
        {
            if (root == null)
                yield break;

            yield return root;

            foreach (Control child in root.Controls)
            {
                foreach (Control descendant in FindAll(child))
                    yield return descendant;
            }
        }

        private static bool Contains(string value, string fragment)
        {
            return !string.IsNullOrEmpty(value) &&
                   value.IndexOf(fragment, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        #endregion
    }
}
