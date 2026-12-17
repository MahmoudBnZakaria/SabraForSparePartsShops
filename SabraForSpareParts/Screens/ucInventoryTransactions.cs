using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Sabra.LogicLayer;

namespace SabraForSpareParts.Screens
{
    public partial class ucInventoryTransactions : SabraUserControl
    {

        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            LoadTransactionsFromDatabase();
            ApplyFilters();
        }

        #region Fields

        private DataTable _transactionsTable;

        // يمنع تشغيل الفلترة أثناء تجهيز الـ Controls
        private bool _isInitializing = true;

        private readonly clsAuditBusiness _auditBusiness = new clsAuditBusiness();

        /// <summary>أقصى مدة بتحمّل افتراضياً لما مفيش تاريخ محدد (بالأيام).</summary>
        private const int DefaultWindowDays = 180;

        #endregion

        #region Constructor

        // شريط الفلاتر المفعّلة (شيبس + مسح الكل)
        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;

        private clsActiveFilters _activeFilters;

        public ucInventoryTransactions()
        {
            InitializeComponent();

            BuildShell();




            // صف الفلاتر في مربعات بدل الإحداثيات المطلقة.
            clsFilterRow.Build(spnlDataGridViewOPtions);

            AttachActiveFilters();

            InitializeScreen();

            // التحميل في حدث Load بعد ما الشاشة ترسم، مش في الـconstructor.
            Load += (_, _) => LoadScreenData();
        }

        /// <summary>
        /// هيدر وفلاتر وجدول بإحداثيات ثابتة؛ بقت حاوية بصفوف وشريط الشيبس صف جواها.
        /// </summary>
        /// <summary>
        /// الشكل المعتمد (زي شاشة المخزون): الهيدر Dock = Top بره الحاوية،
        /// وجوه الحاوية صفوف بس: كروت (Absolute بارتفاع أطول كارت + هوامشه)،
        /// فلاتر (AutoSize)، شيبس (Absolute ٣٤)، وجدول (بياخد الباقي). مفيش صفوف فاضية.
        /// </summary>
        /// <summary>هيكل الشاشة الموحّد (هيدر / كروت / فلاتر / جدول).</summary>
        private void BuildShell()
        {
            _shell = clsScreenShell.Build(this, dgvInventoryTransactions);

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

            Control[] rows = { spnlDataGridViewOPtions, null, dgvInventoryTransactions };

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

        #endregion

        #region Initialization

        private void InitializeScreen()
        {
            try
            {
                _isInitializing = true;

                SetupDataGridView();

                SetupFilters();

                ConfigureEvents();

                _isInitializing = false;
            }
            catch (Exception ex)
            {
                _isInitializing = false;

                clsScreenLoader.ShowBanner(this, ex, LoadScreenData);
            }
        }

        private bool _dataLoaded;

        /// <summary>
        /// سجل الحركة بيتحمّل في حدث Load بعد ما الشاشة ترسم، مش في الـconstructor.
        /// </summary>
        private async void LoadScreenData()
        {
            if (_dataLoaded)
                return;

            _dataLoaded = true;

            await clsScreenLoader.RunAsync(
                this,
                async () =>
                {
                    await Task.Yield();

                    LoadTransactionsFromDatabase();

                    ApplyFilters();
                },
                "جارٍ تحميل سجل الحركة...",
                "ucInventoryTransactions.LoadScreenData",
                retry: () =>
                {
                    _dataLoaded = false;
                    LoadScreenData();
                });
        }

        #endregion

        #region Load From Database

        /// <summary>
        /// بيحمّل سجل حركة المخزون من الداتابيز (sp_AuditLog_GetAll).
        /// لو المستخدم محدد تاريخ، بيجيب حركات اليوم ده بس؛ وإلا بيجيب آخر 6 شهور.
        /// الفلترة بالاسم/نوع الحركة/المستخدم بتتعمل على البيانات المحمّلة.
        /// </summary>
        private void LoadTransactionsFromDatabase()
        {
            _transactionsTable = CreateEmptyTable();

            DateTime? from = null;
            DateTime? to = null;

            if (sabraDateTimePicker1 != null && sabraDateTimePicker1.Checked)
            {
                from = sabraDateTimePicker1.Value.Date;
                to = from.Value.AddDays(1);
            }
            else
            {
                from = DateTime.Today.AddDays(-DefaultWindowDays);
            }

            var result = _auditBusiness.GetAll(from: from, to: to);

            if (!result.Success)
            {
                MessageBox.Show(
                    "تعذر تحميل سجل حركة المخزون.\n\n" + result.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            foreach (var log in result.Data ?? new List<Sabra.DataLayer.Models.AuditLog>())
            {
                _transactionsTable.Rows.Add(
                    log.ActionDate,
                    log.PartName ?? string.Empty,
                    log.MovementType ?? string.Empty,
                    log.QuantityChange,
                    $"#{log.LogID}",
                    log.Username ?? string.Empty,
                    log.Remarks ?? string.Empty);
            }
        }

        private static DataTable CreateEmptyTable()
        {
            var table = new DataTable();

            table.Columns.Add("DateTime", typeof(DateTime));
            table.Columns.Add("PartName", typeof(string));
            table.Columns.Add("MovementType", typeof(string));
            table.Columns.Add("Change", typeof(int));
            table.Columns.Add("Reference", typeof(string));
            table.Columns.Add("User", typeof(string));
            table.Columns.Add("Note", typeof(string));

            return table;
        }

        #endregion


        #region DataGridView

        private void SetupDataGridView()
        {
            dgvInventoryTransactions.AutoGenerateColumns =
                false;

            dgvInventoryTransactions.Columns.Clear();

            AddDateTimeColumn();

            AddTextColumn(
                "colPartName",
                "القطعة",
                "PartName",
                20);

            AddTextColumn(
                "colMovementType",
                "نوع الحركة",
                "MovementType",
                12);

            AddTextColumn(
                "colChange",
                "التغيير",
                "Change",
                10);

            AddTextColumn(
                "colReference",
                "المرجع",
                "Reference",
                12);

            AddTextColumn(
                "colUser",
                "المستخدم",
                "User",
                10);

            AddTextColumn(
                "colNote",
                "ملاحظة",
                "Note",
                18);

            ConfigureGridAppearance();

            dgvInventoryTransactions.CellFormatting -=
                dgvInventoryTransactions_CellFormatting;

            dgvInventoryTransactions.CellFormatting +=
                dgvInventoryTransactions_CellFormatting;

            // *** BUGFIX: الجدول كان بيتفلتر من غير ما يتربط بأي DataSource خالص،
            // فكانت الشاشة بتفضل فاضية مهما اتغيّرت الفلاتر. ***
            dgvInventoryTransactions.DataSource =
                _transactionsTable.DefaultView;
        }

        private void AddDateTimeColumn()
        {
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn
                {
                    Name = "colDateTime",
                    HeaderText = "التاريخ والوقت",
                    DataPropertyName = "DateTime",
                    FillWeight = 18
                };

            column.DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "dd/MM/yyyy HH:mm",
                    Alignment =
                        DataGridViewContentAlignment.MiddleCenter
                };

            dgvInventoryTransactions.Columns.Add(
                column);
        }

        private void AddTextColumn(
            string name,
            string headerText,
            string dataPropertyName,
            float fillWeight)
        {
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn
                {
                    Name = name,
                    HeaderText = headerText,
                    DataPropertyName = dataPropertyName,
                    FillWeight = fillWeight
                };

            dgvInventoryTransactions.Columns.Add(
                column);
        }

        private void ConfigureGridAppearance()
        {
            dgvInventoryTransactions.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvInventoryTransactions.AllowUserToAddRows =
                false;

            dgvInventoryTransactions.AllowUserToDeleteRows =
                false;

            dgvInventoryTransactions.AllowUserToResizeRows =
                false;

            dgvInventoryTransactions.ReadOnly =
                true;

            dgvInventoryTransactions.MultiSelect =
                false;

            dgvInventoryTransactions.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvInventoryTransactions.RowHeadersVisible =
                false;

            dgvInventoryTransactions.AutoGenerateColumns =
                false;
        }

        #endregion

        #region Filters

        private void SetupFilters()
        {
            SetupUsersFilter();

            SetupMovementFilter();

            SetupDateFilter();
        }

        private void SetupUsersFilter()
        {
            smbxAllUsers.Items.Clear();

            smbxAllUsers.Items.Add(
                "كل المستخدمين");

            IEnumerable<string> users =
                _transactionsTable
                .AsEnumerable()
                .Select(row =>
                    row.Field<string>("User"))
                .Where(user =>
                    !string.IsNullOrWhiteSpace(user))
                .Distinct()
                .OrderBy(user => user);

            foreach (string user in users)
            {
                smbxAllUsers.Items.Add(user);
            }

            smbxAllUsers.SelectedIndex = 0;
        }

        private void SetupMovementFilter()
        {
            cstbxMovements.Items.Clear();

            cstbxMovements.Items.Add(
                "كل الحركات");

            IEnumerable<string> movements =
                _transactionsTable
                .AsEnumerable()
                .Select(row =>
                    row.Field<string>("MovementType"))
                .Where(movement =>
                    !string.IsNullOrWhiteSpace(movement))
                .Distinct()
                .OrderBy(movement => movement);

            foreach (string movement in movements)
            {
                cstbxMovements.Items.Add(
                    movement);
            }

            cstbxMovements.SelectedIndex = 0;
        }

        private void SetupDateFilter()
        {
            // *** BUGFIX: SabraDateTimePicker بقى فيها Checked / ShowCheckBox فعليًا،
            // فبقى ممكن نفعّل فلتر التاريخ الاختياري زي الـ DateTimePicker الأصلي. ***
            sabraDateTimePicker1.ShowCheckBox = true;
            sabraDateTimePicker1.Checked = false;
            sabraDateTimePicker1.Value = DateTime.Today;
        }

        #endregion

        #region Events

        private void ConfigureEvents()
        {
            smbxAllUsers.SelectedIndexChanged -=
                smbxAllUsers_SelectedIndexChanged;

            smbxAllUsers.SelectedIndexChanged +=
                smbxAllUsers_SelectedIndexChanged;

            cstbxMovements.SelectedIndexChanged -=
                cstbxMovements_SelectedIndexChanged;

            cstbxMovements.SelectedIndexChanged +=
                cstbxMovements_SelectedIndexChanged;

            sabraDateTimePicker1.ValueChanged -=
                sabraDateTimePicker1_ValueChanged;

            sabraDateTimePicker1.ValueChanged +=
                sabraDateTimePicker1_ValueChanged;

            stxbxPartName.TextChanged -=
                stxbxPartName_TextChanged;

            stxbxPartName.TextChanged +=
                stxbxPartName_TextChanged;
        }

        #endregion

        #region Filtering

        private void ApplyFilters()
        {
            if (_isInitializing || _transactionsTable == null)
            {
                return;
            }

            List<string> filters = new List<string>();

            // 1. فلتر اسم القطعة
            string partName = stxbxPartName.Text.Trim();
            if (!string.IsNullOrWhiteSpace(partName))
            {
                filters.Add(
                    $"[PartName] LIKE '%{EscapeForRowFilter(partName)}%'");
            }

            // 2. فلتر نوع الحركة
            string movement = cstbxMovements.SelectedItem?.ToString();
            if (!string.IsNullOrWhiteSpace(movement) && movement != "كل الحركات")
            {
                filters.Add(
                    $"[MovementType] = '{EscapeForRowFilter(movement)}'");
            }

            // 3. فلتر المستخدم
            string user = smbxAllUsers.SelectedItem?.ToString();
            if (!string.IsNullOrWhiteSpace(user) && user != "كل المستخدمين")
            {
                filters.Add(
                    $"[User] = '{EscapeForRowFilter(user)}'");
            }

            // تجميع الشروط وتطبيقها على الـ DefaultView
            string finalFilter = string.Join(" AND ", filters);

            try
            {
                _transactionsTable.DefaultView.RowFilter = finalFilter;
            }
            catch (Exception ex)
            {
                // حماية من أي خطأ غير متوقع في صياغة الفلتر بدل ما الشاشة تقفل فجأة
                MessageBox.Show(
                    $"تعذر تطبيق الفلتر:\n{ex.Message}",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            _activeFilters?.Refresh();
        }

        /// <summary>
        /// شريط الفلاتر المفعّلة: اسم القطعة، نوع الحركة، المستخدم، والتاريخ لما يتفعّل.
        /// </summary>
        private void AttachActiveFilters()
        {
            if (_activeFilters != null || dgvInventoryTransactions == null)
                return;

            Panel strip = clsActiveFilters.CreateStrip();

            // الشريط بياخد صف في الحاوية بدل إحداثيات فوق الجدول.
            strip.Dock = DockStyle.Fill;
            strip.Margin = clsMetrics.Row;

            if (_rootLayout != null)
                clsTableLayoutSafe.Place(_rootLayout, strip, 0, 0);

            _activeFilters = clsActiveFilters
                .Attach(strip, ApplyFilters)
                .Add("القطعة",
                    () => stxbxPartName.Text.Trim(),
                    () => stxbxPartName.Clear())
                .Add("نوع الحركة",
                    () => cstbxMovements.SelectedIndex > 0 && cstbxMovements.Text != "كل الحركات"
                        ? cstbxMovements.Text
                        : string.Empty,
                    () => cstbxMovements.SelectedIndex = 0)
                .Add("المستخدم",
                    () => smbxAllUsers.SelectedIndex > 0 && smbxAllUsers.Text != "كل المستخدمين"
                        ? smbxAllUsers.Text
                        : string.Empty,
                    () => smbxAllUsers.SelectedIndex = 0)
                .Add("التاريخ",
                    () => sabraDateTimePicker1.Checked
                        ? sabraDateTimePicker1.Value.ToString("yyyy-MM-dd")
                        : string.Empty,
                    () => sabraDateTimePicker1.Checked = false);
        }

        /// <summary>
        /// يهرّب علامة التنصيص المفردة عشان تبقى آمنة داخل RowFilter.
        /// </summary>
        private static string EscapeForRowFilter(string value)
        {
            return value?.Replace("'", "''") ?? string.Empty;
        }

        #endregion

        #region Reset Filters

        private void ResetFilters()
        {
            _isInitializing = true;

            try
            {
                stxbxPartName.Clear();

                if (smbxAllUsers.Items.Count > 0)
                    smbxAllUsers.SelectedIndex = 0;

                if (cstbxMovements.Items.Count > 0)
                    cstbxMovements.SelectedIndex = 0;

                sabraDateTimePicker1.Checked = false;
                sabraDateTimePicker1.Value = DateTime.Today;
            }
            finally
            {
                _isInitializing = false;
            }

            ReloadForDateFilter();
        }

        #endregion

        #region Grid Formatting

        private void dgvInventoryTransactions_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                e.Value == null)
            {
                return;
            }

            string columnName =
                dgvInventoryTransactions
                .Columns[e.ColumnIndex]
                .Name;

            if (columnName == "colChange")
            {
                FormatChangeCell(e);
            }

            if (columnName ==
                "colMovementType")
            {
                FormatMovementCell(e);
            }
        }

        private void FormatChangeCell(
            DataGridViewCellFormattingEventArgs e)
        {
            if (!int.TryParse(
                    e.Value.ToString(),
                    out int change))
            {
                return;
            }

            e.Value =
                change > 0
                    ? $"+{change}"
                    : change.ToString();

            e.CellStyle.Font =
                new Font(
                    dgvInventoryTransactions.Font,
                    FontStyle.Bold);

            e.CellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
        }

        private void FormatMovementCell(
            DataGridViewCellFormattingEventArgs e)
        {
            string movement =
                e.Value.ToString();

            switch (movement)
            {
                case "بيع":
                    e.CellStyle.ForeColor =
                        clsTheme.DangerDeep;
                    break;

                case "شراء":
                    e.CellStyle.ForeColor =
                        Color.ForestGreen;
                    break;

                case "مرتجع":
                    e.CellStyle.ForeColor =
                        Color.DarkOrange;
                    break;

                case "تعديل":
                    e.CellStyle.ForeColor =
                        clsTheme.AccentRoyal;
                    break;
            }

            e.CellStyle.Font =
                new Font(
                    dgvInventoryTransactions.Font,
                    FontStyle.Bold);
        }

        #endregion

        #region Control Events

        private void smbxAllUsers_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ApplyFilters();
        }

        private void sabraDateTimePicker1_ValueChanged(
            object sender,
            EventArgs e)
        {
            if (_isInitializing)
                return;

            // التاريخ بيغيّر نطاق التحميل نفسه، مش مجرد فلتر على المعروض.
            ReloadForDateFilter();
        }

        private void ReloadForDateFilter()
        {
            _isInitializing = true;

            try
            {
                LoadTransactionsFromDatabase();

                dgvInventoryTransactions.DataSource = _transactionsTable.DefaultView;

                SetupUsersFilter();
                SetupMovementFilter();
            }
            finally
            {
                _isInitializing = false;
            }

            ApplyFilters();
        }

        private void cstbxMovements_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ApplyFilters();
        }

        private void stxbxPartName_TextChanged(
            object sender,
            EventArgs e)
        {
            ApplyFilters();
        }

        private void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            ApplyFilters();
        }

        private void scbtnRestFilters_Click(
            object sender,
            EventArgs e)
        {
            ResetFilters();
        }

        #endregion

        #region Print

        private void sbtnPrint_Click(
            object sender,
            EventArgs e)
        {
            clsGlobalClass.PrintDataGridView(
                dgvInventoryTransactions,
                "سجل حركة المخزون");
        }

        #endregion

        #region Export Excel

        private void sbtnExportAsExcel_Click(
            object sender,
            EventArgs e)
        {
            clsGlobalClass.ExportDataGridViewToExcel(
                dgvInventoryTransactions,
                "Inventory_Movement_Log",
                "سجل حركة المخزون");
        }

        #endregion
    }
}