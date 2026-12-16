using Sabra.DataLayer.Models;
using Sabra.LogicLayer;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// إضافة أو تعديل مورد.
    ///
    /// كل الحفظ بيمر على clsSupplierBusiness، فالتحقق من الاسم والرصيد الافتتاحي
    /// في مكان واحد. الرصيد الافتتاحي بيتحدد وقت الإضافة بس؛ أي تعديل بعده
    /// بيتعمل من زرار «دفع» أو من تسوية الرصيد عشان يفضل له أثر في السجل.
    ///
    /// الكيبورد: Tab للتنقل، Enter حفظ، Esc إلغاء.
    /// </summary>
    public class frmSupplierEdit : Form
    {
        private const string CairoFontName = "Cairo";

        private readonly clsSupplierBusiness _supplierBusiness = new clsSupplierBusiness();
        private readonly Supplier? _existing;

        private TextBox _txtName = null!;
        private TextBox _txtContact = null!;
        private TextBox _txtPhone = null!;
        private TextBox _txtAddress = null!;
        private NumericUpDown _numOpeningBalance = null!;
        private Label _lblOpeningBalance = null!;
        private Label _lblStatus = null!;
        private Button _btnSave = null!;
        private Button _btnCancel = null!;

        /// <summary>المورد بعد الحفظ (جديد أو معدّل).</summary>
        public Supplier? SavedSupplier { get; private set; }

        public frmSupplierEdit(Supplier? existing = null)
        {
            _existing = existing;

            BuildUi();
            FillValues();
        }

        private bool IsEdit => _existing != null;

        private void BuildUi()
        {
            Text = IsEdit ? "تعديل بيانات المورد" : "إضافة مورد جديد";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(520, 430);
            BackColor = Color.FromArgb(15, 23, 42);
            ForeColor = Color.WhiteSmoke;
            Font = new Font(CairoFontName, 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            KeyPreview = true;

            var lblTitle = MakeLabel(IsEdit ? "بيانات المورد" : "مورد جديد", 15F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 16);
            lblTitle.Size = new Size(470, 30);

            var lblName = MakeLabel("اسم المورد *", 10F, FontStyle.Bold);
            lblName.Location = new Point(20, 58);
            lblName.Size = new Size(200, 22);

            _txtName = MakeTextBox();
            _txtName.Location = new Point(20, 82);
            _txtName.Size = new Size(470, 30);
            _txtName.TabIndex = 0;
            _txtName.AccessibleName = "اسم المورد";

            var lblContact = MakeLabel("الشخص المسؤول", 10F, FontStyle.Bold);
            lblContact.Location = new Point(20, 122);
            lblContact.Size = new Size(220, 22);

            _txtContact = MakeTextBox();
            _txtContact.Location = new Point(20, 146);
            _txtContact.Size = new Size(220, 30);
            _txtContact.TabIndex = 1;
            _txtContact.AccessibleName = "الشخص المسؤول";

            var lblPhone = MakeLabel("التليفون", 10F, FontStyle.Bold);
            lblPhone.Location = new Point(270, 122);
            lblPhone.Size = new Size(220, 22);

            _txtPhone = MakeTextBox();
            _txtPhone.Location = new Point(270, 146);
            _txtPhone.Size = new Size(220, 30);
            _txtPhone.TabIndex = 2;
            _txtPhone.AccessibleName = "التليفون";

            var lblAddress = MakeLabel("العنوان", 10F, FontStyle.Bold);
            lblAddress.Location = new Point(20, 186);
            lblAddress.Size = new Size(220, 22);

            _txtAddress = MakeTextBox();
            _txtAddress.Location = new Point(20, 210);
            _txtAddress.Size = new Size(470, 30);
            _txtAddress.TabIndex = 3;
            _txtAddress.AccessibleName = "العنوان";

            _lblOpeningBalance = MakeLabel("الرصيد الافتتاحي (مديونيتنا له)", 10F, FontStyle.Bold);
            _lblOpeningBalance.Location = new Point(20, 250);
            _lblOpeningBalance.Size = new Size(260, 22);

            _numOpeningBalance = new NumericUpDown
            {
                Location = new Point(290, 246),
                Size = new Size(200, 30),
                DecimalPlaces = 2,
                Maximum = 999_999_999m,
                Minimum = 0m,
                Font = new Font(CairoFontName, 11F, FontStyle.Regular, GraphicsUnit.Point, 0),
                TextAlign = HorizontalAlignment.Left,
                TabIndex = 4,
                AccessibleName = "الرصيد الافتتاحي",
                Enabled = !IsEdit
            };

            var lblBalanceHint = MakeLabel(
                IsEdit
                    ? "الرصيد بيتعدل من «دفع» أو تسوية الرصيد عشان يفضل له أثر في السجل."
                    : "لو المورد له فلوس عندنا من قبل ما نبدأ، اكتبها هنا.",
                9F, FontStyle.Regular);
            lblBalanceHint.Location = new Point(20, 280);
            lblBalanceHint.Size = new Size(470, 22);
            lblBalanceHint.ForeColor = Color.FromArgb(148, 163, 184);

            _lblStatus = MakeLabel(string.Empty, 9.5F, FontStyle.Regular);
            _lblStatus.Location = new Point(20, 310);
            _lblStatus.Size = new Size(470, 40);
            _lblStatus.ForeColor = Color.FromArgb(248, 113, 113);

            _btnSave = MakeButton(IsEdit ? "حفظ التعديل" : "إضافة المورد", true);
            _btnSave.Location = new Point(20, 360);
            _btnSave.Size = new Size(180, 40);
            _btnSave.TabIndex = 5;
            _btnSave.Click += (_, _) => Save();

            _btnCancel = MakeButton("إلغاء", false);
            _btnCancel.Location = new Point(216, 360);
            _btnCancel.Size = new Size(150, 40);
            _btnCancel.TabIndex = 6;
            _btnCancel.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Controls.AddRange(new Control[]
            {
                lblTitle, lblName, _txtName, lblContact, _txtContact, lblPhone, _txtPhone,
                lblAddress, _txtAddress, _lblOpeningBalance, _numOpeningBalance, lblBalanceHint,
                _lblStatus, _btnSave, _btnCancel
            });

            AcceptButton = _btnSave;
            CancelButton = _btnCancel;
        }

        private void FillValues()
        {
            if (_existing == null) return;

            _txtName.Text = _existing.SupplierName;
            _txtContact.Text = _existing.ContactPerson;
            _txtPhone.Text = _existing.PhoneNumber;
            _txtAddress.Text = _existing.Address;
            _numOpeningBalance.Value = _existing.SupplierBalance;
        }

        private void Save()
        {
            var name = _txtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                SetStatus("اسم المورد مطلوب.");
                _txtName.Focus();
                return;
            }

            var supplier = _existing ?? new Supplier();

            supplier.SupplierName = name;
            supplier.ContactPerson = _txtContact.Text.Trim();
            supplier.PhoneNumber = _txtPhone.Text.Trim();
            supplier.Address = _txtAddress.Text.Trim();

            if (!IsEdit)
                supplier.SupplierBalance = _numOpeningBalance.Value;

            var result = IsEdit
                ? _supplierBusiness.Update(supplier)
                : _supplierBusiness.Add(supplier);

            if (!result.Success)
            {
                SetStatus(result.Message);
                return;
            }

            if (!IsEdit)
                supplier.SupplierID = result.NewID;

            SavedSupplier = supplier;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void SetStatus(string message) => _lblStatus.Text = message;

        private static Label MakeLabel(string text, float size, FontStyle style) => new()
        {
            Text = text,
            Font = new Font(CairoFontName, size, style, GraphicsUnit.Point, 0),
            ForeColor = Color.WhiteSmoke,
            BackColor = Color.Transparent,
            AutoSize = false
        };

        private static TextBox MakeTextBox() => new()
        {
            Font = new Font(CairoFontName, 11F, FontStyle.Regular, GraphicsUnit.Point, 0),
            BackColor = Color.FromArgb(30, 41, 59),
            ForeColor = Color.WhiteSmoke,
            BorderStyle = BorderStyle.FixedSingle
        };

        private static Button MakeButton(string text, bool primary) => new()
        {
            Text = text,
            Font = new Font(CairoFontName, 10F, FontStyle.Bold, GraphicsUnit.Point, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = primary ? Color.FromArgb(37, 99, 235) : Color.FromArgb(51, 65, 85),
            ForeColor = Color.WhiteSmoke,
            UseVisualStyleBackColor = true
        };
    }
}
