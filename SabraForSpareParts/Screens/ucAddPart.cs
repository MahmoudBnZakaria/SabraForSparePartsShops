using Sabra.DataLayer.Models;
using Sabra.LogicLayer;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static SkiaSharp.HarfBuzz.SKShaper;

namespace SabraForSpareParts.Screens
{
    public partial class ucAddPart : SabraUserControl
    {

        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;

        /// <summary>الحفظ مفتوح بس لما كل القوائم المطلوبة تكون اتحملت.</summary>
        private bool _lookupsReady;

        private readonly clsInventoryBusiness _inventoryBusiness =
            new clsInventoryBusiness();


        public ucAddPart()
        {
            InitializeComponent();

            BuildFormLayout();




            ConfigureControls();
            LoadLookups();
            WireEvents();
        }

        /// <summary>
        /// الشاشة كانت: هيدر فوق، فورمين بإحداثيات ثابتة (١٨٠ و٥٧٠)، وشريط حفظ ملزوق تحت. بقت حاوية بصفوف ومساحة مرنة بين الفورم وشريط الحفظ.
        /// </summary>
        /// <summary>
        /// النموذج: هيدر / جسم بيسكرول (عنوان كل حقل مع حقله، ١-٢-٣ أعمدة) /
        /// أزرار الحفظ ثابتة تحت.
        /// </summary>
        private void BuildFormLayout()
        {
            if (_rootLayout != null)
                return;

            var flow = clsFormFlow.Build(sabraPanel1, sabraPanel2);

            Control header = clsFormShell.HeaderControl(this, spnlTopPanel);

            spnSave.Dock = DockStyle.Fill;
            spnSave.Margin = new Padding(0);

            // زرار الإلغاء اسمه في المصمم «مسح» زي زرار «مسح النموذج» بالظبط —
            // الاتنين كانوا بيلبسوا على بعض. اسمه بقى «إلغاء» زي وظيفته.
            if (stbnCancel != null)
                stbnCancel.Text = "إلغاء";

            // أزرار النموذج كلها في شريط واحد تحت: «مسح النموذج» وأي زرار
            // كان جوه بانلات الحقول (كان بيطلع مستطيل أزرق ممدود).
            if (sbtnClearForm != null)
            {
                sbtnClearForm.Parent?.Controls.Remove(sbtnClearForm);
                spnSave.Controls.Add(sbtnClearForm);
            }

            foreach (Control action in clsFormFlow.ActionButtons)
            {
                action.Parent?.Controls.Remove(action);
                spnSave.Controls.Add(action);
            }

            clsFormFlow.ActionButtons.Clear();

            clsFormFlow.ArrangeButtons(spnSave);

            _rootLayout = clsScreenRows.Build(this)
                .AddRow(header, 0, clsScreenHeader.Height, clsScreenHeader.Height)
                .Grid(flow.Body)
                .AddRow(spnSave, 0, 64, 72)
                .Apply();
        }

        private void BuildRootLayout()
        {
            if (_rootLayout != null)
                return;

            _rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Margin = new Padding(0),
                Padding = clsMetrics.Screen,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, clsScreenHeader.Height + clsMetrics.RowGap));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Min(Math.Max(60, sabraPanel1.Height), 200) + clsMetrics.RowGap));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Min(Math.Max(60, sabraPanel2.Height), 200) + clsMetrics.RowGap));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Min(Math.Max(60, spnSave.Height), 200) + clsMetrics.RowGap));
            Controls.Add(_rootLayout);
            _rootLayout.BringToFront();

            // الهيدر القديم بيتشال وبيتبني مكانه الهيدر الموحّد (نفس الأزرار).
            Control[] rows = { clsFormShell.HeaderControl(this, spnlTopPanel), sabraPanel1, sabraPanel2, null, spnSave };

            for (int i = 0; i < rows.Length; i++)
            {
                Control child = rows[i];

                if (child == null)
                    continue;

                Controls.Remove(child);

                child.Dock = DockStyle.Fill;
                child.Anchor = AnchorStyles.None;
                child.Margin = clsMetrics.Row;

                clsTableLayoutSafe.Place(_rootLayout, child, 0, i);
            }
        }



        private void ConfigureControls()
        {
            // الأسعار
            stbxPurchasePrice.KeyPress += DecimalTextBox_KeyPress;
            stbxSellPrice.KeyPress += DecimalTextBox_KeyPress;
            stbxProfitPercentage.KeyPress += DecimalTextBox_KeyPress;

            // الكميات
            stbxCurrentAmount.KeyPress += IntegerTextBox_KeyPress;
            stbxMiniAmount.KeyPress += IntegerTextBox_KeyPress;

            // منع إدخال مسافات زائدة
            stxbxParcode.Leave += TextBox_Trim;
            stxbxPartName.Leave += TextBox_Trim;
            stbxAlternativePart.Leave += TextBox_Trim;
            stbxTechnicalNum.Leave += TextBox_Trim;

            // البداية
            stbxSellPrice.ReadOnly = true;
        }


        private void WireEvents()
        {
            sbtnSave.Click += sbtnSave_Click;

            sbtnSaveAndAdd.Click += sbtnSaveAndAdd_Click;

            stbnCancel.Click += stbnCancel_Click;


            addBrand.Click += addBrand_Click;

            addClassification.Click += addClassification_Click;

            stbxPurchasePrice.TextChanged += PriceCalculation_TextChanged;
            stbxProfitPercentage.TextChanged += PriceCalculation_TextChanged;
        }


        /// <summary>
        /// القوائم الأربعة (مورد/تصنيف/ماركة/وحدة) بتتجاب مع بعض في الخلفية،
        /// والشاشة بتفضل مستجيبة. أي فشل بيتجمع في رسالة واحدة بدل أربع رسائل،
        /// والحفظ بيتقفل لحد ما القوائم تبقى جاهزة.
        /// </summary>
        private async void LoadLookups()
        {
            var errors = new List<string>();

            clsBusy.Begin(this);

            try
            {
                var supplierBusiness = new clsSupplierBusiness();

                var suppliersTask = Task.Run(() => supplierBusiness.GetAll());
                var categoriesTask = Task.Run(() => _inventoryBusiness.GetCategories());
                var brandsTask = Task.Run(() => _inventoryBusiness.GetBrands());
                var unitsTask = Task.Run(() => _inventoryBusiness.GetUnits());

                await Task.WhenAll(suppliersTask, categoriesTask, brandsTask, unitsTask);

                BindLookup(scbxSupplier, suppliersTask.Result, "SupplierName", "SupplierID",
                    "الموردين", errors);

                BindLookup(scbxClassification, categoriesTask.Result, "CategoryName", "CategoryID",
                    "التصنيفات", errors);

                BindLookup(scbxBrand, brandsTask.Result, "BrandName", "BrandID",
                    "الماركات", errors);

                BindLookup(scbxUnitOfSale, unitsTask.Result, "UnitName", "UnitID",
                    "وحدات البيع", errors);
            }
            catch (Exception ex)
            {
                errors.Add("تحميل القوائم: " + ex.Message);
            }
            finally
            {
                clsBusy.End(this);
            }

            _lookupsReady = errors.Count == 0;

            SetSaveEnabled(_lookupsReady);

            if (errors.Count > 0)
            {
                MessageBox.Show(
                    "بعض القوائم مش قادرة تتحمل، والحفظ متوقف لحد ما تتحمل كلها:"
                    + Environment.NewLine + Environment.NewLine
                    + string.Join(Environment.NewLine, errors),
                    "القوائم مش جاهزة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void BindLookup<T>(
            SabraComboBox combo,
            OperationResult<List<T>> result,
            string displayMember,
            string valueMember,
            string label,
            List<string> errors)
        {
            if (combo == null)
                return;

            if (result == null || !result.Success)
            {
                errors.Add($"{label}: {result?.Message ?? "تعذر التحميل"}");
                return;
            }

            combo.DataSource = result.Data;
            combo.DisplayMember = displayMember;
            combo.ValueMember = valueMember;
            combo.SelectedIndex = -1;
        }

        /// <summary>إعادة تحميل الماركات بعد إضافة ماركة من النافذة الفرعية، من غير ما تعطّل الشاشة.</summary>
        private async void ReloadBrands()
        {
            var result = await Task.Run(() => _inventoryBusiness.GetBrands());

            var errors = new List<string>();

            BindLookup(scbxBrand, result, "BrandName", "BrandID", "الماركات", errors);

            if (errors.Count > 0)
                SabraToast.Warning(this, errors[0]);
        }

        /// <summary>إعادة تحميل التصنيفات بعد إضافة تصنيف من النافذة الفرعية.</summary>
        private async void ReloadCategories()
        {
            var result = await Task.Run(() => _inventoryBusiness.GetCategories());

            var errors = new List<string>();

            BindLookup(scbxClassification, result, "CategoryName", "CategoryID", "التصنيفات", errors);

            if (errors.Count > 0)
                SabraToast.Warning(this, errors[0]);
        }

        private void SetSaveEnabled(bool enabled)
        {
            if (sbtnSave != null)
                sbtnSave.Enabled = enabled;

            if (sbtnSaveAndAdd != null)
                sbtnSaveAndAdd.Enabled = enabled;
        }




        private decimal GetDecimal(SabraTextBox textBox)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
                return 0;

            return decimal.TryParse(
                textBox.Text.Trim(),
                out decimal value)
                ? value
                : 0;
        }


        private int GetInteger(SabraTextBox textBox)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
                return 0;

            return int.TryParse(
                textBox.Text.Trim(),
                out int value)
                ? value
                : 0;
        }



        private void PriceCalculation_TextChanged(
            object sender,
            EventArgs e)
        {
            decimal purchasePrice = GetDecimal(stbxPurchasePrice);
            decimal profitPercentage = GetDecimal(stbxProfitPercentage);

            if (purchasePrice <= 0 || profitPercentage <= 0)
            {
                stbxSellPrice.Text = "0";
                return;
            }

            decimal sellingPrice =
                _inventoryBusiness.CalcSellingPrice(
                    purchasePrice,
                    profitPercentage);

            stbxSellPrice.Text = sellingPrice.ToString("0.00");
        }



        private InventoryItem BuildInventoryItem()
        {
            return new InventoryItem
            {
                Barcode = GetText(stxbxParcode),

                PartName = GetText(stxbxPartName),

                TechnicalNumber = GetText(stbxTechnicalNum),

                CategoryID = GetSelectedID(scbxClassification),

                BrandID = GetSelectedID(scbxBrand),

                UnitID = GetSelectedID(scbxUnitOfSale),

                SupplierID = GetSelectedID(scbxSupplier),

                PurchasePrice = GetDecimal(stbxPurchasePrice),

                MarkupPercent = GetDecimal(stbxProfitPercentage),

                SellingPrice = GetDecimal(stbxSellPrice),

                CurrentStock = GetInteger(stbxCurrentAmount),

                MinLimit = GetInteger(stbxMiniAmount),

                CrossRefID = GetAlternativePartID(),

                Notes = GetText(stbxNotes)
            };
        }



        private string GetText(SabraTextBox textBox)
        {
            return string.IsNullOrWhiteSpace(textBox.Text)
                ? null
                : textBox.Text.Trim();
        }


        private int GetSelectedID(SabraComboBox comboBox)
        {
            if (comboBox.SelectedIndex < 0 ||
                comboBox.SelectedValue == null)
            {
                return 0;
            }

            if (int.TryParse(
                comboBox.SelectedValue.ToString(),
                out int id))
            {
                return id;
            }

            return 0;
        }


        private int? GetAlternativePartID()
        {
            if (string.IsNullOrWhiteSpace(stbxAlternativePart.Text))
                return null;

            if (int.TryParse(
                stbxAlternativePart.Text.Trim(),
                out int id) &&
                id > 0)
            {
                return id;
            }

            return null;
        }



        private void SavePart(bool clearAfterSave)
        {
            if (!_lookupsReady)
            {
                SabraToast.Warning(this, "القوائم لسه بتحمل، استنى لحظة وجرب تاني.");

                return;
            }

            string ErrorMessage = "";
            try
            {
                InventoryItem item = BuildInventoryItem();

                var result = _inventoryBusiness.AddPart(item);
                ErrorMessage = result.Message;
                if (!result.Success)
                {
                    MessageBox.Show(
                        result.Message,
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                SabraToast.Success(this, result.Message);

                if (clearAfterSave)
                {
                    ClearForm();
                    stxbxPartName.Focus();
                }
                else
                {
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"حدث خطأ أثناء إضافة القطعة:\n{ErrorMessage }",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        private void sbtnSave_Click(
            object sender,
            EventArgs e)
        {
            SavePart(false);
        }



        private void sbtnSaveAndAdd_Click(
            object sender,
            EventArgs e)
        {
            SavePart(true);
        }



        private void stbnCancel_Click(
            object sender,
            EventArgs e)
        {
            ClearForm();
        }



        private void ClearForm()
        {
            stxbxParcode.Clear();
            stxbxPartName.Clear();
            stbxTechnicalNum.Clear();

            stbxPurchasePrice.Clear();
            stbxProfitPercentage.Clear();
            stbxSellPrice.Clear();

            stbxCurrentAmount.Clear();
            stbxMiniAmount.Clear();

            stbxAlternativePart.Clear();
            stbxNotes.Clear();

            scbxSupplier.SelectedIndex = -1;
            scbxClassification.SelectedIndex = -1;
            scbxBrand.SelectedIndex = -1;
            scbxUnitOfSale.SelectedIndex = -1;

            stxbxPartName.Focus();
        }



        private void addBrand_Click(
            object sender,
            EventArgs e)
        {
            using (Form frm = new Form())
            {
                frm.Text = "إضافة ماركة";
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.Size = new System.Drawing.Size(400, 180);

                TextBox txtName = new TextBox
                {
                    Dock = DockStyle.Top,
                    Margin = new Padding(10)
                };

                Button btnSave = new Button
                {
                    Text = "حفظ",
                    Dock = DockStyle.Bottom,
                    Height = 40
                };

                frm.Controls.Add(txtName);
                frm.Controls.Add(btnSave);

                btnSave.Click += (s, ev) =>
                {
                    var result =
                        _inventoryBusiness.AddBrand(txtName.Text);

                    if (!result.Success)
                    {
                        MessageBox.Show(
                            result.Message,
                            "تنبيه",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    frm.DialogResult = DialogResult.OK;
                    frm.Close();
                };

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    ReloadBrands();
                }
            }
        }



        private void addClassification_Click(
            object sender,
            EventArgs e)
        {
            using (Form frm = new Form())
            {
                frm.Text = "إضافة تصنيف";
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.Size = new System.Drawing.Size(400, 180);

                TextBox txtName = new TextBox
                {
                    Dock = DockStyle.Top,
                    Margin = new Padding(10)
                };

                Button btnSave = new Button
                {
                    Text = "حفظ",
                    Dock = DockStyle.Bottom,
                    Height = 40
                };

                frm.Controls.Add(txtName);
                frm.Controls.Add(btnSave);

                btnSave.Click += (s, ev) =>
                {
                    var result =
                        _inventoryBusiness.AddCategory(txtName.Text);

                    if (!result.Success)
                    {
                        MessageBox.Show(
                            result.Message,
                            "تنبيه",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    frm.DialogResult = DialogResult.OK;
                    frm.Close();
                };

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    ReloadCategories();
                }
            }
        }


        private void TextBox_Trim(
            object sender,
            EventArgs e)
        {
            if (sender is SabraTextBox textBox)
                textBox.Text = textBox.Text.Trim();
        }

        private void DecimalTextBox_KeyPress(
            object sender,
            KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '.' &&
                !((SabraTextBox)sender).Text.Contains("."))
            {
                return;
            }

            e.Handled = true;
        }



        private void IntegerTextBox_KeyPress(
            object sender,
            KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (!char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void sbtnClearForm_Click(object sender, EventArgs e)
        {
            ClearForm();
        }


    }
}