using Sabra.LogicLayer;
using System;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    public partial class ucTopBar : SabraUserControl
    {
        public string UserName { get; private set; } = "User";
        public string ProgramName { get; private set; } = "صبره لقطع غيار السيارات";


        public event EventHandler InventoryAlertsClicked;
        public event EventHandler NewInvoiceClicked;
        public event EventHandler AddNewPartClicked;
        public event EventHandler UserAvatarClicked;

        /// <summary>
        /// أيقونة المستخدم نفسها — قائمة الإعدادات/تسجيل الخروج بتتفتح تحتها،
        /// مش تحت الشريط كله.
        /// </summary>
        public Control UserAvatarControl => fwPbxUserAvatar;

        public ucTopBar()
        {
            InitializeComponent();

            BuildLayout();

            WireToolTips();

            ConfigureTopBar();
        }

        /// <summary>
        /// الشريط العلوي كله تخطيط مش إحداثيات: جدول صف واحد بسبع خانات،
        /// أول خانة على اليمين عنوان البرنامج، بعدها مساحة مرنة، وبعدها
        /// أزرار الإجراءات وصورة المستخدم واسمه على الشمال.
        /// كل كنترول Dock = Fill والمسافات من Margin، فالشريط بيتمدد
        /// ويتقلص مع النافذة من غير تراكب.
        /// </summary>
        /// <summary>
        /// أزرار الهيدر أيقونات بس، فمن غير تولتيب المستخدم مش عارف وظيفتها.
        /// </summary>
        private void WireToolTips()
        {
            var tip = new ToolTip();

            tip.SetToolTip(AddNewPart, "إضافة قطعة جديدة");
            tip.SetToolTip(btnNewInvoice, "فاتورة بيع جديدة");
            tip.SetToolTip(btnInverntoryAlerts, "تنبيهات المخزون");
            tip.SetToolTip(fwPbxUserAvatar, "حساب المستخدم");
        }

        private void BuildLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 7,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(8, 4, 8, 4),
                BackColor = Color.Transparent
            };

            // العنوان بياكل المساحة المرنة بدل عرض ثابت ٣٠٠، فمش هيزنق الأزرار على الزووم.
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F)); // عنوان البرنامج
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0F));    // مساحة مرنة (اتشالت)
            // الأزرار والأيقونة بمقاسها الطبيعي (AutoSize) بدل عرض ثابت.
            root.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));       // إضافة قطعة
            root.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));       // فاتورة جديدة
            root.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));       // تنبيهات المخزون
            root.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));       // صورة المستخدم
            root.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));       // اسم المستخدم

            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var ordered = new Control[]
            {
                lblProgramName,
                null,               // الخانة المرنة
                AddNewPart,
                btnNewInvoice,
                btnInverntoryAlerts,
                fwPbxUserAvatar,
                slblUsername
            };

            // نفك الكنترولز من الشريط ونرجع نحطها في الجدول
            Controls.Clear();

            for (int column = 0; column < ordered.Length; column++)
            {
                Control control = ordered[column];

                if (control == null)
                    continue;

                control.Anchor = AnchorStyles.None;
                control.Dock = DockStyle.Fill;
                control.Margin = new Padding(4, 2, 4, 2);

                clsTableLayoutSafe.Place(root, control, column, 0);
            }

            Controls.Add(root);
        }


        private void ConfigureTopBar()
        {
            ConfigureControlsBehavior();
            ConfigureTabOrder();
            SetBarData();
        }


        // Set Cursor to Hand for interactive controls and enable TabStop for them
        private void ConfigureControlsBehavior()
        {
            var interactiveControls = new Control[]
            {
                btnInverntoryAlerts,
                btnNewInvoice,
                AddNewPart,
                fwPbxUserAvatar
            };

            foreach (var ctrl in interactiveControls)
            {
                if (ctrl != null)
                {
                    ctrl.Cursor = Cursors.Hand;
                    ctrl.TabStop = true;
                }
            }
        }

        // To Ease Navigation: Set TabIndex for interactive controls and disable TabStop for labels
        private void ConfigureTabOrder()
        {
            if (lblProgramName != null) lblProgramName.TabStop = false;
            if (slblUsername != null) slblUsername.TabStop = false;

            // ترتيب التاب بيتبع الترتيب المرئي الفعلي في الشريط (RTL): التنبيهات
            // ثم الفاتورة ثم إضافة قطعة ثم صورة المستخدم — مش أرقام ثابتة
            // كانت بتخالف ترتيب الأعمدة في الجدول.
            if (btnInverntoryAlerts != null) btnInverntoryAlerts.TabIndex = 0;
            if (btnNewInvoice != null) btnNewInvoice.TabIndex = 1;
            if (AddNewPart != null) AddNewPart.TabIndex = 2;
            if (fwPbxUserAvatar != null) fwPbxUserAvatar.TabIndex = 3;

            // تلميحات على أزرار الأيقونات — الأيقونة لوحدها مش واضحة لكل مستخدم.
            var tips = new ToolTip
            {
                InitialDelay = 400,
                ReshowDelay = 200,
                AutoPopDelay = 8000
            };

            if (AddNewPart != null) tips.SetToolTip(AddNewPart, "إضافة قطعة جديدة للمخزون");
            if (btnNewInvoice != null) tips.SetToolTip(btnNewInvoice, "فاتورة بيع جديدة");
            if (btnInverntoryAlerts != null) tips.SetToolTip(btnInverntoryAlerts, "تنبيهات المخزون المنخفض");
            if (fwPbxUserAvatar != null) tips.SetToolTip(fwPbxUserAvatar, "قائمة المستخدم: الإعدادات وتسجيل الخروج");
        }

        public void SetBarData()
        {
            // الاسم الحقيقي للمستخدم الداخل، مش اسم مكتوب في الديزاينر.
            UserName = clsAppSession.CurrentUser?.EmployeeName;

            if (string.IsNullOrWhiteSpace(UserName))
                UserName = clsAppSession.CurrentUser?.Username;

            if (string.IsNullOrWhiteSpace(UserName))
                UserName = "مستخدم";

            if (slblUsername != null)
                slblUsername.Text = UserName;

            ProgramName = "صبره لقطع غيار السيارات";
        }

        #region Event Handlers
        private void btnInverntoryAlerts_Click(object sender, EventArgs e)
            => InventoryAlertsClicked?.Invoke(this, EventArgs.Empty);

        private void btnNewInvoice_Click(object sender, EventArgs e)
            => NewInvoiceClicked?.Invoke(this, EventArgs.Empty);

        private void AddNewPart_Click(object sender, EventArgs e)
            => AddNewPartClicked?.Invoke(this, EventArgs.Empty);

        private void fwPbxUserAvatar_Click(object sender, EventArgs e)
            => UserAvatarClicked?.Invoke(this, EventArgs.Empty);
        #endregion


    }
}