using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Sabra.DataLayer.Models;
using Sabra.LogicLayer;

namespace SabraForSpareParts.Screens
{
    public partial class ucSalaries : SabraUserControl
    {

        private readonly List<EmployeeSalary> _employees =
            new List<EmployeeSalary>();

        private readonly clsEmployeeBusiness _employeeBusiness = new clsEmployeeBusiness();
        private readonly clsPayrollBusiness _payrollBusiness = new clsPayrollBusiness();
        private readonly clsAdvanceBusiness _advanceBusiness = new clsAdvanceBusiness();

        /// <summary>الشهر المعروض بصيغة yyyy-MM.</summary>
        private string _monthYear = string.Empty;

        // حالة الشهر مش مؤكدة إلا لما كل قراءة تنجح. قبل كده كان أي فشل بيتحول
        // لقواميس فاضية، فالكروت تعرض سلفة صفر أو موظف «مش مدفوع» رغم إن النتيجة مجهولة،
        // والصرف من واجهة بالشكل ده مخاطرة.
        private bool _employeesLoaded;
        private bool _advancesLoaded;
        private bool _payrollLoaded;

        private readonly List<string> _loadErrors = new List<string>();

        /// <summary>الشهر مؤكد بس لو الموظفين والسلف والمرتبات قريت كلها بنجاح.</summary>
        private bool MonthDataConfirmed =>
            _employeesLoaded && _advancesLoaded && _payrollLoaded;

        // حاوية صفوف الشاشة.
        private TableLayoutPanel _rootLayout;

        public ucSalaries()
        {
            InitializeComponent();

            // كروت الأرقام: الرقم والتعليق كانوا فوق بعض في كل كارت.
            clsCardLayout.StackPair(pnlUnpaidInvoices, lblTotalSalaries, lblUnpaidInvoicesDisc);
            clsCardLayout.StackPair(sabraPanel2, lblNumberOfEmployees, sabraLabel1);
            clsCardLayout.StackPair(pnlLowStock, lblTotalAdvances, lblLowStockPartsDisc);
            clsCardLayout.StackPair(pnlNetProfit, sabraLabel2, lblNetPaid);
            clsCardLayout.StackPair(sabraPanel1, slblTitleOfTopPanel, lblMonthAndYear);

            BuildBodyLayout();

            Load += ucSalaries_Load;
        }

        /// <summary>
        /// المرتبات كانت: هيدر دوك، صف كروت عند ١٥٩، وحاوية كروت الموظفين عند
        /// ٣٣٨ بارتفاع ثابت — فبينهم فراغات ثابتة وتحتهم مساحة ميتة.
        /// بقت حاوية واحدة: هيدر، صف الكروت، وحاوية الكروت بتاخد الباقي.
        /// </summary>

        /// <summary>
        /// المرتبات: هيدر + كروت الإجماليات + كروت الموظفين في جسم بيسكرول.
        /// </summary>
        private void BuildBodyLayout()
        {
            if (_rootLayout != null)
                return;

            Control header = clsScreenShell.HeaderFromScreen(this);

            Control cards = clsScreenShell.BuildCards(this);

            FlowLayoutPanel body = sabraFlowLayoutPanelContainerOfCards;

            if (body != null)
            {
                body.Dock = DockStyle.Fill;
                body.Margin = new Padding(0);
                body.AutoScroll = true;
                body.WrapContents = true;
                body.FlowDirection = FlowDirection.RightToLeft;
            }

            // جدول الكروت القديم بيتشال من الشجرة بعد ما كروته اتحوّلت.
            if (tableLayoutPanel1 != null)
                tableLayoutPanel1.Parent?.Controls.Remove(tableLayoutPanel1);

            Control filters = clsScreenShell.BuildFilters(this, header, body, cards);

            clsScreenRows rows = clsScreenRows.Build(this)
                .AddRow(header, 0, clsScreenHeader.Height, clsScreenHeader.Height);

            if (cards != null)
                rows = rows.Cards(cards);

            if (filters != null)
                rows = rows.Filters(filters);

            _rootLayout = rows.Grid(body).Apply();

            // أي كنترول قديم لسه على الشاشة بيتشال من العرض.
            clsScreenShell.ParkAll(this, _rootLayout);
        }

        private void BuildRootLayout()
        {
            if (_rootLayout != null)
                return;

            _rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0),
                Padding = clsMetrics.Screen,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, clsScreenHeader.Height + clsMetrics.RowGap));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Min(Math.Max(60, tableLayoutPanel1.Height), 200) + clsMetrics.RowGap));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Controls.Add(_rootLayout);
            _rootLayout.BringToFront();

            Control[] rows = { clsFormShell.HeaderControl(this, sabraPanel1), tableLayoutPanel1, sabraFlowLayoutPanelContainerOfCards };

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

        #region Load

        private void ucSalaries_Load(object sender, EventArgs e)
        {
            LoadSalaries();
        }

        private void LoadSalaries()
        {
            LoadSalariesFromDatabase();
            LoadSummary();
            LoadEmployeeCards();
        }

        #endregion

        #region Load From Database

        /// <summary>
        /// بيبني كشف المرتبات من الداتابيز: الموظفين النشطين، سلفهم المستحقة،
        /// والمرتبات المصروفة الشهر ده.
        /// </summary>
        private void LoadSalariesFromDatabase()
        {
            _monthYear = _payrollBusiness.CurrentMonthYear();
            _employees.Clear();

            _employeesLoaded = false;
            _advancesLoaded = false;
            _payrollLoaded = false;
            _loadErrors.Clear();

            var employeesResult = _employeeBusiness.GetAll(activeOnly: true);

            if (employeesResult == null || !employeesResult.Success)
            {
                _loadErrors.Add("الموظفين: " + (employeesResult?.Message ?? "تعذر التحميل"));

                return;
            }

            _employeesLoaded = true;

            // سلف مستحقة: الموافَق عليها ولسه ما اتسددتش
            var advancesByEmployee = new Dictionary<int, decimal>();
            var advancesResult = _advanceBusiness.GetAll();

            if (advancesResult != null && advancesResult.Success)
            {
                _advancesLoaded = true;

                foreach (var advance in advancesResult.Data ?? new List<Advance>())
                {
                    if (advance.StatusName != clsSystemNames.AdvApproved)
                        continue;

                    advancesByEmployee.TryGetValue(advance.EmployeeID, out var current);
                    advancesByEmployee[advance.EmployeeID] = current + advance.Amount;
                }
            }
            else
            {
                _loadErrors.Add("السلف: " + (advancesResult?.Message ?? "تعذر التحميل"));
            }

            // المرتبات المصروفة الشهر ده
            var paidEmployeeIds = new HashSet<int>();
            var payrollResult = _payrollBusiness.GetAll(_monthYear);

            if (payrollResult != null && payrollResult.Success)
            {
                _payrollLoaded = true;

                foreach (var payroll in payrollResult.Data ?? new List<Payroll>())
                    paidEmployeeIds.Add(payroll.EmployeeID);
            }
            else
            {
                _loadErrors.Add("المرتبات المصروفة: " + (payrollResult?.Message ?? "تعذر التحميل"));
            }

            foreach (var employee in employeesResult.Data ?? new List<Employee>())
            {
                advancesByEmployee.TryGetValue(employee.EmployeeID, out var advances);

                _employees.Add(new EmployeeSalary
                {
                    Id = employee.EmployeeID,
                    Name = employee.FullName ?? string.Empty,
                    Role = employee.PositionName ?? string.Empty,
                    BasicSalary = employee.BasicSalary,
                    Advances = advances,
                    IsPaid = paidEmployeeIds.Contains(employee.EmployeeID)
                });
            }
        }

        #endregion


        #region Summary

        private void LoadSummary()
        {
            if (!_employeesLoaded)
            {
                // مفيش كشف موثوق خالص: منعرضش أصفار كأن الموظفين مش موجودين.
                lblTotalSalaries.Text = "غير متاح";
                lblTotalAdvances.Text = "غير متاح";
                lblNetPaid.Text = "غير متاح";
                lblNumberOfEmployees.Text = "-";
            }
            else
            {
                decimal totalSalaries = _employees.Sum(x => x.BasicSalary);

                lblTotalSalaries.Text = $"{totalSalaries:N0} ج";
                lblNumberOfEmployees.Text = _employees.Count.ToString();

                // السلف: مش معروف إجماليها لو قراءتها فشلت، فمش بنكتب صفر.
                lblTotalAdvances.Text = _advancesLoaded
                    ? $"{_employees.Sum(x => x.Advances):N0} ج"
                    : "غير متاح";

                // المدفوع: مش معروف مين اتصرف له لو قراءة المرتبات فشلت.
                lblNetPaid.Text = _payrollLoaded
                    ? $"{_employees.Where(x => x.IsPaid).Sum(x => x.NetSalary):N0} ج"
                    : "غير متاح";
            }

            lblMonthAndYear.Text = DateTime.TryParse(_monthYear + "-01", out var monthDate)
                ? monthDate.ToString("MMMM yyyy")
                : DateTime.Today.ToString("MMMM yyyy");

            if (!MonthDataConfirmed && _loadErrors.Count > 0)
            {
                // رسالة واحدة بكل اللي فشل، بدل ما الصرف يتعمل على بيانات ناقصة.
                MessageBox.Show(
                    "بيانات الشهر مش مكتملة، فالصرف متوقف لحد ما التحميل ينجح:\n\n"
                    + string.Join("\n", _loadErrors),
                    "بيانات غير مؤكدة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region Employee Cards

        private void LoadEmployeeCards()
        {
            sabraFlowLayoutPanelContainerOfCards.SuspendLayout();

            // الكروت القديمة بتتشال وتتعمل Dispose، وإلا كل تحديث كان بيسيب كروت معلّقة.
            foreach (Control old in sabraFlowLayoutPanelContainerOfCards.Controls.Cast<Control>().ToList())
            {
                sabraFlowLayoutPanelContainerOfCards.Controls.Remove(old);
                old.Dispose();
            }

            // يفضل التأكد من هذه الخصائص (يمكنك ضبطها من واجهة التصميم أيضاً)
            sabraFlowLayoutPanelContainerOfCards.AutoScroll = true;
            sabraFlowLayoutPanelContainerOfCards.WrapContents = true;
            sabraFlowLayoutPanelContainerOfCards.FlowDirection = FlowDirection.RightToLeft; // لضمان الرص من اليمين لليسار عشان العربي

            foreach (EmployeeSalary employee in _employees)
            {
                ucEmployeeSalaryCard card = new ucEmployeeSalaryCard(
                    employee.Name,
                    employee.Role,
                    employee.BasicSalary,
                    employee.Advances,
                    employee.IsPaid
                );

                card.Name = $"salaryCard_{employee.Id}";

                card.EmployeeID = employee.Id;

                // هامش أصغر بيكسب مساحة في العرض الضيق، وبيفضل متساوي حوالين الكارت.
                card.Margin = new Padding(10);

                card.AllowPay = MonthDataConfirmed;

                card.PayRequested += (_, _) => PaySalary(employee.Id);


                sabraFlowLayoutPanelContainerOfCards.Controls.Add(card);
            }

            sabraFlowLayoutPanelContainerOfCards.ResumeLayout();
        }

        #endregion

        #region Pay Salary

        /// <summary>
        /// صرف مرتب موظف من الخزنة.
        /// بيسأل الأول: يخصم السلف المستحقة من المرتب ولا لأ. لو خصم، السلف بتتقفل
        /// (مسددة) بعد نجاح الصرف، فمش هتتخصم تاني الشهر الجاي.
        /// </summary>
        private void PaySalary(int employeeID)
        {
            if (!MonthDataConfirmed)
            {
                MessageBox.Show(
                    "بيانات الشهر مش مكتملة، فمينفعش يتصرف مرتب لحد ما التحميل ينجح.",
                    "بيانات غير مؤكدة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var row = _employees.FirstOrDefault(x => x.Id == employeeID);

            if (row == null)
                return;

            if (row.IsPaid)
            {
                SabraToast.Success(this, $"مرتب {row.Name} لشهر {_monthYear} اتصرف قبل كده.");
                return;
            }

            decimal deductions = 0m;

            if (row.Advances > 0)
            {
                var answer = MessageBox.Show(
                    $"مرتب {row.Name}\n\n" +
                    $"الأساسي: {row.BasicSalary:N2} ج\n" +
                    $"سلف مستحقة: {row.Advances:N2} ج\n\n" +
                    "عايز تخصم السلف المستحقة من المرتب؟\n" +
                    "لو خصمت، السلف هتتقفل كمسددة.\n" +
                    "لو مش عايز، المرتب هيتصرف كامل والسلف تفضل مستحقة.",
                    "صرف المرتب",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (answer == DialogResult.Cancel)
                    return;

                if (answer == DialogResult.Yes)
                    deductions = row.Advances;
            }
            else
            {
                var confirm = SabraDialogs.Confirm("صرف المرتب", $"صرف مرتب {row.Name} لشهر {_monthYear}؟\n\nالصافي: {row.BasicSalary:N2} ج");

                if (!confirm)
                    return;
            }

            // طريقة الدفع: نقدي هي الافتراضية، والمستخدم يقدر يختار غيرها
            int paymentMethodID = ChoosePaymentMethod();

            if (paymentMethodID <= 0)
                return;

            var payroll = new Payroll
            {
                EmployeeID = employeeID,
                EmployeeName = row.Name,
                AmountPaid = row.BasicSalary,
                Deductions = deductions,
                Bonuses = 0m,
                MonthYear = _monthYear,
                PaymentDate = DateTime.Today
            };

            var result = _payrollBusiness.ProcessSalary(payroll, paymentMethodID);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "تعذر صرف المرتب",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (deductions > 0)
                SettleAdvances(employeeID);

            LoadSalaries();

            SabraToast.Success(this, result.Message);
        }

        /// <summary>بيقفل السلف الموافق عليها للموظف كمسددة بعد خصمها من المرتب.</summary>
        private void SettleAdvances(int employeeID)
        {
            var advances = _advanceBusiness.GetAll(employeeID: employeeID);

            if (!advances.Success || advances.Data == null)
                return;

            foreach (var advance in advances.Data.Where(a => a.StatusName == clsSystemNames.AdvApproved))
            {
                var settle = _advanceBusiness.MarkSettled(advance.AdvanceID);

                if (!settle.Success)
                {
                    MessageBox.Show(
                        $"المرتب اتصرف، لكن سلفة رقم {advance.AdvanceID} ماتقفلتش: {settle.Message}\n" +
                        "اقفلها من شاشة السلف.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }

        /// <summary>اختيار طريقة الدفع من القائمة المرجعية. بيرجع 0 لو المستخدم لغى.</summary>
        private int ChoosePaymentMethod()
        {
            var methods = clsLookupCache.PaymentMethods;

            if (methods == null || methods.Count == 0)
            {
                MessageBox.Show(clsSystemNames.NoPaymentMethods, "طرق الدفع",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 0;
            }

            if (methods.Count == 1)
                return methods[0].PaymentMethodID;

            var cash = methods.FirstOrDefault(m => m.MethodName == clsSystemNames.MethodCash);

            var chosen = SabraDialogs.PickFromList(
                "طريقة الدفع",
                "هيتصرف المرتب إزاي؟",
                methods.Select(m => m.MethodName));

            if (string.IsNullOrWhiteSpace(chosen))
                return 0;

            var match = methods.FirstOrDefault(m => m.MethodName == chosen);

            return match?.PaymentMethodID ?? cash?.PaymentMethodID ?? 0;
        }

        #endregion


        #region Refresh

        public void RefreshSalaries()
        {
            LoadSalaries();
        }

        #endregion

        private void sbtnExportAsExcel_Click(object sender, EventArgs e)
        {
            using DataGridView dgv = CreateSalaryReportGrid();

            var tables = new List<PrintableTable>
    {
        new PrintableTable(dgv, "رواتب الموظفين")
    };

            clsGlobalClass.ExportToExcel(
                tables,
                "كشف رواتب الموظفين",
                $"عدد الموظفين: {_employees.Count} | إجمالي الرواتب: {_employees.Sum(x => x.BasicSalary):N0} ج | إجمالي السلف: {_employees.Sum(x => x.Advances):N0} ج"
            );
        }

        private DataGridView CreateSalaryReportGrid()
        {
            DataGridView dgv = new DataGridView();

            dgv.Columns.Add("Name", "الموظف");
            dgv.Columns.Add("Role", "الوظيفة");
            dgv.Columns.Add("BasicSalary", "الراتب الأساسي");
            dgv.Columns.Add("Advances", "السلف");
            dgv.Columns.Add("NetSalary", "الصافي");
            dgv.Columns.Add("Status", "الحالة");

            foreach (EmployeeSalary employee in _employees)
            {
                dgv.Rows.Add(
                    employee.Name,
                    employee.Role,
                    $"{employee.BasicSalary:N0} ج",
                    $"{employee.Advances:N0} ج",
                    $"{employee.NetSalary:N0} ج",
                    employee.IsPaid ? "مدفوع" : "غير مدفوع"
                );
            }

            return dgv;
        }

    }

    #region Employee Salary Model

    public class EmployeeSalary
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Role { get; set; }

        public decimal BasicSalary { get; set; }

        public decimal Advances { get; set; }

        public bool IsPaid { get; set; }

        public decimal NetSalary
        {
            get
            {
                decimal net =
                    BasicSalary - Advances;

                return net < 0 ? 0 : net;
            }
        }
    }

    #endregion
}