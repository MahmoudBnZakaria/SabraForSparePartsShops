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

        private bool _filterRowBuilt;

        private readonly List<CompatibilityRow> _allCompatibilities = new();
        private readonly BindingSource _bindingSource = new();

        private readonly clsCompatibilityBusiness _compatibilityBusiness = new clsCompatibilityBusiness();

        // شريط الفلاتر المفعّلة (شيبس + مسح الكل)
        private clsActiveFilters _activeFilters;

        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;


        public ucVehicleCompatibility()
        {
            InitializeComponent();

            BuildFilterRow();

            BuildShell();

            AttachActiveFilters();

            Load += ucVehicleCompatibility_Load;
        }

        /// <summary>
        /// صف الفلاتر كان مرسوم بإحداثيات مطلقة، فكان بيطلع خطوط رفيعة فاضية.
        /// هنا بنعيد بناءه في مربعات بارتفاع صف ثابت، عشان يفضل مقروء على أي حجم شاشة.
        /// </summary>
        /// <summary>
        /// الشاشة كانت هيدر وفلاتر وجدول بإحداثيات ثابتة، فبينهم فراغات ثابتة والجدول مش بياخد المساحة. بقت حاوية واحدة بصفوف.
        /// </summary>
        /// <summary>
        /// الشكل المعتمد (زي شاشة المخزون): الهيدر Dock = Top بره الحاوية،
        /// وجوه الحاوية صفوف بس: كروت (Absolute بارتفاع أطول كارت + هوامشه)،
        /// فلاتر (AutoSize)، شيبس (Absolute ٣٤)، وجدول (بياخد الباقي). مفيش صفوف فاضية.
        /// </summary>
        /// <summary>هيكل الشاشة الموحّد (هيدر / كروت / فلاتر / جدول).</summary>
        private void BuildShell()
        {
            _shell = clsScreenShell.Build(this, sabraDataGridView1);

            // لو الباني المشترك ما قدرش يبني (شكل شاشة غير متوقع)، بنرجع
            // للهيكل القديم بدل ما الشاشة تفضل بإحداثيات المصمم.
            if (_shell != null)
                _rootLayout = _shell.ChipsHost;
            else
                BuildRootLayout();
        }

        private clsScreenShell _shell;

        private void BuildRootLayout()
        {
            if (_rootLayout != null)
                return;

            // الهيدر بره الحاوية، زي شاشة المخزون.
            Controls.Remove(sabraPanel1);
            sabraPanel1.Dock = DockStyle.Top;
            sabraPanel1.Margin = new Padding(0);

            _rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0),
                Padding = clsMetrics.Screen,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            // فلاتر: ارتفاعها على قد محتواها.
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // شريط الفلاتر المفعّلة.
            _rootLayout.RowStyles.Add(new RowStyle(
                SizeType.Absolute,
                clsMetrics.ChipRowHeight));

            // الجدول: بياخد الباقي كله.
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // ترتيب الإضافة مهم: الهيدر لازم يبقى أول كنترول في الشاشة
            // عشان يترص فوق والحاوية تاخد الباقي.
            Controls.Add(_rootLayout);
            Controls.Add(sabraPanel1);
            sabraPanel1.BringToFront();

            Control[] rows = { spnlDataGridViewOPtions, null, sabraDataGridView1 };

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

        private void BuildFilterRow()
        {
            if (spnlDataGridViewOPtions == null || _filterRowBuilt)
                return;

            _filterRowBuilt = true;

            var row = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.Yes,
                BackColor = Color.Transparent,
                ColumnCount = 7,
                RowCount = 1,
                Padding = new Padding(16, 16, 16, 16),
                Margin = Padding.Empty
            };

            row.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));

            // من اليمين للشمال: بحث بالسيارة | الماركة | الموديل | السنة | بحث بالقطعة | القطعة | بحث
            int[] widths = { 13, 16, 18, 12, 13, 18, 10 };

            foreach (int percent in widths)
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, percent));

            spnlDataGridViewOPtions.Controls.Clear();

            AddFilterCell(row, sabraLabel1, 0);
            AddFilterCell(row, scbxBrand, 1);
            AddFilterCell(row, stxbxModel, 2);
            AddFilterCell(row, stxbYear, 3);
            AddFilterCell(row, sabraLabel2, 4);
            AddFilterCell(row, stxbPartInfo, 5);
            AddFilterCell(row, btnSearch, 6);

            spnlDataGridViewOPtions.Controls.Add(row);
        }

        private static void AddFilterCell(TableLayoutPanel row, Control control, int column)
        {
            if (control == null)
                return;

            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(4, 0, 4, 0);

            clsTableLayoutSafe.Place(row, control, column, 0);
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
            // الفلترة بتمشي على القائمة المحمّلة مرة واحدة وبتوقف عند أول شرط مش مطابق،
            // بدل سلسلة Where بتكوّن قايمة جديدة مع كل شرط (ده كان بيخلي كل سنة أو حرف
            // يعيد إنتاج القائمة كلها).
            var filtered = new List<CompatibilityRow>();

            string partFilter = stxbPartInfo?.Text?.Trim() ?? string.Empty;
            string brandFilter = scbxBrand?.SelectedItem?.ToString() ?? string.Empty;
            string modelFilter = stxbxModel?.Text?.Trim() ?? string.Empty;

            bool filterBrand = !string.IsNullOrWhiteSpace(brandFilter) && brandFilter != "كل الشركات";

            int? yearFilter = int.TryParse(stxbYear?.Text?.Trim(), out int parsedYear)
                ? parsedYear
                : (int?)null;

            foreach (var row in _allCompatibilities)
            {
                if (partFilter.Length > 0 &&
                    (row.PartName == null || row.PartName.IndexOf(partFilter, StringComparison.OrdinalIgnoreCase) < 0))
                    continue;

                if (filterBrand &&
                    (row.Brand == null || !row.Brand.Equals(brandFilter, StringComparison.OrdinalIgnoreCase)))
                    continue;

                if (modelFilter.Length > 0 &&
                    (row.Model == null || row.Model.IndexOf(modelFilter, StringComparison.OrdinalIgnoreCase) < 0))
                    continue;

                if (yearFilter.HasValue && !MatchesYear(row, yearFilter.Value))
                    continue;

                filtered.Add(row);
            }

            _bindingSource.DataSource = filtered;

            _activeFilters?.Refresh();
        }

        /// <summary>
        /// شريط الفلاتر المفعّلة: الشركة، الموديل، السنة، والقطعة.
        /// </summary>
        private void AttachActiveFilters()
        {
            if (_activeFilters != null || sabraDataGridView1 == null)
                return;

            Panel strip = clsActiveFilters.CreateStrip();

            strip.Dock = DockStyle.Fill;
            strip.Margin = clsMetrics.Row;

            if (_rootLayout != null)
                clsTableLayoutSafe.Place(_rootLayout, strip, 0, 1);

            _activeFilters = clsActiveFilters
                .Attach(strip, ApplyFilters)
                .Add("الشركة",
                    () => scbxBrand.SelectedIndex > 0 && scbxBrand.Text != "كل الشركات"
                        ? scbxBrand.Text
                        : string.Empty,
                    () => scbxBrand.SelectedIndex = 0)
                .Add("الموديل",
                    () => stxbxModel.Text.Trim(),
                    () => stxbxModel.Clear())
                .Add("السنة",
                    () => stxbYear.Text.Trim(),
                    () => stxbYear.Clear())
                .Add("القطعة",
                    () => stxbPartInfo.Text.Trim(),
                    () => stxbPartInfo.Clear());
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
                BackColor = clsTheme.SlateMid,
                NormalColor = clsTheme.SlateMid,
                HoverColor = clsTheme.SlateSoft,
                BorderColor = clsTheme.SlateSoft,
                BorderRadius = sbtnAddCompatability.BorderRadius,
                BorderSize = sbtnAddCompatability.BorderSize,
                FlatStyle = FlatStyle.Flat,
                Font = sbtnAddCompatability.Font,
                ForeColor = clsTheme.Surface,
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
                MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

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
                // خطوة معاينة قبل أي كتابة: المستخدم بيشوف الصفوف المرفوضة وسببها،
                // وبعدها بس بيضيف الصفوف السليمة في معاملة واحدة.
                var preview = clsCompatibilityImport.Preview(dialog.FileName);

                if (preview.ValidRows.Count == 0)
                {
                    MessageBox.Show(
                        "مفيش صف سليم في الملف، فما اتضافش حاجة." + Environment.NewLine + Environment.NewLine +
                        preview.Describe(),
                        "استيراد التوافق",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                var confirm = SabraDialogs.Confirm(
                    "استيراد التوافق",
                    preview.Describe() + Environment.NewLine + Environment.NewLine +
                    "أضيف الصفوف السليمة بس؟");

                if (!confirm)
                    return;

                var result = clsCompatibilityImport.Apply(preview);

                LoadCompatibilities();
                SetupBrandFilter();
                ApplyFilters();

                SabraToast.Success(this, result.Summary);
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

                SabraToast.Success(this, "تم حفظ القالب. املا الأعمدة وارجع استورده.");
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
