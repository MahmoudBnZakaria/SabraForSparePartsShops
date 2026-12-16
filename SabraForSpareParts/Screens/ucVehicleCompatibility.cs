using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using Sabra.DataLayer.Models;
using Sabra.LogicLayer;

namespace SabraForSpareParts.Screens
{
    public partial class ucVehicleCompatibility : SabraUserControl
    {

        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            LoadCompatibilities();
            ApplyFilters();
        }

        private readonly List<CompatibilityRow> _allCompatibilities = new();
        private readonly BindingSource _bindingSource = new();

        private readonly clsCompatibilityBusiness _compatibilityBusiness = new clsCompatibilityBusiness();

        public ucVehicleCompatibility()
        {
            InitializeComponent();

            Load += ucVehicleCompatibility_Load;
        }

        #region Load

        private void ucVehicleCompatibility_Load(object sender, EventArgs e)
        {
            LoadCompatibilities();

            BuildImportButton();

            SetupBrandFilter();
            SetupGrid();
            ApplyFilters();
        }

        #endregion

        #region Load From Database

        /// <summary>بيحمّل كل توافقات السيارات المسجلة من الداتابيز.</summary>
        private void LoadCompatibilities()
        {
            _allCompatibilities.Clear();

            var result = _compatibilityBusiness.GetAll();

            if (!result.Success)
            {
                MessageBox.Show(
                    "تعذر تحميل توافقات السيارات.\n\n" + result.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            foreach (var item in result.Data ?? new List<CarCompatibility>())
            {
                _allCompatibilities.Add(new CompatibilityRow
                {
                    CompatibilityID = item.CompatibilityID,
                    PartID = item.PartID,
                    PartName = item.PartName ?? string.Empty,
                    Brand = item.CarMake ?? string.Empty,
                    Model = item.CarModel ?? string.Empty,
                    YearRange = item.YearRange ?? string.Empty
                });
            }
        }

        #endregion


        #region Brand Filter

        private void SetupBrandFilter()
        {
            scbxBrand.Items.Clear();

            scbxBrand.Items.Add("كل الشركات");

            var brands = _allCompatibilities
                .Select(x => x.Brand)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            foreach (string brand in brands)
            {
                scbxBrand.Items.Add(brand);
            }

            scbxBrand.SelectedIndex = 0;
        }

        #endregion

        #region Grid

        private void SetupGrid()
        {
            sabraDataGridView1.AutoGenerateColumns = false;
            sabraDataGridView1.Columns.Clear();

            sabraDataGridView1.AllowUserToAddRows = false;
            sabraDataGridView1.AllowUserToDeleteRows = false;

            sabraDataGridView1.ReadOnly = true;

            sabraDataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            sabraDataGridView1.MultiSelect = false;

            sabraDataGridView1.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "PartName",
                    DataPropertyName = "PartName",
                    HeaderText = "اسم القطعة",
                    AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.Fill
                });

            sabraDataGridView1.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Brand",
                    DataPropertyName = "Brand",
                    HeaderText = "شركة السيارة",
                    AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.AllCells
                });

            sabraDataGridView1.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Model",
                    DataPropertyName = "Model",
                    HeaderText = "الموديل",
                    AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.AllCells
                });

            sabraDataGridView1.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Years",
                    DataPropertyName = "Years",
                    HeaderText = "سنوات التشغيل",
                    AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.AllCells
                });

            sabraDataGridView1.Columns.Add(
                new DataGridViewButtonColumn
                {
                    Name = "btnEdit",
                    HeaderText = "تعديل",
                    Text = "تعديل",
                    UseColumnTextForButtonValue = true,
                    AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.AllCells
                });

            sabraDataGridView1.Columns.Add(
                new DataGridViewButtonColumn
                {
                    Name = "btnDelete",
                    HeaderText = "حذف",
                    Text = "حذف",
                    UseColumnTextForButtonValue = true,
                    AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.AllCells
                });

            _bindingSource.DataSource = new List<CompatibilityRow>();

            sabraDataGridView1.DataSource = _bindingSource;
        }

        #endregion

        #region Filters

        private void ApplyFilters()
        {
            IEnumerable<CompatibilityRow> result =
                _allCompatibilities;

            // =========================================
            // 1. اسم القطعة
            // =========================================

            string partSearch =
                stxbPartInfo.Text.Trim();

            if (!string.IsNullOrWhiteSpace(partSearch))
            {
                result = result.Where(x =>
                    x.PartName.Contains(
                        partSearch,
                        StringComparison.OrdinalIgnoreCase));
            }

            // =========================================
            // 2. شركة السيارة
            // =========================================

            string selectedBrand =
                scbxBrand.SelectedItem?.ToString();

            if (!string.IsNullOrWhiteSpace(selectedBrand) &&
                selectedBrand != "كل الشركات")
            {
                result = result.Where(x =>
                    x.Brand.Equals(
                        selectedBrand,
                        StringComparison.OrdinalIgnoreCase));
            }

            // =========================================
            // 3. الموديل
            // =========================================

            string modelSearch =
                stxbxModel.Text.Trim();

            if (!string.IsNullOrWhiteSpace(modelSearch))
            {
                result = result.Where(x =>
                    x.Model.Contains(
                        modelSearch,
                        StringComparison.OrdinalIgnoreCase));
            }

            // =========================================
            // 4. سنة السيارة
            // =========================================

            string yearText =
                stxbYear.Text.Trim();

            if (int.TryParse(yearText, out int year))
                result = result.Where(x => MatchesYear(x, year));

            // =========================================
            // عرض النتيجة
            // =========================================

            _bindingSource.DataSource =
                result.ToList();
        }

        /// <summary>
        /// هل الموديل ده بيشتغل في السنة دي؟ السنة محفوظة كنص حر (مثال "2018-2023").
        /// السطور اللي مفيهاش سنوات بنعرضها برضه عشان الفلتر مبيخفيش قطعة ناقصة البيانات.
        /// </summary>
        private static bool MatchesYear(CompatibilityRow row, int year)
        {
            if (string.IsNullOrWhiteSpace(row.YearRange))
                return true;

            var years = Regex.Matches(row.YearRange, @"\d{4}")
                .Select(match => int.Parse(match.Value))
                .ToList();

            if (years.Count == 0)
                return true;

            if (years.Count == 1)
                return year == years[0];

            return year >= years.Min() && year <= years.Max();
        }

        private void scbxBrand_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ApplyFilters();
        }

        private void stxbPartInfo_TextChanged(
            object sender,
            EventArgs e)
        {
            ApplyFilters();
        }

        private void stxbxModel_TextChanged(
            object sender,
            EventArgs e)
        {
            ApplyFilters();
        }

        private void stxbYear_TextChanged(
            object sender,
            EventArgs e)
        {
            ApplyFilters();
        }

        #endregion

        #region Search

        private void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            ApplyFilters();
        }

        #endregion

        #region Grid Actions

        private void sabraDataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0)
                return;

            if (sabraDataGridView1.Rows[e.RowIndex]
                .DataBoundItem is not CompatibilityRow compatibility)
                return;

            string columnName =
                sabraDataGridView1.Columns[e.ColumnIndex].Name;

            switch (columnName)
            {
                case "btnEdit":

                    EditCompatibility(compatibility);

                    break;

                case "btnDelete":

                    DeleteCompatibility(compatibility);

                    break;
            }
        }

        #endregion

        #region Edit

        private void EditCompatibility(
            CompatibilityRow compatibility)
        {
            if (compatibility == null)
                return;

            var existing = new CarCompatibility
            {
                CompatibilityID = compatibility.CompatibilityID,
                PartID = compatibility.PartID,
                PartName = compatibility.PartName,
                CarMake = compatibility.Brand,
                CarModel = compatibility.Model,
                YearRange = compatibility.YearRange
            };

            using var form = new frmCompatibilityEdit(existing);

            if (form.ShowDialog(this) != DialogResult.OK || !form.Saved)
                return;

            LoadCompatibilities();
            SetupBrandFilter();
            ApplyFilters();
        }

        #endregion


        #region Delete

        private void DeleteCompatibility(
            CompatibilityRow compatibility)
        {
            var result = MessageBox.Show(
                $"هل أنت متأكد من حذف توافق القطعة:\n\n" +
                $"{compatibility.PartName}\n" +
                $"{compatibility.Brand} {compatibility.Model}\n" +
                $"{compatibility.YearRange}",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            var deleteResult = _compatibilityBusiness.Delete(compatibility.CompatibilityID);

            if (!deleteResult.Success)
            {
                MessageBox.Show(deleteResult.Message, "تعذر الحذف",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadCompatibilities();
            SetupBrandFilter();
            ApplyFilters();
        }

        #endregion


        #region Add Compatibility

        /// <summary>زرار الاستيراد من Excel — بيتعمل في الكود جنب زرار الإضافة.</summary>
        private void BuildImportButton()
        {
            if (sbtnAddCompatability?.Parent == null || _btnImport != null)
                return;

            _btnImport = new SabraButton
            {
                Name = "sbtnImportCompatability",
                Text = "استيراد من Excel",
                Size = sbtnAddCompatability.Size,
                Location = new Point(sbtnAddCompatability.Left + sbtnAddCompatability.Width + 15,
                                     sbtnAddCompatability.Top),
                BackColor = Color.FromArgb(51, 65, 85),
                NormalColor = Color.FromArgb(51, 65, 85),
                HoverColor = Color.FromArgb(71, 85, 105),
                BorderColor = Color.FromArgb(71, 85, 105),
                BorderRadius = sbtnAddCompatability.BorderRadius,
                BorderSize = sbtnAddCompatability.BorderSize,
                FlatStyle = FlatStyle.Flat,
                Font = sbtnAddCompatability.Font,
                ForeColor = Color.White,
                IconChar = FontAwesome.Sharp.IconChar.None,
                TabIndex = sbtnAddCompatability.TabIndex + 1
            };

            _btnImport.Click += (_, _) => ImportFromExcel();

            sbtnAddCompatability.Parent.Controls.Add(_btnImport);
        }

        private SabraButton? _btnImport;

        /// <summary>
        /// استيراد توافق من ملف Excel. الأعمدة: اسم القطعة / باركود / شركة السيارة / الموديل / السنوات.
        /// كل صف بيمر على نفس تحقق الإضافة اليدوية.
        /// </summary>
        private void ImportFromExcel()
        {
            var choice = MessageBox.Show(
                "عايز تستورد ملف جاهز، ولا تحمّل قالب فاضي تملا فيه الأعمدة؟\n\n" +
                "الأعمدة: اسم القطعة / باركود / شركة السيارة / الموديل / السنوات",
                "استيراد توافق من Excel",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (choice == DialogResult.Cancel)
                return;

            if (choice == DialogResult.No)
            {
                SaveImportTemplate();
                return;
            }

            using var dialog = new OpenFileDialog
            {
                Title = "اختيار ملف توافق السيارات",
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                Multiselect = false
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            UseWaitCursor = true;

            try
            {
                var result = clsCompatibilityImport.Import(dialog.FileName);

                LoadCompatibilities();
                SetupBrandFilter();
                ApplyFilters();

                MessageBox.Show(
                    result.Summary,
                    "استيراد التوافق",
                    MessageBoxButtons.OK,
                    result.Skipped == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Error(ex, "ucVehicleCompatibility.ImportFromExcel");

                MessageBox.Show(
                    "تعذر استيراد الملف.\n\n" + ex.Message,
                    "خطأ في الاستيراد",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void SaveImportTemplate()
        {
            using var dialog = new SaveFileDialog
            {
                Title = "حفظ قالب استيراد التوافق",
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                FileName = "قالب-توافق-السيارات.xlsx"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                clsCompatibilityImport.SaveTemplate(dialog.FileName);

                MessageBox.Show(
                    "تم حفظ القالب. املا الأعمدة وارجع استورده.",
                    "تم حفظ القالب",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Error(ex, "ucVehicleCompatibility.SaveImportTemplate");

                MessageBox.Show("تعذر حفظ القالب:\n\n" + ex.Message, "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void sbtnAddCompatability_Click(
            object sender,
            EventArgs e)
        {
            using var form = new frmCompatibilityEdit();

            if (form.ShowDialog(this) != DialogResult.OK || !form.Saved)
                return;

            LoadCompatibilities();
            SetupBrandFilter();
            ApplyFilters();
        }

        #endregion


    }

    /// <summary>صف في شاشة التوافق: نفس أعمدة الجريد، جاي من CarCompatibility.</summary>
    public class CompatibilityRow
    {
        public int CompatibilityID { get; set; }

        public int PartID { get; set; }

        public string PartName { get; set; } = string.Empty;

        public string Brand { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public string YearRange { get; set; } = string.Empty;

        /// <summary>عمود «سنوات التشغيل» في الجريد.</summary>
        public string Years => YearRange;
    }
}
