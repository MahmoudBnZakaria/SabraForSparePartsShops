using System;
using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts.Screens
{
    public partial class ucEmployeeSalaryCard : SabraUserControl
    {
        #region Fields

        private string _employeeName;
        private string _employeeRole;

        private decimal _basicSalary;
        private decimal _advances;
        private decimal _netSalary;

        private bool _isPaid;

        #endregion

        #region Data

        /// <summary>رقم الموظف اللي الكارت بيعرضه — الشاشة الأب بتستخدمه في صرف المرتب.</summary>
        public int EmployeeID { get; set; }

        private bool _allowPay = true;

        private Label lblRole;

        /// <summary>الشاشة الأب بتسمع الحدث ده وتصرف المرتب من الداتابيز.</summary>
        public event EventHandler? PayRequested;

        #endregion

        #region Constructor

        public ucEmployeeSalaryCard()
        {
            InitializeComponent();

            // الكارت كان بإحداثيات ثابتة؛ بقى جدول بنسب من التصميم الأصلي.
            clsAutoGrid.Build(this);

            EnsureRoleLabel();
        }

        /// <summary>خانة الدور: ليبل مستقل تحت الاسم بدل ما يتلزق في نفس النص.</summary>
        private void EnsureRoleLabel()
        {
            if (lblRole != null)
                return;

            var host = lblNameOfEmplyeeAndRole?.Parent;

            if (host == null)
                return;

            lblRole = new Label
            {
                Text = string.Empty,
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 24,
                TextAlign = lblNameOfEmplyeeAndRole.TextAlign,
                Font = lblNameOfEmplyeeAndRole.Font,
                ForeColor = lblNameOfEmplyeeAndRole.ForeColor,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };

            host.Controls.Add(lblRole);
            lblRole.BringToFront();
        }

        public ucEmployeeSalaryCard(
            string employeeName,
            string employeeRole,
            decimal basicSalary,
            decimal advances,
            bool isPaid = false)
        {
            InitializeComponent();

            _employeeName = employeeName;
            _employeeRole = employeeRole;

            _basicSalary = basicSalary;
            _advances = advances;

            CalculateNetSalary();

            _isPaid = isPaid;

            UpdateCard();
        }

        #endregion

        #region Properties

        public string EmployeeName
        {
            get => _employeeName;
            set
            {
                _employeeName = value;
                UpdateEmployeeName();
            }
        }

        public string EmployeeRole
        {
            get => _employeeRole;
            set
            {
                _employeeRole = value;
                UpdateEmployeeName();
            }
        }

        public decimal BasicSalary
        {
            get => _basicSalary;
            set
            {
                _basicSalary = value;
                CalculateNetSalary();
                UpdateSalary();
            }
        }

        public decimal Advances
        {
            get => _advances;
            set
            {
                _advances = value;
                CalculateNetSalary();
                UpdateSalary();
            }
        }

        public decimal NetSalary
        {
            get => _netSalary;
        }

        public bool IsPaid
        {
            get => _isPaid;
            set
            {
                _isPaid = value;
                UpdatePaymentStatus();
            }
        }

        /// <summary>
        /// لو بيانات الشهر مش مؤكدة (فشل قراءة المرتبات أو السلف) الشاشة بتقفل زرار الصرف
        /// بدل ما تصرف على أرقام ناقصة.
        /// </summary>
        public bool AllowPay
        {
            get => _allowPay;
            set
            {
                _allowPay = value;
                UpdatePaymentStatus();
            }
        }

        #endregion

        #region Initialization

        private void CalculateNetSalary()
        {
            _netSalary = _basicSalary - _advances;

            if (_netSalary < 0)
                _netSalary = 0;
        }

        private void UpdateCard()
        {
            UpdateEmployeeName();
            UpdateSalary();
            UpdatePaymentStatus();
        }

        #endregion

        #region UI Update

        private void UpdateEmployeeName()
        {
            if (string.IsNullOrWhiteSpace(_employeeName))
                return;

            // الاسم والدور في خليتين منفصلتين في نفس الشبكة، مش نص واحد ملزوق:
            // الاسم الطويل كان بياكل مساحة الدور ويخلي القياس في clsAutoGrid غلط.
            lblNameOfEmplyeeAndRole.Text = _employeeName;

            if (lblRole == null)
                return;

            lblRole.Text = string.IsNullOrWhiteSpace(_employeeRole)
                ? string.Empty
                : _employeeRole;

            lblRole.Visible = !string.IsNullOrWhiteSpace(_employeeRole);
        }

        private void UpdateSalary()
        {
            // المرتبات مبالغ مالية: قرشين زي باقي الشاشات.
            lblBasicSalary.Text = clsFormat.Money(_basicSalary);
            lblAdvances.Text = clsFormat.Money(_advances);
            lblNetSalary.Text = clsFormat.Money(_netSalary);
        }

        private void UpdatePaymentStatus()
        {
            sabraLabel7.Text = _isPaid
                ? "تم الصرف"
                : "صرف";

            if (sbtnPay != null)
                sbtnPay.Enabled = _allowPay && !_isPaid;
        }

        #endregion

        #region Methods

        public void SetEmployee(
            string employeeName,
            string employeeRole,
            decimal basicSalary,
            decimal advances,
            bool isPaid = false)
        {
            _employeeName = employeeName;
            _employeeRole = employeeRole;

            _basicSalary = basicSalary;
            _advances = advances;

            _isPaid = isPaid;

            CalculateNetSalary();
            UpdateCard();
        }

        public void MarkAsPaid()
        {
            _isPaid = true;
            UpdatePaymentStatus();
        }

        public void ResetPayment()
        {
            _isPaid = false;
            UpdatePaymentStatus();
        }

        #endregion

        #region Events

        private void sbtnPay_Click(
            object sender,
            EventArgs e)
        {
            if (_isPaid)
                return;

            // الكارت مبيصرفش بنفسه: بيرفع الحدث والشاشة الأب هي اللي بتصرف من الداتابيز.
            PayRequested?.Invoke(this, EventArgs.Empty);
        }

        #endregion
    }
}