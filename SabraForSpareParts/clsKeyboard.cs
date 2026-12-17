using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// تحريك الشاشة بالكيبورد: Tab بترتيب منطقي (من فوق لتحت ومن اليمين للشمال)،
    /// Enter بيروح للحقل اللي بعده، Esc بيقفل النافذة المفتوحة،
    /// والتركيز بيبدأ في أول حقل منطقي لما الشاشة تفتح.
    /// </summary>
    internal static class clsKeyboard
    {
        private static bool _installed;

        public static void Install()
        {
            if (_installed)
                return;

            _installed = true;

            Application.AddMessageFilter(new KeyboardMessageFilter());
        }

        /// <summary>بيرتب TabIndex حسب مكان الكنترول على الشاشة، مش حسب ترتيب إضافته.</summary>
        public static void FixTabOrder(Control root)
        {
            if (root == null || root.Controls.Count == 0)
                return;

            var children = root.Controls.Cast<Control>()
                .Where(c => c.TabStop || c.Controls.Count > 0)
                .ToList();

            // من فوق لتحت، ولو في نفس السطر من اليمين للشمال (RTL).
            var ordered = children
                .OrderBy(c => c.Top / 10)
                .ThenByDescending(c => c.Left)
                .ToList();

            for (int i = 0; i < ordered.Count; i++)
                ordered[i].TabIndex = i;

            foreach (Control child in children)
                FixTabOrder(child);
        }

        /// <summary>التركيز يبدأ في أول حقل إدخال منطقي، مش في أول كنترول في الشجرة.</summary>
        public static void FocusFirstInput(Control root)
        {
            Control first = FindFirstInput(root);

            first?.Focus();
        }

        private static Control FindFirstInput(Control root)
        {
            if (root == null)
                return null;

            var inputs = root.Controls.Cast<Control>()
                .Where(IsInput)
                .Where(c => c.Visible && c.Enabled && c.CanFocus)
                .OrderBy(c => c.TabIndex)
                .ToList();

            if (inputs.Count > 0)
                return inputs[0];

            foreach (Control child in root.Controls.Cast<Control>().OrderBy(c => c.TabIndex))
            {
                Control found = FindFirstInput(child);

                if (found != null)
                    return found;
            }

            return null;
        }

        private static bool IsInput(Control control)
        {
            return control is TextBoxBase
                || control is ComboBox
                || control is NumericUpDown
                || control.GetType().Name == "SabraTextBox";
        }

        private sealed class KeyboardMessageFilter : IMessageFilter
        {
            private const int WM_KEYDOWN = 0x0100;
            private const int VK_RETURN = 0x0D;
            private const int VK_ESCAPE = 0x1B;

            public bool PreFilterMessage(ref Message m)
            {
                if (m.Msg != WM_KEYDOWN)
                    return false;

                int key = (int)m.WParam;

                if (key == VK_RETURN)
                {
                    // والقايمة مفتوحة، Enter بيختار الاقتراح مش بينقل.
                    if (clsSuggestPopup.AnyOpen)
                        return false;

                    return HandleEnter(m);
                }

                if (key == VK_ESCAPE)
                    return HandleEscape();

                return false;
            }

            /// <summary>Enter بيروح للحقل اللي بعده، إلا جوه الملاحظات أو الجداول.</summary>
            private static bool HandleEnter(Message m)
            {
                Control focused = Control.FromChildHandle(m.HWnd);

                if (focused == null)
                    return false;

                if (focused is TextBoxBase textBox && textBox.Multiline)
                    return false;

                if (focused is DataGridView || focused is Button)
                    return false;

                bool isInput = focused is TextBoxBase
                    || focused is ComboBox
                    || focused is NumericUpDown
                    || focused.GetType().Name == "SabraTextBox";

                if (!isInput)
                    return false;

                // Enter في خانة بحث = بحث فوراً في أي شاشة (نفس زرار البحث)،
                // مش نقل للحقل اللي بعده. الاسم بيتشيّك على الكنترول وأبوه،
                // لأن خانة البحث المخصصة بتبقى TextBox جوّاها.
                if (clsScreenActions.HasSearchName(focused))
                {
                    Control host = clsScreenActions.HostScreen(focused);

                    if (host != null && clsScreenActions.Click(host, "btnSearch", "sbtnSearch"))
                        return true;
                }

                // لو الشاشة ليها زرار افتراضي (بحث/حفظ)، Enter بيفضل ليه:
                // قبل كده الفلتر العام كان بيحوّل Enter لـTab ويسبق البحث أو الحفظ.
                var form = focused.FindForm();

                if (form?.AcceptButton != null)
                    return false;

                SendKeys.Send("{TAB}");

                return true;
            }

            /// <summary>Esc بيقفل النافذة المفتوحة (الفورمات المنبثقة) مش الشاشة الرئيسية.</summary>
            private static bool HandleEscape()
            {
                Form active = Form.ActiveForm;

                if (active == null || active is frmMain)
                    return false;

                if (!active.Modal)
                    return false;

                // Esc ماينفعش يضيّع شغل مستخدم من غير سؤال.
                if (clsUnsavedState.HasUnsavedInput(active))
                {
                    DialogResult confirm = MessageBox.Show(
                        active,
                        "فيه بيانات مش محفوظة، متأكد إنك عايز تقفل؟",
                        "تأكيد الإغلاق",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2);

                    if (confirm != DialogResult.Yes)
                        return true;
                }

                active.DialogResult = DialogResult.Cancel;
                active.Close();

                return true;

                return false;
            }
        }
    }
}
