using Sabra.DataLayer;
using Sabra.DataLayer.Models;
using Sabra.LogicLayer;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SabraForSpareParts.Screens
{
    public partial class ucActivityLog : SabraUserControl
    {
        // مصدر ربط واحد: من غير ما نعمل DataSource = null كل مرة (ده كان بيلغي التحديد
        // وبيعيد بناء الجدول بالكامل مع كل بحث).
        private readonly BindingSource _bindingSource = new BindingSource();


        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        public override void OnScreenActivated()
        {
            ApplyFilters();
        }


        private const string AllUsersLabel = "كل المستخدمين";
        private const string AllOperationsLabel = "كل العمليات";

        // =========================================================
        // Fields
        // =========================================================

        private readonly clsAuditBusiness _auditBusiness = new clsAuditBusiness();

        private List<AuditLog> _filteredLogs = new List<AuditLog>();

        // شريط الفلاتر المفعّلة (شيبس + مسح الكل)
        private clsActiveFilters _activeFilters;

        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;


        // =========================================================
        // Constructor
        // =========================================================

        public ucActivityLog()
        {
            InitializeComponent();

            // صف الفلاتر في مربعات بدل الإحداثيات المطلقة.
            clsFilterRow.Build(spnlDataGridViewOPtions);

            if (clsFilterRow.LastBuiltHeight > 0)
                spnlDataGridViewOPtions.Height = clsFilterRow.LastBuiltHeight;

            // العنوان والتعليق كانوا فوق بعض في نفس المكان.
            clsCardLayout.StackPair(sabraPanel1, slblTitleOfTopPanel, label);

            BuildShell();

            AttachActiveFilters();
        }

        // =========================================================
        // Load
        // =========================================================

        /// <summary>
        /// الشاشة كانت بإحداثيات ثابتة (هيدر ١١١، فلاتر عند ١٤٤، جدول عند ٢٨٧)
        /// فبينها فراغات ثابتة وسكرول زيادة. بقت حاوية واحدة بصفوف.
        /// </summary>
        /// <summary>
        /// الشكل المعتمد (زي شاشة المخزون): الهيدر Dock = Top بره الحاوية،
        /// وجوه الحاوية صفوف بس: كروت (Absolute بارتفاع أطول كارت + هوامشه)،
        /// فلاتر (AutoSize)، شيبس (Absolute ٣٤)، وجدول (بياخد الباقي). مفيش صفوف فاضية.
        /// </summary>
        /// <summary>هيكل الشاشة الموحّد (هيدر / كروت / فلاتر / جدول).</summary>
        private void BuildShell()
        {
            _shell = clsScreenShell.Build(this, dgvLogActivity);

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

            Control[] rows = { spnlDataGridViewOPtions, null, dgvLogActivity };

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

        private void ucActivityLog_Load(object sender, EventArgs e)
        {
            try
            {
                InitializeActivityLog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تحميل سجل الأنشطة:\n\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // Initialize
        // =========================================================

        private void InitializeActivityLog()
        {
            ConfigurePage();

            ConfigureGrid();

            ConfigureFilters();

            ApplyFilters();
        }

        // =========================================================
        // Page Configuration
        // =========================================================

        private void ConfigurePage()
        {
            RightToLeft = RightToLeft.Yes;
            BackColor = clsTheme.Surface;
        }


        private sealed class LookupItem
        {
            public int Id { get; }
            public string Name { get; }

            public LookupItem(int id, string name)
            {
                Id = id;
                Name = name;
            }

            public override string ToString() => Name;
        }


        private void ConfigureFilters()
        {
            var usersResult = _auditBusiness.GetUsers();

            cstbxUsers.Items.Clear();
            cstbxUsers.Items.Add(AllUsersLabel);

            if (usersResult.Success && usersResult.Data != null)
            {
                foreach (var user in usersResult.Data
                    .OrderBy(u => u.Username))
                {
                    cstbxUsers.Items.Add(new LookupItem(user.UserID, user.Username));
                }
            }

            cstbxUsers.SelectedIndex = 0;

            var movTypesResult = _auditBusiness.GetMovementTypes();

            cmbxAllTransations.Items.Clear();
            cmbxAllTransations.Items.Add(AllOperationsLabel);

            if (movTypesResult.Success && movTypesResult.Data != null)
            {
                foreach (var movType in movTypesResult.Data
                    .OrderBy(m => m.TypeName))
                {
                    cmbxAllTransations.Items.Add(new LookupItem(movType.MovementTypeID, movType.TypeName));
                }
            }

            cmbxAllTransations.SelectedIndex = 0;

            sabraDateTimePickerFrom.Value = DateTime.Today.AddDays(-30);
            sabraDateTimePickerTo.Value = DateTime.Today;
        }

        private void ConfigureGrid()
        {
            dgvLogActivity.SuspendLayout();

            dgvLogActivity.AutoGenerateColumns = false;

            dgvLogActivity.Columns.Clear();

            dgvLogActivity.RightToLeft = RightToLeft.Yes;

            dgvLogActivity.AllowUserToAddRows = false;
            dgvLogActivity.AllowUserToDeleteRows = false;
            dgvLogActivity.AllowUserToResizeRows = false;

            dgvLogActivity.ReadOnly = true;

            dgvLogActivity.MultiSelect = false;
            dgvLogActivity.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvLogActivity.RowHeadersVisible = false;

            dgvLogActivity.BackgroundColor = clsTheme.Surface;
            dgvLogActivity.BorderStyle = BorderStyle.None;

            dgvLogActivity.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvLogActivity.GridColor =
                Color.FromArgb(235, 238, 242);

            dgvLogActivity.EnableHeadersVisualStyles = false;

            dgvLogActivity.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(245, 247, 250);

            dgvLogActivity.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(45, 55, 72);

            dgvLogActivity.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvLogActivity.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvLogActivity.ColumnHeadersHeight = 42;

            dgvLogActivity.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dgvLogActivity.DefaultCellStyle.ForeColor =
                Color.FromArgb(45, 55, 72);

            dgvLogActivity.DefaultCellStyle.BackColor =
                clsTheme.Surface;

            dgvLogActivity.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(235, 242, 255);

            dgvLogActivity.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 40, 55);

            dgvLogActivity.DefaultCellStyle.Padding =
                new Padding(8, 5, 8, 5);

            dgvLogActivity.RowTemplate.Height = 45;

            // التاريخ والوقت
            dgvLogActivity.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "ActionDate",
                    HeaderText = "التاريخ والوقت",
                    DataPropertyName = "ActionDate",
                    Width = 140,
                    MinimumWidth = 120,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Alignment = DataGridViewContentAlignment.MiddleCenter,
                        Format = "dd/MM/yyyy HH:mm"
                    }
                });

            // المستخدم
            dgvLogActivity.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Username",
                    HeaderText = "المستخدم",
                    DataPropertyName = "Username",
                    Width = 130,
                    MinimumWidth = 100,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    }
                });

            // نوع الحركة
            dgvLogActivity.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "MovementType",
                    HeaderText = "نوع الحركة",
                    DataPropertyName = "MovementType",
                    Width = 130,
                    MinimumWidth = 110,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    }
                });

            // الصنف
            dgvLogActivity.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "PartName",
                    HeaderText = "الصنف",
                    DataPropertyName = "PartName",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    MinimumWidth = 200,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                });

            // التغيير بالكمية
            dgvLogActivity.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "QuantityChange",
                    HeaderText = "التغيير بالكمية",
                    DataPropertyName = "QuantityChange",
                    Width = 120,
                    MinimumWidth = 100,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    }
                });

            // ملاحظات
            dgvLogActivity.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Remarks",
                    HeaderText = "ملاحظات",
                    DataPropertyName = "Remarks",
                    Width = 220,
                    MinimumWidth = 150,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                });

            dgvLogActivity.CellFormatting +=
                dgvLogActivity_CellFormatting;

            dgvLogActivity.ResumeLayout();
        }

        // =========================================================
        // Bind Grid Data
        // =========================================================

        /// <summary>
        /// أقصى عدد صفوف بيترسم مرة واحدة. الفترة الواسعة كانت بترسم كل النتائج
        /// مرة واحدة على الواجهة، فالصفحة كانت بتتجمّد.
        /// </summary>
        private const int MaxRowsToRender = 2000;

        /// <summary>رقم آخر طلب بحث — أي نتيجة من طلب أقدم بتتجاهل.</summary>
        private int _loadGeneration;

        private void EnsureGridBinding()
        {
            if (dgvLogActivity != null && dgvLogActivity.DataSource != _bindingSource)
                dgvLogActivity.DataSource = _bindingSource;
        }

        private void BindGrid(IEnumerable<AuditLog> logs)
        {
            EnsureGridBinding();

            var rows = logs as IList<AuditLog> ?? logs.ToList();

            bool trimmed = rows.Count > MaxRowsToRender;

            _bindingSource.DataSource = trimmed
                ? rows.Take(MaxRowsToRender).ToList()
                : rows.ToList();

            _bindingSource.ResetBindings(false);

            UpdateResultsCount();

            if (trimmed)
            {
                // تنبيه واضح إن المعروض جزء من النتائج، بدل ما يبان كأنه الكل.
                SabraToast.Warning(this,
                    $"النتائج أكتر من {MaxRowsToRender:N0} صف، بيتم عرض الأول بس. ضيّق الفترة لعرض الباقي.");
            }
        }

        // =========================================================
        // Search
        // =========================================================

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private async void ApplyFilters()
        {
            try
            {
                DateTime fromDate =
                    sabraDateTimePickerFrom.Value.Date;

                // نهاية غير شاملة: أول لحظة من اليوم اللي بعد آخر يوم مطلوب.
                DateTime toDate =
                    sabraDateTimePickerTo.Value.Date.AddDays(1);

                if (fromDate > toDate)
                {
                    MessageBox.Show(
                        "تاريخ البداية يجب أن يكون قبل تاريخ النهاية.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                int? selectedUserID = (cstbxUsers.SelectedItem as LookupItem)?.Id;
                int? selectedMovementTypeID = (cmbxAllTransations.SelectedItem as LookupItem)?.Id;

                // الطلب بيروح لخيط خلفي، ورقمه بيميّزه: لو المستخدم غيّر الفلتر
                // قبل ما يرد، النتيجة القديمة بتترمي بدل ما ترسم فوق الجديدة.
                int generation = ++_loadGeneration;

                clsBusy.Begin(this);

                OperationResult<List<AuditLog>> result;

                try
                {
                    result = await Task.Run(() => _auditBusiness.GetAll(
                        partID: null,
                        movementTypeID: selectedMovementTypeID,
                        from: fromDate,
                        to: toDate,
                        userID: selectedUserID));
                }
                finally
                {
                    clsBusy.End(this);
                }

                if (generation != _loadGeneration || IsDisposed)
                    return;

                if (result == null || !result.Success)
                {
                    MessageBox.Show(
                        result?.Message ?? "تعذر تحميل سجل النشاط.",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                _filteredLogs = (result.Data ?? new List<AuditLog>())
                    .OrderByDescending(x => x.ActionDate)
                    .ThenByDescending(x => x.LogID)
                    .ToList();

                BindGrid(_filteredLogs);

                _activeFilters?.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء البحث:\n\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// شريط فوق الجدول بيعرض فلتر المستخدم وفلتر نوع الحركة لما يكونوا شغالين،
        /// وكل واحد بيتشال لوحده من غير ما المستخدم يفتح القايمة تاني.
        /// </summary>
        private void AttachActiveFilters()
        {
            if (_activeFilters != null || dgvLogActivity == null)
                return;

            Panel strip = clsActiveFilters.CreateStrip();

            // الشريط بياخد صف في الحاوية بدل ما يتحط بإحداثيات فوق الجدول.
            if (_rootLayout != null)
            {
                strip.Dock = DockStyle.Fill;
                strip.Margin = clsMetrics.Row;

                clsTableLayoutSafe.Place(_rootLayout, strip, 0, 1);
            }

            _activeFilters = clsActiveFilters
                .Attach(strip, ApplyFilters)
                .Add("المستخدم",
                    () => cstbxUsers.SelectedItem is LookupItem user ? user.Name : string.Empty,
                    () => cstbxUsers.SelectedIndex = 0)
                .Add("نوع الحركة",
                    () => cmbxAllTransations.SelectedItem is LookupItem movement ? movement.Name : string.Empty,
                    () => cmbxAllTransations.SelectedIndex = 0);
        }

        // =========================================================
        // User Filter
        // =========================================================

        private void cstbxUsers_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            // بيطبّق الفلتر تلقائياً أول ما يتغيّر.
            // لو عايزه يطبّق بس بعد الضغط على "بحث"، امسح السطر اللي جاي.

            ApplyFilters();
        }

        // =========================================================
        // Operation Filter
        // =========================================================

        private void cmbxAllTransations_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ApplyFilters();
        }



        // =========================================================
        // Reset Filters
        // =========================================================

        private void scbtnRestFilters_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                if (cstbxUsers.Items.Count > 0)
                    cstbxUsers.SelectedIndex = 0;

                if (cmbxAllTransations.Items.Count > 0)
                    cmbxAllTransations.SelectedIndex = 0;

                sabraDateTimePickerFrom.Value = DateTime.Today.AddDays(-30);
                sabraDateTimePickerTo.Value = DateTime.Today;

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء إعادة ضبط الفلاتر:\n\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // Results Count
        // =========================================================

        private void UpdateResultsCount()
        {
            // لو الشاشة فيها Label لعدد النتائج، حدّث نصه هنا. مثال:
            // lblResultsCount.Text = $"عدد العمليات: {_filteredLogs.Count}";

            if (dgvLogActivity.Parent != null)
            {
                dgvLogActivity.Parent.PerformLayout();
            }
        }

        // =========================================================
        // Grid Formatting
        // =========================================================

        private void dgvLogActivity_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0)
                return;

            string columnName = dgvLogActivity.Columns[e.ColumnIndex].Name;

            // تلوين عمود "نوع الحركة" حسب نوعها
            if (columnName == "MovementType")
            {
                string movementType =
                    dgvLogActivity.Rows[e.RowIndex]
                    .Cells["MovementType"]
                    .Value?.ToString();

                if (string.IsNullOrWhiteSpace(movementType))
                    return;

                if (movementType.Contains("بيع"))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(35, 130, 80);
                    e.CellStyle.Font = new Font(dgvLogActivity.Font, FontStyle.Bold);
                }
                else if (movementType.Contains("شراء"))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(39, 125, 161);
                    e.CellStyle.Font = new Font(dgvLogActivity.Font, FontStyle.Bold);
                }
                else if (movementType.Contains("مرتجع"))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(190, 50, 50);
                    e.CellStyle.Font = new Font(dgvLogActivity.Font, FontStyle.Bold);
                }
                else if (movementType.Contains("تعديل"))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(100, 80, 170);
                    e.CellStyle.Font = new Font(dgvLogActivity.Font, FontStyle.Bold);
                }
            }

            // تلوين عمود "التغيير بالكمية": أخضر للزيادة، أحمر للنقصان
            else if (columnName == "QuantityChange" && e.Value != null)
            {
                if (int.TryParse(e.Value.ToString(), out int qtyChange))
                {
                    e.Value = qtyChange > 0 ? "+" + qtyChange : qtyChange.ToString();
                    e.FormattingApplied = true;

                    e.CellStyle.ForeColor = qtyChange >= 0
                        ? Color.FromArgb(35, 130, 80)
                        : Color.FromArgb(190, 50, 50);

                    e.CellStyle.Font = new Font(dgvLogActivity.Font, FontStyle.Bold);
                }
            }
        }

        // =========================================================
        // View Details
        // =========================================================

        private void dgvLogActivity_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvLogActivity.Rows.Count == 0)
                return;

            DataGridViewRow row =
                dgvLogActivity.Rows[e.RowIndex];

            string dateTime =
                row.Cells["ActionDate"].Value?.ToString();

            string user =
                row.Cells["Username"].Value?.ToString();

            string operation =
                row.Cells["MovementType"].Value?.ToString();

            string part =
                row.Cells["PartName"].Value?.ToString();

            string quantityChange =
                row.Cells["QuantityChange"].Value?.ToString();

            string remarks =
                row.Cells["Remarks"].Value?.ToString();

            string message =
                "التاريخ والوقت: " + dateTime +
                "\n\nالمستخدم: " + user +
                "\n\nنوع الحركة: " + operation +
                "\n\nالصنف: " + part +
                "\n\nالتغيير بالكمية: " + quantityChange +
                "\n\nملاحظات: " + (string.IsNullOrWhiteSpace(remarks) ? "—" : remarks);

            SabraToast.Success(this, message);
        }

        // =========================================================
        // Export Excel
        // =========================================================

        private void sbtnExportAsExcel_Click(
            object sender,
            EventArgs e)
        {
            clsGlobalClass.ExportDataGridViewToExcel(
                dgvLogActivity, "", "سجل الأنشطة");
        }

        private void sbtnPrint_Click(
            object sender,
            EventArgs e)
        {
            clsGlobalClass.PrintDataGridView(dgvLogActivity, "سجل الأنشطة");
        }
    }
}