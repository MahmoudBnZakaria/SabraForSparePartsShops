using Sabra.DataLayer.Models;
using Sabra.LogicLayer;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts.Screens
{
    public partial class ucEmployees : SabraUserControl
    {

        /// <summary>
        /// بيتنادى كل مرة الشاشة ترجع تظهر للمستخدم (بعد أول فتحة)،
        /// عشان البيانات ماتفضلش قديمة من أول ما اتفتحت الشاشة.
        /// </summary>
        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;

        public override void OnScreenActivated()
        {
            LoadEmployees();
        }

        #region Fields

        private readonly clsEmployeeBusiness _employeeBusiness =
            new clsEmployeeBusiness();

        private List<Employee> _employees =
            new List<Employee>();

        private List<EmployeePosition> _positions =
            new List<EmployeePosition>();

        #endregion


        #region Constructor

        public ucEmployees()
        {
            InitializeComponent();

            BuildShell();

            InitializePage();

            // البيانات بتتجاب في حدث Load بعد ما الشاشة ترسم، مش في الـconstructor،
            // عشان الشاشة تفتح فوراً وأي فشل اتصال يبقى بانر جوه الشاشة.
            Load += (_, _) => LoadScreenData();
        }

        #endregion


        #region Initialize

        private void InitializePage()
        {
            SetupGrid();
        }

        private bool _dataLoaded;

        private async void LoadScreenData()
        {
            if (_dataLoaded)
                return;

            _dataLoaded = true;

            await clsScreenLoader.RunAsync(
                this,
                async () =>
                {
                    // نسيب الشاشة ترسم الأول
                    await Task.Yield();

                    LoadPositions();

                    LoadEmployees();
                },
                "جارٍ تحميل الموظفين...",
                "ucEmployees.LoadScreenData",
                retry: () =>
                {
                    _dataLoaded = false;
                    LoadScreenData();
                });
        }

        #endregion


        #region Grid Setup

        private void SetupGrid()
        {
            dgvEmployee.AutoGenerateColumns = false;

            dgvEmployee.RightToLeft = RightToLeft.Yes;

            dgvEmployee.AllowUserToAddRows = false;
            dgvEmployee.AllowUserToDeleteRows = false;
            dgvEmployee.AllowUserToResizeRows = false;

            dgvEmployee.ReadOnly = true;

            dgvEmployee.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvEmployee.MultiSelect = false;

            dgvEmployee.RowHeadersVisible = false;

            dgvEmployee.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            dgvEmployee.ColumnHeadersDefaultCellStyle.Font =
                clsTheme.Font(10F, FontStyle.Bold);

            dgvEmployee.DefaultCellStyle.Font =
                clsTheme.Font(9F);

            dgvEmployee.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvEmployee.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvEmployee.RowTemplate.Height = 45;

            dgvEmployee.CellContentClick -=
                dgvEmployee_CellContentClick;

            dgvEmployee.CellContentClick +=
                dgvEmployee_CellContentClick;

            CreateGridColumns();
        }


        private void CreateGridColumns()
        {
            if (dgvEmployee.Columns.Count > 0)
                return;


            var nameColumn = new DataGridViewTextBoxColumn
            {
                Name = "colName",
                HeaderText = "الاسم",
                DataPropertyName = "FullName",
                AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill
            };


            var jobColumn = new DataGridViewTextBoxColumn
            {
                Name = "colJobTitle",
                HeaderText = "الوظيفة",
                Width = 150
            };


            var hireDateColumn = new DataGridViewTextBoxColumn
            {
                Name = "colHireDate",
                HeaderText = "تاريخ التعيين",
                Width = 140
            };


            var salaryColumn = new DataGridViewTextBoxColumn
            {
                Name = "colSalary",
                HeaderText = "الراتب",
                Width = 130
            };


            var PhoneNumberColumn = new DataGridViewTextBoxColumn
            {
                Name = "colPhoneNumber",
                HeaderText = "رقم التليفون",
                Width = 160
            };


            var statusColumn = new DataGridViewTextBoxColumn
            {
                Name = "colStatus",
                HeaderText = "الحالة",
                Width = 120
            };


            var editColumn = new DataGridViewButtonColumn
            {
                Name = "colEdit",
                HeaderText = "الإجراءات",
                Text = "تعديل",
                UseColumnTextForButtonValue = true,
                Width = 100
            };


            var statusActionColumn = new DataGridViewButtonColumn
            {
                Name = "colDelete",
                HeaderText = "",
                UseColumnTextForButtonValue = false,
                Width = 100
            };


            dgvEmployee.Columns.Add(nameColumn);
            dgvEmployee.Columns.Add(jobColumn);
            dgvEmployee.Columns.Add(hireDateColumn);
            dgvEmployee.Columns.Add(salaryColumn);
            dgvEmployee.Columns.Add(PhoneNumberColumn);
            dgvEmployee.Columns.Add(statusColumn);
            dgvEmployee.Columns.Add(editColumn);
            dgvEmployee.Columns.Add(statusActionColumn);
        }

        #endregion


        #region Load Positions

        /// <summary>
        /// الشاشة كانت هيدر فوق وجدول بإحداثيات ثابتة، فبينهم فراغ ثابت والجدول مش بياخد المساحة. بقت حاوية واحدة بصفين.
        /// </summary>
        /// <summary>هيكل الشاشة الموحّد (هيدر / كروت / فلاتر / جدول).</summary>
        private void BuildShell()
        {
            _shell = clsScreenShell.Build(this, dgvEmployee);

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

            _rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = clsMetrics.Screen,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Min(Math.Max(60, sabraPanel1.Height), 200) + clsMetrics.RowGap));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Controls.Add(_rootLayout);
            _rootLayout.BringToFront();

            Control[] rows = { sabraPanel1, dgvEmployee };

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

        private void LoadPositions()
        {
            var result =
                _employeeBusiness.GetPositions();

            if (!result.Success)
            {
                MessageBox.Show(
                    result.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            _positions =
                result.Data ?? new List<EmployeePosition>();

            BuildPositionLookup();
        }


        /// <summary>
        /// قاموس أسماء الوظائف — البحث الخطي في القائمة لكل موظف كان بيكلف
        /// O(n×m) مع كل تحميل، فالشاشة بتتقّل كل ما الموظفين يزيدوا.
        /// </summary>
        private Dictionary<int, string> _positionNamesById =
            new Dictionary<int, string>();

        private void BuildPositionLookup()
        {
            _positionNamesById = _positions
                .GroupBy(p => p.PositionID)
                .ToDictionary(g => g.Key, g => g.First().PositionName);
        }

        private string GetPositionName(int positionID)
        {
            return _positionNamesById.TryGetValue(positionID, out var name)
                ? name
                : "غير محدد";
        }

        #endregion


        #region Load Employees

        private void LoadEmployees()
        {
            clsBusy.Begin(this);

            try
            {
                LoadEmployeesCore();
            }
            finally
            {
                clsBusy.End(this);
            }
        }

        private void LoadEmployeesCore()
        {
            var result =
                _employeeBusiness.GetAll(false);

            if (!result.Success)
            {
                MessageBox.Show(
                    result.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            _employees =
                result.Data ?? new List<Employee>();

            // تعليق الرسم أثناء بناء الصفوف: بدل ما الجدول يعيد الرسم لكل صف.
            dgvEmployee.SuspendLayout();

            try
            {
            dgvEmployee.Rows.Clear();

            foreach (var employee in _employees)
            {
                int rowIndex =
                    dgvEmployee.Rows.Add(
                        employee.FullName,
                        GetPositionName(employee.PositionID),
                        employee.HireDate.ToString(clsFormat.DatePattern),
                        $"{employee.BasicSalary:N0} ج",
                        employee.PhoneNumber,
                        employee.IsActive
                            ? "نشط"
                            : "غير نشط",
                        "تعديل",
                        employee.IsActive
                            ? "إيقاف"
                            : "تفعيل"
                    );

                dgvEmployee.Rows[rowIndex].Tag =
                    employee;

                ApplyStatusStyle(
                    dgvEmployee.Rows[rowIndex],
                    employee.IsActive);

                ApplyActionButtonStyle(
                    dgvEmployee.Rows[rowIndex],
                    employee.IsActive);
            }
            }
            finally
            {
                dgvEmployee.ResumeLayout();
            }

            UpdateEmployeeCount();
        }


        private void UpdateEmployeeCount()
        {
            lblNumberOfEmployees.Text =
                $" عدد الموظفين : {_employees.Count:N0} ";
        }

        #endregion


        #region Status Style

        private void ApplyStatusStyle(
            DataGridViewRow row,
            bool isActive)
        {
            row.Cells["colStatus"]
                .Style.ForeColor =
                isActive
                    ? clsTheme.Success
                    : clsTheme.DangerBright;

            row.Cells["colStatus"]
                .Style.Font =
                clsTheme.Font(9F, FontStyle.Bold);
        }


        private void ApplyActionButtonStyle(
            DataGridViewRow row,
            bool isActive)
        {
            row.Cells["colDelete"]
                .Value =
                isActive
                    ? "إيقاف"
                    : "تفعيل";
        }

        #endregion


        #region Add Employee

        private void sbtnAddEmployee_Click(
            object sender,
            EventArgs e)
        {
            frmAddEmployee form = new frmAddEmployee();
            form.ShowDialog();

            if (form.DialogResult ==
                DialogResult.OK)
            {
                LoadEmployees();
            }
        }
        #endregion


        #region Edit / Status

        private void dgvEmployee_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.RowIndex >=
                dgvEmployee.Rows.Count)
                return;


            var row =
                dgvEmployee.Rows[e.RowIndex];


            if (row.Tag is not Employee employee)
                return;


            string columnName =
                dgvEmployee
                    .Columns[e.ColumnIndex]
                    .Name;


            if (columnName == "colEdit")
            {
                EditEmployee(employee);
            }
            else if (columnName == "colDelete")
            {
                ChangeEmployeeStatus(employee);
            }
        }


        private void EditEmployee(
            Employee employee)
        {
            frmEditEmployeeData form = new frmEditEmployeeData(employee);
            form.ShowDialog(this);
            if (form.DialogResult ==
                DialogResult.OK)
            {
                LoadEmployees();
            }
        }

        #endregion


        #region Activate / Deactivate

        private void ChangeEmployeeStatus(
            Employee employee)
        {
            string message =
                employee.IsActive
                    ? $"هل أنت متأكد من إيقاف الموظف:\n\n{employee.FullName}؟"
                    : $"هل تريد تفعيل الموظف:\n\n{employee.FullName}؟";


            var confirmation =
                SabraDialogs.Confirm("تأكيد", message);


            if (!confirmation)
                return;


            OperationResult result;


            if (employee.IsActive)
            {
                result =
                    _employeeBusiness
                        .DeactivateEmployee(
                            employee.EmployeeID);
            }
            else
            {
                result =
                    _employeeBusiness
                        .ActivateEmployee(
                            employee.EmployeeID);
            }


            if (!result.Success)
            {
                MessageBox.Show(
                    result.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }


            SabraToast.Success(this, result.Message);


            LoadEmployees();
        }

        #endregion


        #region Helpers

        private Label CreateLabel(
            string text)
        {
            return new Label
            {
                Text = text,

                AutoSize = true,

                Font =
                    clsTheme.Font(10F, FontStyle.Bold),

                ForeColor =
                    Color.FromArgb(
                        55,
                        65,
                        81)
            };
        }


        private TextBox CreateTextBox()
        {
            return new TextBox
            {
                Font =
                    clsTheme.Font(10F),

                Height = 35,

                BorderStyle =
                    BorderStyle.FixedSingle
            };
        }

        #endregion


        #region Cards

        private void lblNumberOfEmployees_Click(
            object sender,
            EventArgs e)
        {
            MessageBox.Show($"عدد الموظفين الحالي:\n\n{_employees.Count:N0}", "بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion


        #region Print

        private void sbtnPrint_Click(
            object sender,
            EventArgs e)
        {
            if (dgvEmployee.Rows.Count == 0)
            {
                MessageBox.Show(
                    "مفيش بيانات للطباعة.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            clsGlobalClass.PrintDataGridView(
                dgvEmployee,
                "Employees Report");
        }

        #endregion


        #region Excel

        private void sbtnExportAsExcel_Click(
            object sender,
            EventArgs e)
        {
            if (dgvEmployee.Rows.Count == 0)
            {
                MessageBox.Show(
                    "مفيش بيانات للتصدير.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            clsGlobalClass
                .ExportDataGridViewToExcel(
                    dgvEmployee,
                    "Employees",
                    "Employees");
        }

        #endregion
    }
}