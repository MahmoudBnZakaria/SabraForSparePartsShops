using Sabra.DataLayer.Models;
using Sabra.LogicLayer;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    /// <summary>
    /// إضافة أو تعديل توافق قطعة مع سيارة (شركة + موديل + سنوات).
    ///
    /// القطعة بتتختار من المخزون بالاسم أو الباركود، مش بتتكتب كنص،
    /// لأن التوافق في الداتابيز مرتبط برقم القطعة (Part_ID).
    ///
    /// التعديل = حذف السطر القديم وإضافة واحد جديد، لأن مفيش Stored Procedure
    /// للتعديل في الباك إند. الحذف والإضافة بيمروا على clsCompatibilityBusiness.
    ///
    /// الكيبورد: Tab للتنقل، Enter حفظ، Esc إلغاء.
    /// </summary>
    public class frmCompatibilityEdit : Form
    {
        private const string CairoFontName = "Cairo";

        private readonly clsCompatibilityBusiness _compatibilityBusiness = new clsCompatibilityBusiness();
        private readonly clsInventoryBusiness _inventoryBusiness = new clsInventoryBusiness();
        private readonly CarCompatibility? _existing;

        private ComboBox _cbxPart = null!;
        private TextBox _txtMake = null!;
        private TextBox _txtModel = null!;
        private TextBox _txtYears = null!;
        private Label _lblStatus = null!;
        private Button _btnSave = null!;
        private Button _btnCancel = null!;

        private List<PartChoice> _parts = new List<PartChoice>();

        public bool Saved { get; private set; }

        public frmCompatibilityEdit(CarCompatibility? existing = null)
        {
            _existing = existing;

            BuildUi();
            LoadParts();
            FillValues();
        }

        private bool IsEdit => _existing != null;

        private void BuildUi()
        {
            Text = IsEdit ? "تعديل توافق سيارة" : "إضافة توافق سيارة";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(540, 400);
            BackColor = Color.FromArgb(15, 23, 42);
            ForeColor = Color.WhiteSmoke;
            Font = new Font(CairoFontName, 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            KeyPreview = true;

            var lblTitle = MakeLabel(IsEdit ? "تعديل التوافق" : "توافق جديد", 15F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 16);
            lblTitle.Size = new Size(490, 30);

            var lblPart = MakeLabel("القطعة *", 10F, FontStyle.Bold);
            lblPart.Location = new Point(20, 58);
            lblPart.Size = new Size(220, 22);

            _cbxPart = new ComboBox
            {
                Location = new Point(20, 82),
                Size = new Size(490, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font(CairoFontName, 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0),
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.WhiteSmoke,
                TabIndex = 0,
                AccessibleName = "القطعة"
            };

            var lblMake = MakeLabel("شركة السيارة *", 10F, FontStyle.Bold);
            lblMake.Location = new Point(20, 122);
            lblMake.Size = new Size(220, 22);

            _txtMake = MakeTextBox();
            _txtMake.Location = new Point(20, 146);
            _txtMake.Size = new Size(235, 30);
            _txtMake.TabIndex = 1;
            _txtMake.AccessibleName = "شركة السيارة";

            var lblModel = MakeLabel("الموديل *", 10F, FontStyle.Bold);
            lblModel.Location = new Point(275, 122);
            lblModel.Size = new Size(235, 22);

            _txtModel = MakeTextBox();
            _txtModel.Location = new Point(275, 146);
            _txtModel.Size = new Size(235, 30);
            _txtModel.TabIndex = 2;
            _txtModel.AccessibleName = "الموديل";

            var lblYears = MakeLabel("سنوات التشغيل", 10F, FontStyle.Bold);
            lblYears.Location = new Point(20, 186);
            lblYears.Size = new Size(220, 22);

            _txtYears = MakeTextBox();
            _txtYears.Location = new Point(20, 210);
            _txtYears.Size = new Size(235, 30);
            _txtYears.TabIndex = 3;
            _txtYears.AccessibleName = "سنوات التشغيل";

            var lblYearsHint = MakeLabel("مثال: 2018-2023 أو 2019", 9F, FontStyle.Regular);
            lblYearsHint.Location = new Point(275, 214);
            lblYearsHint.Size = new Size(235, 22);
            lblYearsHint.ForeColor = Color.FromArgb(148, 163, 184);

            _lblStatus = MakeLabel(string.Empty, 9.5F, FontStyle.Regular);
            _lblStatus.Location = new Point(20, 250);
            _lblStatus.Size = new Size(490, 44);
            _lblStatus.ForeColor = Color.FromArgb(248, 113, 113);

            _btnSave = MakeButton(IsEdit ? "حفظ التعديل" : "إضافة", true);
            _btnSave.Location = new Point(20, 310);
            _btnSave.Size = new Size(180, 40);
            _btnSave.TabIndex = 4;
            _btnSave.Click += (_, _) => Save();

            _btnCancel = MakeButton("إلغاء", false);
            _btnCancel.Location = new Point(216, 310);
            _btnCancel.Size = new Size(150, 40);
            _btnCancel.TabIndex = 5;
            _btnCancel.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Controls.AddRange(new Control[]
            {
                lblTitle, lblPart, _cbxPart, lblMake, _txtMake, lblModel, _txtModel,
                lblYears, _txtYears, lblYearsHint, _lblStatus, _btnSave, _btnCancel
            });

            AcceptButton = _btnSave;
            CancelButton = _btnCancel;
        }

        private void LoadParts()
        {
            var result = _inventoryBusiness.GetAll();

            if (!result.Success || result.Data == null)
            {
                SetStatus("تعذر تحميل قطع الغيار: " + result.Message);
                _cbxPart.Enabled = false;
                return;
            }

            _parts = result.Data
                .Where(item => !item.IsDeleted)
                .Select(item => new PartChoice(
                    item.PartID,
                    string.IsNullOrWhiteSpace(item.Barcode)
                        ? item.PartName
                        : $"{item.PartName} — {item.Barcode}"))
                .OrderBy(x => x.Display)
                .ToList();

            _cbxPart.DataSource = _parts;
            _cbxPart.DisplayMember = nameof(PartChoice.Display);
            _cbxPart.ValueMember = nameof(PartChoice.Id);

            if (_parts.Count == 0)
                SetStatus("مفيش قطع غيار مسجلة. ضيف قطعة من شاشة المخزون الأول.");
        }

        private void FillValues()
        {
            if (_existing == null) return;

            _cbxPart.SelectedValue = _existing.PartID;
            _txtMake.Text = _existing.CarMake;
            _txtModel.Text = _existing.CarModel;
            _txtYears.Text = _existing.YearRange;
        }

        private void Save()
        {
            if (_cbxPart.SelectedValue == null || _cbxPart.SelectedValue is not int partID || partID <= 0)
            {
                SetStatus("اختار القطعة.");
                _cbxPart.Focus();
                return;
            }

            var make = _txtMake.Text.Trim();
            var model = _txtModel.Text.Trim();

            if (string.IsNullOrWhiteSpace(make) || string.IsNullOrWhiteSpace(model))
            {
                SetStatus("شركة السيارة والموديل مطلوبين.");
                return;
            }

            var compatibility = new CarCompatibility
            {
                PartID = partID,
                CarMake = make,
                CarModel = model,
                YearRange = string.IsNullOrWhiteSpace(_txtYears.Text) ? null! : _txtYears.Text.Trim()
            };

            // مفيش Stored Procedure للتعديل: بنحذف القديم ونضيف الجديد.
            if (IsEdit && _existing != null)
            {
                var deleteResult = _compatibilityBusiness.Delete(_existing.CompatibilityID);

                if (!deleteResult.Success)
                {
                    SetStatus("تعذر تعديل السطر: " + deleteResult.Message);
                    return;
                }
            }

            var addResult = _compatibilityBusiness.Add(compatibility);

            if (!addResult.Success)
            {
                SetStatus(addResult.Message);
                return;
            }

            Saved = true;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void SetStatus(string message) => _lblStatus.Text = message;

        private sealed class PartChoice
        {
            public PartChoice(int id, string display)
            {
                Id = id;
                Display = display;
            }

            public int Id { get; }
            public string Display { get; }
        }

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
