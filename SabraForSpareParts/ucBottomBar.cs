using SabraForSpareParts;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    public partial class ucBottomBar : UserControl
    {
        #region Properties

        /// <summary>بيتنادى لما المستخدم يسيب زووم ويهدى شوية (مش مع كل ضغطة).</summary>
        public event EventHandler<int> ZoomChanged;

        /// <summary>نسبة الزووم المعروضة دلوقتي.</summary>
        public int ZoomPercent { get; private set; } = 100;

        private Label _lblZoom;
        private System.Windows.Forms.Timer _zoomTimer;
        private int _pendingZoom = 100;

        public string CurrentScreenName
        {
            get => lblCurrentScreenName?.Text ?? string.Empty;
            set
            {
                if (lblCurrentScreenName != null)
                {
                    lblCurrentScreenName.Text = string.IsNullOrWhiteSpace(value)
                        ? "الشاشة الحالية: غير محدد"
                        : $"الشاشة الحالية: {value.Trim()}";
                }
            }
        }

        public string CurrentUser
        {
            get => lblUser?.Text ?? string.Empty;
            set
            {
                if (lblUser != null)
                {
                    lblUser.Text = string.IsNullOrWhiteSpace(value)
                        ? "المستخدم: ضيف"
                        : $"المستخدم: {value.Trim()}";
                }
            }
        }

        #endregion

        #region Zoom

        private void BuildZoomControls()
        {
            var group = new FlowLayoutPanel
            {
                RightToLeft = RightToLeft.Yes,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
                Margin = new Padding(8, 0, 8, 0),

                // الشريط بيلزق مجموعة الزووم في الجانب بدل إحداثي ثابت 150,7:
                // النص الطويل أو عرض نافذة ضيق كان بيغطي عليها أو يزيحها بره الشريط.
                Dock = DockStyle.Left
            };

            _lblZoom = new Label
            {
                Text = "100%",
                AutoSize = false,
                Size = new Size(56, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = clsTheme.Surface,
                Font = clsTheme.Font(10F, FontStyle.Bold),
                Margin = new Padding(2, 0, 2, 0)
            };

            Button zoomIn = CreateZoomButton("+");
            _toolTip.SetToolTip(zoomIn, "تكبير (Ctrl + +)");
            zoomIn.Click += (_, _) => NudgeZoom(10);

            Button zoomOut = CreateZoomButton("−");
            _toolTip.SetToolTip(zoomOut, "تصغير (Ctrl + -)");
            zoomOut.Click += (_, _) => NudgeZoom(-10);

            Button reset = CreateZoomButton("100");
            _toolTip.SetToolTip(reset, "رجوع للنسبة 100% (Ctrl + 0)");
            reset.Size = new Size(44, 30);
            reset.Click += (_, _) => NudgeZoom(100 - ZoomPercent, immediate: true);

            group.Controls.Add(_lblZoom);
            group.Controls.Add(zoomIn);
            group.Controls.Add(zoomOut);
            group.Controls.Add(reset);

            // بترتيب Dock يخلي المجموعة أول حاجة على الشمال، وباقي الشريط
            // (اسم الشاشة والمستخدم) بياخد المساحة الباقية.
            Controls.Add(group);
            group.BringToFront();

            _zoomTimer = new System.Windows.Forms.Timer { Interval = 400 };
            _zoomTimer.Tick += (_, _) =>
            {
                _zoomTimer.Stop();

                ZoomPercent = _pendingZoom;
                _lblZoom.Text = ZoomPercent + "%";

                ZoomChanged?.Invoke(this, ZoomPercent);
            };
        }

        // تولتيب واحد للشريط كله.
        private readonly ToolTip _toolTip = new ToolTip();

        private static Button CreateZoomButton(string text)
        {
            return new Button
            {
                Text = text,
                Size = new Size(34, 30),
                FlatStyle = FlatStyle.Flat,
                ForeColor = clsTheme.Surface,
                BackColor = clsTheme.SlateStrong,
                Font = clsTheme.Font(10F, FontStyle.Bold),
                TabStop = true,
                Margin = new Padding(2, 0, 2, 0)
            };
        }

        /// <summary>تغيير النسبة: الرقم بيتحرك فورًا، والتطبيق بيستنى المستخدم يسيب الزرار.</summary>
        private void NudgeZoom(int delta, bool immediate = false)
        {
            _pendingZoom = Math.Clamp(_pendingZoom + delta, clsZoomStore.Min, clsZoomStore.Max);

            if (_lblZoom != null)
                _lblZoom.Text = _pendingZoom + "%";

            _zoomTimer?.Stop();

            if (immediate)
            {
                ZoomPercent = _pendingZoom;
                ZoomChanged?.Invoke(this, ZoomPercent);
                return;
            }

            _zoomTimer?.Start();
        }

        /// <summary>زووم أكبر — بيتنادى من Ctrl+= أو زرار +.</summary>
        public void ZoomIn() => NudgeZoom(10);

        /// <summary>زووم أصغر — Ctrl+-.</summary>
        public void ZoomOut() => NudgeZoom(-10);

        /// <summary>رجوع ١٠٠٪ — Ctrl+0.</summary>
        public void ZoomReset() => NudgeZoom(100 - ZoomPercent, immediate: true);

        /// <summary>بترجع النسبة المحفوظة للمستخدم من غير ما تطلق حدث.</summary>
        public void SetZoom(int percent)
        {
            ZoomPercent = Math.Clamp(percent, clsZoomStore.Min, clsZoomStore.Max);
            _pendingZoom = ZoomPercent;

            if (_lblZoom != null)
                _lblZoom.Text = ZoomPercent + "%";
        }

        #endregion

        #region Constructor & Initialization

        public ucBottomBar()
        {
            InitializeComponent();
            InitializeBarSettings();
        }

        private void InitializeBarSettings()
        {
            BuildZoomControls();

            UpdateTime();

            if (timer1 != null)
            {
                timer1.Interval = 1000;
                timer1.Start();
            }

            CurrentScreenName = "الرئيسية";
            CurrentUser = "غير مسجل";
        }

        #endregion

        #region Timer Events

        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateTime();
        }

        private void UpdateTime()
        {
            if (lblTime != null)
            {
                // وقت ١٢ ساعة بالثواني، وص/م بالعربي بدل AM/PM.
                DateTime now = DateTime.Now;
                lblTime.Text = now.ToString("hh:mm:ss") + " " + (now.Hour < 12 ? "ص" : "م");
            }
        }

        #endregion

        #region Public Methods

        // هنا استخدمنا الـ Extension Method (GetDisplayName) لتحويل الـ Enum لاسم الشاشة بالعربي
        public void UpdateBottomBarInfo(MenuScreen screen, string userName)
        {
            CurrentScreenName = screen.GetDisplayName();
            CurrentUser = userName;
        }

        #endregion
    }
}