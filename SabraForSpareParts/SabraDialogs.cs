using System;
using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// صناديق إدخال صغيرة مشتركة بين الشاشات، بدل ما كل شاشة تكتب نسختها.
    /// كلها كيبورد فقط: Enter = موافق، Esc = إلغاء، والتركيز بيبدأ في أول حقل.
    /// </summary>
    public static class SabraDialogs
    {
        private const string CairoFontName = "Cairo";

        /// <summary>سؤال نصي واحد. بيرجع null لو المستخدم لغى.</summary>
        public static string? Prompt(string title, string message, string initialValue = "")
        {
            using var form = CreateForm(title, 460, 200);

            var lblMessage = CreateLabel(message, 11F, FontStyle.Bold);
            lblMessage.Location = new Point(20, 18);
            lblMessage.Size = new Size(400, 26);

            var txtValue = CreateTextBox();
            txtValue.Location = new Point(20, 52);
            txtValue.Size = new Size(400, 30);
            txtValue.Text = initialValue;
            txtValue.SelectAll();

            var btnOk = CreateButton("موافق", true);
            btnOk.Location = new Point(20, 100);
            btnOk.Size = new Size(140, 38);
            btnOk.DialogResult = DialogResult.OK;

            var btnCancel = CreateButton("إلغاء", false);
            btnCancel.Location = new Point(176, 100);
            btnCancel.Size = new Size(140, 38);
            btnCancel.DialogResult = DialogResult.Cancel;

            form.Controls.AddRange(new Control[] { lblMessage, txtValue, btnOk, btnCancel });
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;
            form.ActiveControl = txtValue;

            return form.ShowDialog(ActiveOwner()) == DialogResult.OK ? txtValue.Text.Trim() : null;
        }

        /// <summary>سؤال مبلغ. بيرجع null لو المستخدم لغى أو كتب قيمة مش رقم.</summary>
        public static decimal? PromptAmount(string title, string message, string label = "المبلغ", decimal initialValue = 0m)
        {
            using var form = CreateForm(title, 460, 200);

            var lblMessage = CreateLabel(message, 10.5F, FontStyle.Regular);
            lblMessage.Location = new Point(20, 16);
            lblMessage.Size = new Size(400, 40);

            var lblAmount = CreateLabel(label, 10F, FontStyle.Bold);
            lblAmount.Location = new Point(20, 62);
            lblAmount.Size = new Size(160, 22);

            var numAmount = new NumericUpDown
            {
                Location = new Point(190, 58),
                Size = new Size(230, 30),
                DecimalPlaces = 2,
                Maximum = 999_999_999m,
                Minimum = 0m,
                Value = initialValue,
                Font = clsTheme.Font(11F, FontStyle.Regular),
                TextAlign = HorizontalAlignment.Left
            };

            var btnOk = CreateButton("موافق", true);
            btnOk.Location = new Point(20, 108);
            btnOk.Size = new Size(140, 38);
            btnOk.DialogResult = DialogResult.OK;

            var btnCancel = CreateButton("إلغاء", false);
            btnCancel.Location = new Point(176, 108);
            btnCancel.Size = new Size(140, 38);
            btnCancel.DialogResult = DialogResult.Cancel;

            form.Controls.AddRange(new Control[] { lblMessage, lblAmount, numAmount, btnOk, btnCancel });
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;
            form.ActiveControl = numAmount;

            return form.ShowDialog(ActiveOwner()) == DialogResult.OK ? numAmount.Value : null;
        }

        /// <summary>مبلغ + سبب، لعمليات الخزنة وتسوية الأرصدة. بيرجع null لو المستخدم لغى.</summary>
        public static AmountReasonInput? PromptAmountAndReason(
            string title,
            string message,
            string amountLabel = "المبلغ",
            decimal initialAmount = 0m)
        {
            using var form = CreateForm(title, 480, 290);

            var lblMessage = CreateLabel(message, 10.5F, FontStyle.Regular);
            lblMessage.Location = new Point(20, 14);
            lblMessage.Size = new Size(420, 44);

            var lblAmount = CreateLabel(amountLabel, 10F, FontStyle.Bold);
            lblAmount.Location = new Point(20, 64);
            lblAmount.Size = new Size(160, 22);

            var numAmount = new NumericUpDown
            {
                Location = new Point(190, 60),
                Size = new Size(250, 30),
                DecimalPlaces = 2,
                Maximum = 999_999_999m,
                Minimum = 0m,
                Value = initialAmount,
                Font = clsTheme.Font(11F, FontStyle.Regular),
                TextAlign = HorizontalAlignment.Left
            };

            var lblReason = CreateLabel("السبب", 10F, FontStyle.Bold);
            lblReason.Location = new Point(20, 108);
            lblReason.Size = new Size(160, 22);

            var txtReason = CreateTextBox();
            txtReason.Location = new Point(190, 104);
            txtReason.Size = new Size(250, 30);

            var lblHint = CreateLabel("السبب مطلوب — بيسجل في سجل الأنشطة.", 9F, FontStyle.Regular);
            lblHint.Location = new Point(190, 138);
            lblHint.Size = new Size(250, 22);
            lblHint.ForeColor = clsTheme.TextMutedLight;

            var btnOk = CreateButton("موافق", true);
            btnOk.Location = new Point(20, 180);
            btnOk.Size = new Size(140, 38);
            btnOk.DialogResult = DialogResult.OK;

            var btnCancel = CreateButton("إلغاء", false);
            btnCancel.Location = new Point(176, 180);
            btnCancel.Size = new Size(140, 38);
            btnCancel.DialogResult = DialogResult.Cancel;

            // مفيش حفظ من غير سبب
            btnOk.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtReason.Text))
                {
                    MessageBox.Show("اكتب سبب العملية.", "بيانات ناقصة",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtReason.Focus();
                    form.DialogResult = DialogResult.None;
                }
            };

            form.Controls.AddRange(new Control[]
            {
                lblMessage, lblAmount, numAmount, lblReason, txtReason, lblHint, btnOk, btnCancel
            });
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;
            form.ActiveControl = numAmount;

            if (form.ShowDialog(ActiveOwner()) != DialogResult.OK)
                return null;

            return new AmountReasonInput(numAmount.Value, txtReason.Text.Trim());
        }

        /// <summary>اختيار من قائمة نصية. بيرجع النص المختار أو null لو المستخدم لغى.</summary>
        public static string? PickFromList(string title, string message, System.Collections.Generic.IEnumerable<string> items)
        {
            using var form = CreateForm(title, 480, 420);

            var lblMessage = CreateLabel(message, 10.5F, FontStyle.Regular);
            lblMessage.Location = new Point(20, 14);
            lblMessage.Size = new Size(430, 40);

            var list = new ListBox
            {
                Location = new Point(20, 58),
                Size = new Size(430, 260),
                Font = clsTheme.Font(10.5F, FontStyle.Regular),
                BackColor = clsTheme.SlateStrong,
                ForeColor = clsTheme.SurfaceSoft,
                BorderStyle = BorderStyle.FixedSingle,
                IntegralHeight = false,
                RightToLeft = RightToLeft.Yes
            };
            list.Items.AddRange(System.Linq.Enumerable.ToArray(items));
            if (list.Items.Count > 0) list.SelectedIndex = 0;

            var btnOk = CreateButton("موافق", true);
            btnOk.Location = new Point(20, 334);
            btnOk.Size = new Size(140, 38);
            btnOk.DialogResult = DialogResult.OK;

            var btnCancel = CreateButton("إلغاء", false);
            btnCancel.Location = new Point(176, 334);
            btnCancel.Size = new Size(140, 38);
            btnCancel.DialogResult = DialogResult.Cancel;

            // دبل كليك = اختيار
            list.DoubleClick += (_, _) =>
            {
                if (list.SelectedItem != null)
                {
                    form.DialogResult = DialogResult.OK;
                    form.Close();
                }
            };

            form.Controls.AddRange(new Control[] { lblMessage, list, btnOk, btnCancel });
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;
            form.ActiveControl = list;

            return form.ShowDialog(ActiveOwner()) == DialogResult.OK
                ? list.SelectedItem?.ToString()
                : null;
        }

        /// <summary>
        /// تأكيد واحد لكل الشاشات. بيرجع true لو المستخدم أكد.
        /// Esc أو «إلغاء» = رجوع، والتركيز بيبدأ على «إلغاء» في العمليات اللي بتضيع شغل.
        /// </summary>
        public static bool Confirm(string title, string message, string confirmText = "تأكيد", bool danger = true)
        {
            int width = 480;

            var measureFont = clsTheme.Font(10.5F, FontStyle.Regular);
            Size measured = TextRenderer.MeasureText(
                message ?? string.Empty,
                measureFont,
                new Size(width - 40, 0),
                TextFormatFlags.WordBreak | TextFormatFlags.RightToLeft);

            int textHeight = Math.Max(46, measured.Height + 8);

            using var form = CreateForm(title, width, textHeight + 110);

            var lblMessage = CreateLabel(message, 10.5F, FontStyle.Regular);
            lblMessage.Location = new Point(20, 18);
            lblMessage.Size = new Size(width - 40, textHeight);

            var btnConfirm = CreateButton(confirmText, true);
            btnConfirm.Location = new Point(20, textHeight + 40);
            btnConfirm.Size = new Size(150, 40);
            btnConfirm.DialogResult = DialogResult.OK;
            if (danger) btnConfirm.BackColor = Color.FromArgb(185, 28, 28);

            var btnCancel = CreateButton("إلغاء", false);
            btnCancel.Location = new Point(186, textHeight + 40);
            btnCancel.Size = new Size(150, 40);
            btnCancel.DialogResult = DialogResult.Cancel;

            form.Controls.AddRange(new Control[] { lblMessage, btnConfirm, btnCancel });
            form.AcceptButton = btnConfirm;
            form.CancelButton = btnCancel;
            form.ActiveControl = danger ? btnCancel : btnConfirm;

            return form.ShowDialog(ActiveOwner()) == DialogResult.OK;
        }

        public sealed class AmountReasonInput
        {
            public AmountReasonInput(decimal amount, string reason)
            {
                Amount = amount;
                Reason = reason;
            }

            public decimal Amount { get; }
            public string Reason { get; }
        }

        // ── أدوات ────────────────────────────────────────────────────
        private static Form CreateForm(string title, int width, int height) => new()
        {
            Text = title,
            ClientSize = new Size(width, height),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            BackColor = clsTheme.Navy,
            ForeColor = clsTheme.SurfaceSoft,
            Font = clsTheme.Font(11F, FontStyle.Regular),
            RightToLeft = RightToLeft.Yes,
            RightToLeftLayout = true,
            KeyPreview = true
        };

        /// <summary>
        /// المالك: النافذة النشطة الحالية. قبل كده الحوارات كانت بتفتح بـShowDialog() من غير مالك،
        /// فمكانها وترتيبها فوق البرنامج مش مضمونين.
        /// </summary>
        private static Form? ActiveOwner()
        {
            return Form.ActiveForm
                   ?? Application.OpenForms.Cast<Form>()
                       .LastOrDefault(form => form.Visible && !form.IsDisposed);
        }

        private static Label CreateLabel(string text, float size, FontStyle style) => new()
        {
            Text = text,
            Font = clsTheme.Font(size, style),
            ForeColor = clsTheme.SurfaceSoft,
            BackColor = Color.Transparent,
            AutoSize = false
        };

        private static TextBox CreateTextBox() => new()
        {
            Font = clsTheme.Font(11F, FontStyle.Regular),
            BackColor = clsTheme.SlateStrong,
            ForeColor = clsTheme.SurfaceSoft,
            BorderStyle = BorderStyle.FixedSingle
        };

        private static Button CreateButton(string text, bool primary) => new()
        {
            Text = text,
            Font = clsTheme.Font(10F, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            BackColor = primary ? clsTheme.Primary : clsTheme.SlateMid,
            ForeColor = clsTheme.SurfaceSoft,
            UseVisualStyleBackColor = false
        };
    }
}
