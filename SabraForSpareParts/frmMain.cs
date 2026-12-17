using Sabra.DataLayer.Models;
using Sabra.LogicLayer;
using SabraForSpareParts.Screens;
using SabraForSpareParts.Screens.InventoryAlerts;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static SabraForSpareParts.Screens.ucCustomers;

namespace SabraForSpareParts
{
    public partial class frmMain : Form
    {
        #region Fields

        private SabraUserControl _currentScreen;

        private readonly Dictionary<MenuScreen, SabraUserControl> _screenCache
            = new Dictionary<MenuScreen, SabraUserControl>();

        private ContextMenuStrip _userMenu;

        // ألوان التابات من هوية البرنامج.
        private static readonly Color TabActiveColor = clsTheme.Primary;
        private static readonly Color TabInactiveColor = clsTheme.SlateStrong;

        private readonly ToolTip _tabToolTip = new ToolTip();

        // زووم الشاشة المفتوحة (لكل مستخدم، ومحفوظ على الجهاز).
        private int _zoomPercent = 100;
        private string _zoomLoadedFor;

        // شريط التابات بيتعمل بالكود بالكامل، مش TabControl، عشان الشكل والاتجاه
        // يبقوا تحت السيطرة في واجهة عربية RTL.
        private Panel _tabBar;
        private FlowLayoutPanel _tabStrip;
        private Panel _screenHost;

        private readonly List<OpenTab> _openTabs = new List<OpenTab>();

        // سحب التابات وإعادة ترتيبها زي البراوزر
        private OpenTab _dragTab;
        private bool _tabDragging;
        private Point _tabDragStart;

        private readonly Dictionary<MenuScreen, OpenTab> _tabsByScreen
            = new Dictionary<MenuScreen, OpenTab>();

        /// <summary>تاب مفتوح: هيدر مرسوم فوق + الشاشة اللي جواه.</summary>
        private sealed class OpenTab
        {
            public MenuScreen Screen;
            public Panel Header;
            public Label Title;
            public Label Close;
            public SabraUserControl Content;
        }

        /// <summary>
        /// true لو القفل ده كان تسجيل خروج. عشان شاشة الدخول تفرّق بين
        /// "سجّل خروج" و"قفل البرنامج"، مايظهرش شاشة دخول لحد عايز يقفل خالص.
        /// </summary>
        public bool LogoutRequested { get; private set; }

        #endregion


        #region Constructor

        public frmMain()
        {
            InitializeComponent();

            // حد أدنى معقول للنافذة: أقل من كده الشاشات بتزنق.
            MinimumSize = new Size(clsMetrics.MinWindowWidth, clsMetrics.MinWindowHeight);

            Icon = clsAppIcon.Load();

            InitializeNavigation();

            // نسخ بيانات أي جدول: Ctrl+C من أي مكان، وقائمة كليك يمين على كل جريد.
            clsGridCopy.Install();
            clsGridCopy.AttachAll(this);

            // Enter/Tab/Esc في كل الشاشات.
            clsKeyboard.Install();

            // الزووم من الشريط السفلي بيتطبق بعد ما المستخدم يسيب الزرار.
            if (ucBottomBar1 != null)
                ucBottomBar1.ZoomChanged += (_, percent) => ApplyZoom(percent);

            // قياسات فعلية للسايدبار في اللوج، عشان أي مشكلة تخطيط تتشخص بأرقام
            // من جهاز المستخدم بدل تخمين.
            Shown += (_, _) => LogLayoutMetrics();

            // لو المستخدم كبّر/صغّر النافذة، عرض الشاشة يتبع المساحة المتاحة.
            Resize += (_, _) => FitScreenWidth(_currentScreen);
        }

        private void LogLayoutMetrics()
        {
            try
            {
                if (ucMenue1 == null)
                    return;

                int total = 0;
                int visible = 0;
                string firstButton = "مفيش";

                CollectMenuButtons(ucMenue1, ref total, ref visible, ref firstButton);

                Sabra.DataLayer.clsLogger.Info(
                    $"تخطيط: نافذة {Width}x{Height} — سايدبار {ucMenue1.Width}x{ucMenue1.Height} " +
                    $"خلفيته {Describe(ucMenue1.BackColor)} — زراير {total} ظاهر منها {visible} — " +
                    $"أول زرار: {firstButton} — خط الفورم {Font.Name} {Font.SizeInPoints:0.#}pt ارتفاع {Font.Height}",
                    "layout");
            }
            catch
            {
                // القياسات معلوماتية بس
            }
        }

        /// <summary>
        /// أول زرار في القائمة وأرقامه: الاسم، طول النص، الظهور، وألوان الخلفية والنص.
        /// كده لو الشريط باين فاضي من غير سكرين شوت، اللوج بيقول إذا كانت المشكلة
        /// لون (نص بلون الخلفية) ولا نص فاضي ولا زرار مخفي.
        /// </summary>
        private static void CollectMenuButtons(Control parent, ref int total, ref int visible, ref string firstButton)
        {
            foreach (Control child in parent.Controls)
            {
                if (child.GetType().Name == "SabraButton")
                {
                    total++;

                    if (child.Visible)
                        visible++;

                    if (firstButton == "مفيش")
                    {
                        string text = child.Text ?? string.Empty;

                        firstButton = $"[{child.Name}] نص {text.Length} حرف " +
                                      $"خلفية {Describe(child.BackColor)} نص {Describe(child.ForeColor)} " +
                                      $"مقاس {child.Width}x{child.Height} ظاهر {(child.Visible ? "أيوه" : "لأ")}";
                    }
                }

                if (child.Controls.Count > 0)
                    CollectMenuButtons(child, ref total, ref visible, ref firstButton);
            }
        }

        private static string Describe(Color color)
            => $"{color.R},{color.G},{color.B}";

        #endregion


        #region Initialization

        private void InitializeNavigation()
        {
            WireMenuEvents();
            WireTopBarEvents();
            InitializeTabs();

            LoadScreen(MenuScreen.Main);
        }

        private void WireMenuEvents()
        {
            if (ucMenue1 == null)
                return;

            ucMenue1.ScreenSelected -= UcMenue1_ScreenSelected;
            ucMenue1.ScreenSelected += UcMenue1_ScreenSelected;
        }

        private void WireTopBarEvents()
        {
            if (ucTopBar1 == null)
                return;

            ucTopBar1.InventoryAlertsClicked -= UcTopBar1_InventoryAlertsClicked;
            ucTopBar1.InventoryAlertsClicked += UcTopBar1_InventoryAlertsClicked;

            ucTopBar1.NewInvoiceClicked -= UcTopBar1_NewInvoiceClicked;
            ucTopBar1.NewInvoiceClicked += UcTopBar1_NewInvoiceClicked;

            ucTopBar1.AddNewPartClicked -= UcTopBar1_AddNewPartClicked;
            ucTopBar1.AddNewPartClicked += UcTopBar1_AddNewPartClicked;

            ucTopBar1.UserAvatarClicked -= UcTopBar1_UserAvatarClicked;
            ucTopBar1.UserAvatarClicked += UcTopBar1_UserAvatarClicked;
        }

        /// <summary>
        /// شريط التابات جوه منطقة المحتوى. الشاشات بتتحط جوه TabPage،
        /// فمفيش شاشة بتتقفل غير لما التاب بتاعها يتقفل.
        /// </summary>
        private void InitializeTabs()
        {
            if (pnlContent == null)
                return;

            _tabBar = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(244, 245, 247),
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            // شريط عادي مش FlowLayoutPanel: إحنا اللي بنحسب إحداثي X لكل تاب
            // عشان الترتيب من اليمين للشمال يبقى مضمون مش معتمد على اتجاه الفلو.
            // FlowLayoutPanel هو اللي بيوزّع التابات من اليمين للشمال ويزحلق
            // لما تكتر. الحساب اليدوي القديم كان بيلزق كل تاب زايد عند x=0،
            // فكانوا بيرسوا فوق بعضهم ويتقصوا عند الحد.
            _tabStrip = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,

                // الترتيب من اليمين للشمال زي الأصل.
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoScroll = true,
                Margin = new Padding(0),

                // بنحجز ارتفاع شريط الزحلقة تحت التابات، عشان الشريط
                // مايطلعش فوقها ويغطيها زي ما كان بيحصل.
                Padding = new Padding(6, 0, 6, SystemInformation.HorizontalScrollBarHeight + 4)
            };

            _tabBar.Controls.Add(_tabStrip);

            _screenHost = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = clsTheme.SurfaceSoft,

                // الشاشات مرسومة على لوحة أكبر من مساحة العرض على 1366،
                // فالسكرول هنا هو اللي بيمنع قص المحتوى.
                AutoScroll = true
            };

            // العرض بيتظبط على المساحة المتاحة (الشاشة ناقص السايدبار) كل مرة
            // الحاوية تتغير، مش مرة واحدة عند الفتح.
            _screenHost.Resize += (_, _) => FitScreenWidth(_currentScreen);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = clsTheme.SurfaceSoft
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            // ارتفاع شريط التابات: ٣٢ للتاب + ٦ فوقه + مساحة شريط الزحلقة تحته.
            layout.RowStyles.Add(new RowStyle(
                SizeType.Absolute,
                32 + 6 + SystemInformation.HorizontalScrollBarHeight + 6));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            clsTableLayoutSafe.Place(layout, _tabBar, 0, 0);
            clsTableLayoutSafe.Place(layout, _screenHost, 0, 1);

            pnlContent.Controls.Add(layout);
        }

        /// <summary>
        /// توزيع التابات من اليمين للشمال:
        /// أول تاب X = عرض الشريط − ٦ بكسل − عرضه، وكل تاب بعده
        /// X = X التاب اللي قبله − عرضه − ٦. يعني أول تاب ملزوق في حد اليمين
        /// وكل تاب جديد بيتحط على شمال اللي قبله.
        /// </summary>
        private void LayoutTabs()
        {
            if (_tabStrip == null)
                return;

            // الترتيب بقى ترتيب الكنترولز جوه الشريط نفسه؛ الشريط هو اللي
            // بيحسب مكان كل تاب ويزحلق لو مفيش مساحة.
            _tabStrip.SuspendLayout();

            try
            {
                for (int i = 0; i < _openTabs.Count; i++)
                {
                    Panel header = _openTabs[i].Header;

                    if (header == null || !_tabStrip.Controls.Contains(header))
                        continue;

                    if (_tabStrip.Controls.GetChildIndex(header) != i)
                        _tabStrip.Controls.SetChildIndex(header, i);
                }
            }
            finally
            {
                _tabStrip.ResumeLayout(true);
            }
        }

        /// <summary>
        /// هيدر تاب واحد: اسم الشاشة على اليمين وعلامة ✕ على الشمال،
        /// زي تابات البراوزر في واجهة عربية.
        /// </summary>
        private Panel CreateTabHeader(OpenTab tab, string title)
        {
            var titleFont = clsTheme.Font(9.5F, FontStyle.Bold);

            int textWidth = TextRenderer.MeasureText(title, titleFont).Width;

            // التاب بياخد عرض النص كامل (بحد أقصى أوسع) عشان الأسماء الطويلة زي
            // «كشف حساب المورد» متتقصّش.
            int width = Math.Min(Math.Max(textWidth + 56, 130), 320);

            var header = new Panel
            {
                Width = width,
                Height = 32,
                Margin = new Padding(0, 6, 6, 0),
                BackColor = TabInactiveColor,
                Cursor = Cursors.Hand
            };

            _tabToolTip.SetToolTip(header, title);

            var close = new Label
            {
                Text = "✕",
                Font = clsTheme.Font(10F, FontStyle.Bold),
                Left = 4,
                Top = 2,
                Width = 28,
                Height = 28,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                ForeColor = clsTheme.BorderStrong,
                Cursor = Cursors.Hand
            };

            // هوفر على زر الإغلاق: خلفية حمراء فاتحة ونص أحمر.
            close.MouseEnter += (_, _) =>
            {
                close.BackColor = Color.FromArgb(254, 226, 226);
                close.ForeColor = clsTheme.DangerDark;
            };

            close.MouseLeave += (_, _) =>
            {
                close.BackColor = Color.Transparent;
                close.ForeColor = clsTheme.BorderStrong;
            };

            _tabToolTip.SetToolTip(close, "قفل الشاشة");

            var label = new Label
            {
                Text = title,
                Font = titleFont,
                Left = 26,
                Top = 0,
                Width = width - 32,
                Height = 32,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes,
                AutoEllipsis = true,
                BackColor = Color.Transparent,
                ForeColor = clsTheme.BorderStrong,
                Cursor = Cursors.Hand
            };

            header.Controls.Add(label);
            header.Controls.Add(close);

            tab.Header = header;
            tab.Title = label;
            tab.Close = close;

            EventHandler activate = (_, _) => ActivateTab(tab);

            label.Click += activate;
            header.Click += activate;
            close.Click += (_, _) => CloseTab(tab.Screen);

            // السحب بيبدأ من الهيدر أو الاسم، مش من علامة الإغلاق.
            header.MouseDown += (_, e) => BeginTabDrag(tab, e);
            header.MouseMove += TabDragMove;
            header.MouseUp += EndTabDrag;

            label.MouseDown += (_, e) => BeginTabDrag(tab, e);
            label.MouseMove += TabDragMove;
            label.MouseUp += EndTabDrag;

            return header;
        }

        /// <summary>التاب المفتوح بيتلون، والباقي رمادي.</summary>
        private void RefreshTabStyles()
        {
            foreach (OpenTab tab in _openTabs)
            {
                if (tab.Header == null)
                    continue;

                bool active = _currentScreen != null &&
                              ReferenceEquals(_currentScreen, tab.Content);

                tab.Header.BackColor = active ? TabActiveColor : TabInactiveColor;
                // الخلفية غامقة في الحالتين، فالنص فاتح دايماً.
                tab.Title.ForeColor = active ? clsTheme.Surface : clsTheme.BorderStrong;
                tab.Close.ForeColor = active ? clsTheme.Surface : clsTheme.BorderStrong;
            }
        }

        private void ActivateTab(OpenTab tab)
        {
            if (tab == null || tab.Content == null || _screenHost == null)
                return;

            if (!ReferenceEquals(_currentScreen, tab.Content))
            {
                _screenHost.SuspendLayout();

                try
                {
                    if (_currentScreen != null && _screenHost.Controls.Contains(_currentScreen))
                        _screenHost.Controls.Remove(_currentScreen);

                    if (!_screenHost.Controls.Contains(tab.Content))
                    {
                        // مش Dock=Fill: لو الحاوية أصغر من لوحة تصميم الشاشة،
                        // الـFill بيقص المحتوى، وبدون Dock الـAutoScroll بيشتغل.
                        tab.Content.Dock = DockStyle.None;
                        tab.Content.Margin = new Padding(0);
                        tab.Content.Location = new Point(0, 0);

                        _screenHost.Controls.Add(tab.Content);
                    }

                    // العرض بيتظبط كل مرة الشاشة تظهر مش أول مرة بس: لو الشاشة
                    // اتفتحت والنافذة مصغّرة وبعدين اتكبّرت (أو العكس)، العرض
                    // القديم كان بيفضل — فالمحتوى يتقص من ناحية ويسيب فراغ من ناحية.
                    FitScreenWidth(tab.Content);

                    tab.Content.Visible = true;
                    tab.Content.BringToFront();

                    _currentScreen = tab.Content;
                }
                finally
                {
                    _screenHost.ResumeLayout(true);
                }
            }

            RefreshTabStyles();
        }

        #region سحب التابات وإعادة الترتيب

        private void BeginTabDrag(OpenTab tab, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || tab?.Header == null)
                return;

            _dragTab = tab;
            _tabDragging = false;
            _tabDragStart = e.Location;
        }

        private void TabDragMove(object sender, MouseEventArgs e)
        {
            if (_dragTab?.Header == null || e.Button != MouseButtons.Left)
                return;

            if (!_tabDragging)
            {
                // لازم المستخدم يتحرك شوية الأول، عشان الكليك العادي يفضل كليك.
                if (Math.Abs(e.X - _tabDragStart.X) < 6 && Math.Abs(e.Y - _tabDragStart.Y) < 6)
                    return;

                _tabDragging = true;
                _dragTab.Header.Capture = true;
                _dragTab.Header.Cursor = Cursors.SizeAll;
                _dragTab.Header.BackColor = Color.LightSteelBlue;
            }

            var source = sender as Control;

            if (source == null)
                return;

            Point cursor = _tabStrip.PointToClient(source.PointToScreen(e.Location));

            int target = TabIndexForPoint(cursor.X);
            int current = _openTabs.IndexOf(_dragTab);

            if (target < 0 || target == current)
                return;

            // إعادة الترتيب بتظهر فورًا لأن التابات بتعيد توزيع نفسها.
            _openTabs.RemoveAt(current);
            _openTabs.Insert(target, _dragTab);
            LayoutTabs();
        }

        private void EndTabDrag(object sender, MouseEventArgs e)
        {
            if (_dragTab?.Header != null)
            {
                _dragTab.Header.Capture = false;
                _dragTab.Header.Cursor = Cursors.Hand;
            }

            _dragTab = null;
            _tabDragging = false;

            RefreshTabStyles();
        }

        /// <summary>
        /// مكان الإفلات حسب موضع الماوس: التابات مرصوصة من اليمين للشمال،
        /// فأول تاب مركزه على شمال المؤشر هو المكان اللي هينزل فيه التاب.
        /// </summary>
        private int TabIndexForPoint(int x)
        {
            for (int i = 0; i < _openTabs.Count; i++)
            {
                Panel header = _openTabs[i].Header;

                if (header == null)
                    continue;

                if (x < header.Left + (header.Width / 2))
                    return i;
            }

            return _openTabs.Count - 1;
        }

        #endregion

        private void CloseTab(MenuScreen menuScreen)
        {
            if (!_tabsByScreen.TryGetValue(menuScreen, out OpenTab tab))
                return;

            // أي شاشة فيها إدخال غير محفوظ بتسأل — مش لستة ثابتة.
            if (clsUnsavedState.HasUnsavedInput(tab.Content))
            {
                bool confirm = SabraDialogs.Confirm("قفل الشاشة", "هل تريد قفل الشاشة؟ أي بيانات مكتوبة فيها ومش محفوظة هتتفقد.");

                if (!confirm)
                    return;
            }

            bool wasActive = _currentScreen != null &&
                             ReferenceEquals(_currentScreen, tab.Content);

            _tabsByScreen.Remove(menuScreen);
            _openTabs.Remove(tab);

            if (tab.Header != null)
            {
                _tabStrip.Controls.Remove(tab.Header);
                tab.Header.Dispose();
            }

            LayoutTabs();

            if (_screenHost.Controls.Contains(tab.Content))
                _screenHost.Controls.Remove(tab.Content);

            _screenCache.Remove(menuScreen);

            tab.Content.Dispose();

            if (wasActive)
                _currentScreen = null;

            // لو قفل آخر تاب، الرئيسية بتفتح بدل ما الشاشة تفضل فاضية.
            if (_openTabs.Count == 0)
            {
                LoadScreen(MenuScreen.Main);
                return;
            }

            if (wasActive)
                ActivateTab(_openTabs[_openTabs.Count - 1]);
            else
                RefreshTabStyles();
        }

        #endregion


        #region Menu Events

        private void UcMenue1_ScreenSelected(
            object sender,
            MenuScreenSelectedEventArgs e)
        {
            if (e == null)
                return;

            LoadScreen(e.Screen);
        }

        #endregion


        #region Top Bar Events

        private void UcTopBar1_InventoryAlertsClicked(
            object sender,
            EventArgs e)
        {
            LoadScreen(MenuScreen.InventoryAlerts);
        }

        private void UcTopBar1_NewInvoiceClicked(
            object sender,
            EventArgs e)
        {
            LoadScreen(MenuScreen.NewInvoice);
        }

        private void UcTopBar1_AddNewPartClicked(
            object sender,
            EventArgs e)
        {
            LoadScreen(MenuScreen.AddPart);
        }

        private void UcTopBar1_UserAvatarClicked(
            object sender,
            EventArgs e)
        {
            ShowUserMenu();
        }

        /// <summary>
        /// قائمة المستخدم: الإعدادات وتسجيل الخروج.
        /// قبل كده الضغط على الأفاتار كان بيفتح الإعدادات بس، ومكانش فيه تسجيل خروج خالص.
        /// </summary>
        private void ShowUserMenu()
        {
            if (_userMenu == null)
            {
                // نفس كلاس القوايم الموحّد بتاع الجريدات: أيقونات، فواصل، RTL، hover واضح.
                var menu = new SabraForSpareParts.Controls.SabraContextMenu();

                menu.AddItem("الإعدادات", (_, _) => LoadScreen(MenuScreen.Settings), clsMenuIcons.Edit);
                menu.AddSeparator();
                menu.AddItem("تسجيل خروج", (_, _) => RequestLogout(), clsMenuIcons.Delete);

                _userMenu = menu;
            }

            Control avatar = ucTopBar1?.UserAvatarControl;

            if (avatar == null)
            {
                _userMenu.Show(Cursor.Position);
                return;
            }

            Size menuSize = _userMenu.GetPreferredSize(Size.Empty);

            // تحت الأيقونة على طول، وحد القائمة اليمين متحاذي مع حد الأيقونة.
            Point below = avatar.PointToScreen(new Point(avatar.Width, avatar.Height + 4));

            int x = below.X - menuSize.Width;
            int y = below.Y;

            // ومتخرجش برة حدود البرنامج.
            Rectangle app = RectangleToScreen(ClientRectangle);

            x = Math.Max(app.Left + 4, Math.Min(x, app.Right - menuSize.Width - 4));

            if (y + menuSize.Height > app.Bottom)
                y = avatar.PointToScreen(Point.Empty).Y - menuSize.Height - 4;

            _userMenu.Show(new Point(x, y));
        }

        /// <summary>
        /// تسجيل خروج: بنقفل الشاشة الرئيسية بس، وشاشة الدخول بتظهر تاني
        /// بدل ما البرنامج كله يتقفل ويحتاج يتفتح من الأول.
        /// </summary>
        public void RequestLogout()
        {
            var confirm = SabraDialogs.Confirm("تسجيل الخروج", "هل تريد تسجيل الخروج؟\nأي شغل مش محفوظ هيتفقد.");

            if (!confirm)
                return;

            LogoutRequested = true;
            Close();
        }

        /// <summary>
        /// تحديث شاشة موجودة في الكاش. أي خطأ في التحديث بيتسجل ومش بيوقف التنقّل.
        /// </summary>
        private void RefreshScreen(SabraUserControl screen)
        {
            if (screen == null)
                return;

            try
            {
                screen.OnScreenActivated();
            }
            catch (Exception ex)
            {
                Sabra.DataLayer.clsLogger.Warning(
                    $"تعذر تحديث الشاشة {screen.GetType().Name}: {ex.Message}",
                    "navigation");
            }
        }

        #endregion


        #region اختصارات الكيبورد وشاشة كاملة

        /// <summary>
        /// الاختصارات كانت موجودة في الكود ومفيش مكان في الواجهة بيقولها.
        /// F1 بيعرض القايمة.
        /// </summary>
        private void ShowShortcuts()
        {
            const string text =
                "الاختصارات:\n\n" +
                "Ctrl + T   تاب جديد\n" +
                "Ctrl + W   قفل الشاشة الحالية\n" +
                "Ctrl + Tab التاب اللي بعده\n" +
                "Ctrl + S   حفظ (في الشاشات اللي فيها حفظ)\n" +
                "Ctrl + N   سجل جديد (نفس زرار الإضافة)\n" +
                "Ctrl + F   روح لخانة البحث\n" +
                "Delete     حذف الصف المحدد (بتأكيد)\n" +
                "Shift+F10  كليك يمين بالكيبورد\n" +
                "Ctrl + +   تكبير\n" +
                "Ctrl + -   تصغير\n" +
                "Ctrl + 0   رجوع لـ 100%\n" +
                "F5         تحديث الشاشة الحالية\n" +
                "F11        ملء الشاشة\n" +
                "Esc        إلغاء أو قفل النافذة المفتوحة\n" +
                "F1         القايمة دي";

            MessageBox.Show(
                text,
                "اختصارات الكيبورد",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>Esc: يلغي تحديد الجدول اللي عليه التركيز بدل ما يقفل الشاشة.</summary>
        /// <summary>
        /// بتظبط عرض الشاشة على عرض المساحة المتاحة. الكنترولز المرسومة بـAnchor
        /// Left|Right بتتمدد/تتقلص معاها، فمفيش سكرول أفقي ولا كروت مقصوصة.
        /// </summary>
        private void FitScreenWidth(Control screen)
        {
            if (screen == null || _screenHost == null)
                return;

            int width = _screenHost.ClientSize.Width;

            if (width <= 0)
                return;

            // مفيش سكرول أفقي جوه الحاوية: العرض هو اللي بيتظبط،
            // والارتفاع بس هو اللي يتسكرول.
            _screenHost.HorizontalScroll.Enabled = false;

            // الشاشة ليها حد أدنى ٩٠٠ من الكلاس الأساسي؛ لو المساحة أقل منه
            // العرض مايتظبطش والمحتوى يتقص، فبنشيله قبل ما نظبط العرض.
            screen.MinimumSize = Size.Empty;

            if (screen.Width != width)
                screen.Width = width;
        }

        private void Screen_NavigationRequested(object sender, MenuScreen target)
        {
            LoadScreen(target);
        }

        private bool ClearActiveSelection()
        {
            Control focused = ActiveControl;

            while (focused != null && !(focused is DataGridView) && focused.Controls.Count > 0)
                focused = focused is ContainerControl container && container.ActiveControl != null
                    ? container.ActiveControl
                    : focused.Controls[0];

            if (focused is DataGridView grid && grid.SelectedCells.Count > 0)
            {
                grid.ClearSelection();
                return true;
            }

            return false;
        }

        private bool _isFullScreen;
        private FormBorderStyle _borderStyleBeforeFullScreen;
        private FormWindowState _windowStateBeforeFullScreen;

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F11:
                    ToggleFullScreen();
                    return true;

                case Keys.Escape:
                    // Esc مايقفلش التاب — بيلغي التحديد بس (وقفل الحوارات بيتصرف في clsKeyboard).
                    return ClearActiveSelection();

                case Keys.Control | Keys.Tab:
                    CycleTab(1);
                    return true;

                case Keys.Control | Keys.Shift | Keys.Tab:
                    CycleTab(-1);
                    return true;

                case Keys.F1:
                    ShowShortcuts();
                    return true;

                case Keys.F5:
                    RefreshActiveScreen();
                    return true;

                // Ctrl+N: سجل جديد في الشاشة الحالية (نفس زرار الإضافة).
                case Keys.Control | Keys.N:
                    return NewInActiveScreen();

                // Ctrl+F: يروح لخانة البحث في الشاشة الحالية.
                case Keys.Control | Keys.F:
                    return FocusSearchInActiveScreen();

                // Delete: حذف الصف المحدد بنفس زرار الحذف وتأكيده.
                case Keys.Delete:
                    return DeleteRowInActiveScreen();

                case Keys.Control | Keys.S:
                    SaveActiveScreen();
                    return true;

                // زووم بالكيبورد زي البراوزر.
                case Keys.Control | Keys.Oemplus:
                case Keys.Control | Keys.Add:
                    ucBottomBar1?.ZoomIn();
                    return true;

                case Keys.Control | Keys.OemMinus:
                case Keys.Control | Keys.Subtract:
                    ucBottomBar1?.ZoomOut();
                    return true;

                case Keys.Control | Keys.D0:
                    ucBottomBar1?.ZoomReset();
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>F11: شاشة كاملة والعودة بنفس المفتاح.</summary>
        private void ToggleFullScreen()
        {
            if (!_isFullScreen)
            {
                _borderStyleBeforeFullScreen = FormBorderStyle;
                _windowStateBeforeFullScreen = WindowState;

                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Normal;
                WindowState = FormWindowState.Maximized;

                _isFullScreen = true;
            }
            else
            {
                FormBorderStyle = _borderStyleBeforeFullScreen;
                WindowState = _windowStateBeforeFullScreen;

                _isFullScreen = false;
            }
        }

        /// <summary>Esc: يقفل التاب المفتوح دلوقتي (بيسأل لو فيه شغل مش محفوظ).</summary>
        private void CloseActiveTab()
        {
            if (_currentScreen == null)
                return;

            foreach (var pair in _tabsByScreen)
            {
                if (ReferenceEquals(pair.Value.Content, _currentScreen))
                {
                    CloseTab(pair.Key);
                    return;
                }
            }
        }

        /// <summary>Ctrl+Tab و Ctrl+Shift+Tab: تنقّل بين التابات.</summary>
        private void CycleTab(int step)
        {
            if (_openTabs.Count < 2)
                return;

            int current = _openTabs.FindIndex(tab => ReferenceEquals(tab.Content, _currentScreen));
            int next = current < 0 ? 0 : (current + step + _openTabs.Count) % _openTabs.Count;

            ActivateTab(_openTabs[next]);
        }

        /// <summary>F5: يعيد تحميل الشاشة الحالية.</summary>
        private void RefreshActiveScreen()
        {
            if (_currentScreen == null)
                return;

            RefreshScreen(_currentScreen);
        }

        /// <summary>Ctrl+N: بيضغط زرار الإضافة بتاع الشاشة الحالية لو موجود.</summary>
        private bool NewInActiveScreen()
        {
            if (_currentScreen == null)
                return false;

            if (clsScreenActions.New(_currentScreen))
                return true;

            SabraToast.Info(this, "الشاشة الحالية مالهاش إضافة.");

            return true;
        }

        /// <summary>Ctrl+F: بينقل التركيز لخانة البحث في الشاشة الحالية.</summary>
        private bool FocusSearchInActiveScreen()
        {
            if (_currentScreen == null)
                return false;

            if (clsScreenActions.FocusSearch(_currentScreen))
                return true;

            SabraToast.Info(this, "مفيش خانة بحث في الشاشة الحالية.");

            return true;
        }

        /// <summary>
        /// Delete: بيشغّل فعل الحذف بتاع الصف المحدد في الجدول اللي عليه التركيز.
        /// بينفّذ نفس زرار الحذف، يعني نفس التأكيد ونفس الصلاحيات.
        /// </summary>
        private bool DeleteRowInActiveScreen()
        {
            if (_currentScreen == null)
                return false;

            DataGridView grid = clsScreenActions.FocusedGrid(_currentScreen);

            // Delete بيحذف بس لما التركيز يكون جوّه جدول، ومش أثناء تعديل خلية.
            if (grid == null || grid.IsCurrentCellInEditMode)
                return false;

            // مفيش عمود حذف في الجدول ده: نسيب المفتاح للجريد نفسه.
            return clsScreenActions.DeleteRow(grid);
        }

        /// <summary>Ctrl+S: يحفظ في الشاشة الحالية لو بتدعم الحفظ.</summary>
        private void SaveActiveScreen()
        {
            if (_currentScreen == null)
                return;

            if (!_currentScreen.RequestSave())
            {
                SabraToast.Info(this, "الشاشة الحالية مالهاش حفظ.");
            }
        }

        #endregion


        #region Screen Navigation

        private void LoadScreen(MenuScreen screen)
        {
            // نفس مصدر الصلاحيات اللي طبقة المنطق بتستخدمه: مفيش شاشة بتفتح
            // من غير إذن، حتى لو جت من زرار في الشريط العلوي مش من القائمة.
            if (!MenuPermissions.IsAllowed(screen))
            {
                MessageBox.Show(
                    "مالكش صلاحية فتح الشاشة دي.",
                    "الصلاحيات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            bool alreadyOpen = _tabsByScreen.ContainsKey(screen);

            SabraUserControl userControl = GetOrCreateScreen(screen);

            if (userControl == null)
                return;

            ShowScreen(screen, userControl);

            UpdateNavigationState(screen);

            userControl.Focus();

            // التاب كان مفتوح قبل كده، يعني اللي عليه من أرقام ممكن يكون قديم.
            // بنخليه يعيد تحميل بياناته بدل ما المستخدم يضطر يقفل البرنامج.
            if (alreadyOpen)
                RefreshScreen(userControl);
        }

        private SabraUserControl GetOrCreateScreen(MenuScreen screen)
        {

            if (_screenCache.TryGetValue(screen, out SabraUserControl cachedScreen))
            {
                return cachedScreen;
            }

            SabraUserControl newScreen;

            // الشاشة بتتبني بعشرات الكنترولز: تعليق التخطيط بيوفر إعادة حساب
            // لكل إضافة، وبيرجع يتفعّل مرة واحدة في الآخر (وفي finally لو فشلت).
            SuspendLayout();

            try
            {
                newScreen = CreateScreen(screen);
            }
            catch (Exception ex)
            {
                // بدل ما الشاشة تطلع فاضية أو الخطأ يتكتم: بنعرض شاشة خطأ مفهومة
                // فيها زر إعادة محاولة يعيد بناء الشاشة من الأول.
                Sabra.DataLayer.clsLogger.Error(ex, "frmMain.GetOrCreateScreen");

                var errorScreen = new ucScreenError(screen.ToString(), ex);

                errorScreen.RetryRequested += (_, _) =>
                {
                    _screenCache.Remove(screen);
                    LoadScreen(screen);
                };

                return errorScreen;
            }
            finally
            {
                ResumeLayout(true);
            }

            if (newScreen == null)
                return null;

            // كل جدول في الشاشة الجديدة بياخد نسخ الصفوف.
            clsGridCopy.AttachAll(newScreen);

            // ولو المستخدم شغال بزووم، الشاشة الجديدة تتفتح بنفس النسبة.
            ScaleForZoom(newScreen);

            // كروت الأرقام بتاخد ارتفاعها من محتواها بدل ٩٦ ثابتة.
            newScreen.Load += (_, _) => clsStatCard.FixAll(newScreen);

            // حالة فاضية لكل جدول في الشاشة.
            newScreen.Load += (_, _) => clsEmptyState.AttachAll(newScreen);

            // كليك يمين على الصف = نفس فعل أزرار الصف.
            newScreen.Load += (_, _) => clsRowMenu.AttachAll(newScreen);

            // ترتيب Tab منطقي + التركيز على أول حقل لما الشاشة تفتح.
            newScreen.Load += (_, _) =>
            {
                clsKeyboard.FixTabOrder(newScreen);
                clsKeyboard.FocusFirstInput(newScreen);

                // لقطة لقيم الكومبو/التاريخ/الأرقام عشان نعرف لو المستخدم غيّرها.
                clsUnsavedState.CaptureBaseline(newScreen);
            };

            WireScreenEvents(newScreen);

            _screenCache.Add(screen, newScreen);

            return newScreen;
        }

        private SabraUserControl CreateScreen(MenuScreen screen)
        {
            switch (screen)
            {
                case MenuScreen.Main:
                    return new usDashboard();

                case MenuScreen.InventoryList:
                    return new ucInventory();

                case MenuScreen.AddPart:
                    return new ucAddPart();

                case MenuScreen.InventoryAlerts:
                    return new ucInventoryAlerts();

                case MenuScreen.CarCompatibility:
                    return new ucVehicleCompatibility();

                case MenuScreen.InventoryTransaction:
                    return new ucInventoryTransactions();

                case MenuScreen.NewInvoice:
                    return new ucNewInvoice();

                case MenuScreen.InvoicesList:
                    return new ucInvoicesList();

                case MenuScreen.Returns:
                    return new ucReturns();

                case MenuScreen.NewPurchaseOrder:
                    return new ucNewPurchaseOrder();

                case MenuScreen.PurchaseOrdersList:
                    return new ucPurchaseOrdersList();

                case MenuScreen.ReceiveGoods:
                    return new ucGoodsReceipt();

                case MenuScreen.Customers:
                    return new ucCustomers();

                case MenuScreen.CustomerStatement:
                    return new ucCustomerStatement();

                case MenuScreen.Suppliers:
                    return new ucSuppliers();

                case MenuScreen.SupplierStatement:
                    return new ucSupplierStatement();

                case MenuScreen.Treasury:
                    return new ucTreasury();

                case MenuScreen.Expenses:
                    return new ucExpenses();

                case MenuScreen.Salaries:
                    return new ucSalaries();

                case MenuScreen.Advances:
                    return new ucAdvances();

                case MenuScreen.Reports:
                    return new ucFinancialReports();

                case MenuScreen.CashFlow:
                    return new ucCashFlow();

                case MenuScreen.Employees:
                    return new ucEmployees();

                case MenuScreen.Users:
                    return new ucUsers();

                case MenuScreen.Settings:
                    return new ucSettings();

                case MenuScreen.Backup:
                    return new ucBackup();

                case MenuScreen.ActivityLog:
                    return new ucActivityLog();

                default:
                    return null;
            }
        }

        #endregion


        #region Screen Events

        private void WireScreenEvents(SabraUserControl screen)
        {
            if (screen == null)
                return;

            // أي شاشة تطلب تنقل لشاشة تانية.
            screen.NavigationRequested -= Screen_NavigationRequested;
            screen.NavigationRequested += Screen_NavigationRequested;

            // ==============================
            // Inventory Alerts
            // ==============================

            if (screen is ucInventoryAlerts inventoryAlerts)
            {
                inventoryAlerts.CreatePurchaseOrderRequested -=
                    InventoryAlerts_CreatePurchaseOrderRequested;

                inventoryAlerts.CreatePurchaseOrderRequested +=
                    InventoryAlerts_CreatePurchaseOrderRequested;
            }


            // ==============================
            // Suppliers
            // ==============================

            if (screen is ucSuppliers suppliers)
            {
                suppliers.OpenScreenWithSupplierData -=
                    Suppliers_OpenScreenWithSupplierData;

                suppliers.OpenScreenWithSupplierData +=
                    Suppliers_OpenScreenWithSupplierData;
            }

            if (screen is ucSupplierStatement supplierStatement)
            {
                supplierStatement.NewPurchaseOrderRequested -=
                    SupplierStatement_NewPurchaseOrderRequested;

                supplierStatement.NewPurchaseOrderRequested +=
                    SupplierStatement_NewPurchaseOrderRequested;
            }


            // ==============================
            // Customers
            // ==============================

            if (screen is ucCustomers customers)
            {
                customers.OpenScreenWithCustomerData -=
                    Customers_OpenScreenWithCustomerData;

                customers.OpenScreenWithCustomerData +=
                    Customers_OpenScreenWithCustomerData;
            }

        }


        private void InventoryAlerts_CreatePurchaseOrderRequested(
            object sender,
            EventArgs e)
        {
            LoadScreen(MenuScreen.NewPurchaseOrder);
        }


        private void Customers_OpenScreenWithCustomerData(
            object sender,
            CustomerEventArgs e)
        {
            if (e == null)
                return;

            switch (e.Action)
            {
                case CustomerAction.Add:

                    LoadScreen(MenuScreen.Customers);

                    break;


                case CustomerAction.Statement:

                    OpenCustomerStatement(e.CustomerID);

                    break;


                case CustomerAction.Invoice:

                    OpenCustomerInvoice(e.CustomerID);

                    break;


                case CustomerAction.Payment:

                    OpenCustomerPayment(e.CustomerID);

                    break;


                case CustomerAction.Edit:

                    OpenCustomerEdit(e.CustomerID);

                    break;
            }
        }

        #endregion


        #region Supplier Navigation

        private void Suppliers_OpenScreenWithSupplierData(
            object sender,
            ucSuppliers.SupplierEventArgs e)
        {
            if (e == null || e.SupplierID <= 0)
                return;

            switch (e.Action)
            {
                case ucSuppliers.SupplierAction.Statement:
                    OpenSupplierStatement(e.SupplierID);
                    break;

                case ucSuppliers.SupplierAction.Order:
                    OpenSupplierOrder(e.SupplierID);
                    break;

                // الإضافة والدفع بيتعملوا جوه شاشة الموردين نفسها.
            }
        }

        private void SupplierStatement_NewPurchaseOrderRequested(
            object sender,
            EventArgs e)
        {
            if (sender is not ucSupplierStatement statement)
                return;

            OpenSupplierOrder(statement.CurrentSupplierID);
        }

        private void OpenSupplierStatement(int supplierID)
        {
            if (supplierID <= 0)
                return;

            var screen = GetOrCreateScreen(MenuScreen.SupplierStatement) as ucSupplierStatement;

            if (screen == null)
                return;

            screen.LoadSupplier(supplierID);

            ShowScreen(MenuScreen.SupplierStatement, screen);

            UpdateNavigationState(MenuScreen.SupplierStatement);
        }

        private void OpenSupplierOrder(int supplierID)
        {
            var screen = GetOrCreateScreen(MenuScreen.NewPurchaseOrder) as ucNewPurchaseOrder;

            if (screen == null)
                return;

            if (supplierID > 0)
                screen.SelectSupplier(supplierID);

            ShowScreen(MenuScreen.NewPurchaseOrder, screen);

            UpdateNavigationState(MenuScreen.NewPurchaseOrder);
        }

        #endregion


        #region Customer Navigation

        private void OpenCustomerStatement(int customerID)
        {
            if (customerID <= 0)
                return;

            var screen =
                GetOrCreateScreen(MenuScreen.CustomerStatement)
                as ucCustomerStatement;

            if (screen == null)
                return;

            screen.LoadCustomer(customerID);

            ShowScreen(MenuScreen.CustomerStatement, screen);

            UpdateNavigationState(
                MenuScreen.CustomerStatement);
        }


        private void OpenCustomerInvoice(int customerID)
        {
            if (customerID <= 0)
                return;

            /*
             * لو ucNewInvoice عندك فيها:
             *
             * LoadCustomer(customerID)
             *
             * استخدمها هنا.
             */

            var screen =
                GetOrCreateScreen(MenuScreen.NewInvoice)
                as ucNewInvoice;

            if (screen == null)
                return;

            //screen.(customerID);

            ShowScreen(MenuScreen.NewInvoice, screen);

            UpdateNavigationState(
                MenuScreen.NewInvoice);
        }


        private void OpenCustomerPayment(int customerID)
        {
            if (customerID <= 0)
                return;

            /*
             * هنا ضع طريقة فتح شاشة الدفعة
             * الخاصة بالعميل.
             *
             * مثال:
             *
             * var screen = new ucCustomerPayment(customerID);
             *
             * أو:
             *
             * screen.LoadCustomer(customerID);
             *
             * حسب تصميم الشاشة عندك.
             */

            SabraToast.Success(this, $"فتح دفعة للعميل رقم {customerID}");
        }


        private void OpenCustomerEdit(int customerID)
        {
            if (customerID <= 0)
                return;

            /*
             * هنا نفس الفكرة:
             *
             * شاشة تعديل العميل
             * تأخذ CustomerID.
             */

            SabraToast.Success(this, $"تعديل بيانات العميل رقم {customerID}");
        }

        #endregion


        #region Show Screen

        /// <summary>
        /// بتفتح الشاشة في تاب. لو التاب بتاعها مفتوح بالفعل بتختاره
        /// بدل ما تفتح نسخة تانية من نفس الشاشة.
        /// </summary>
        private void ShowScreen(MenuScreen menuScreen, SabraUserControl screen)
        {
            if (screen == null || _tabStrip == null)
                return;

            if (!_tabsByScreen.TryGetValue(menuScreen, out OpenTab tab))
            {
                tab = new OpenTab { Screen = menuScreen, Content = screen };

                Panel header = CreateTabHeader(tab, menuScreen.GetDisplayName());

                _tabsByScreen[menuScreen] = tab;
                _openTabs.Add(tab);

                _tabStrip.Controls.Add(header);

                LayoutTabs();
            }
            else
            {
                tab.Content = screen;
            }

            ActivateTab(tab);
        }

        #endregion


        #region Navigation UI

        private void UpdateNavigationState(MenuScreen screen)
        {
            if (ucMenue1 != null)
            {
                ucMenue1.SetActiveScreen(screen);
            }

            if (ucBottomBar1 != null)
            {
                string userName = GetLoggedInUserName();

                ucBottomBar1.UpdateBottomBarInfo(
                    screen,
                    userName);

                LoadZoomForUser(userName);
            }
        }

        #region الزووم

        private void LoadZoomForUser(string userName)
        {
            if (ucBottomBar1 == null || string.Equals(_zoomLoadedFor, userName, StringComparison.Ordinal))
                return;

            _zoomLoadedFor = userName;
            _zoomPercent = clsZoomStore.Get(userName);

            ucBottomBar1.SetZoom(_zoomPercent);
        }

        /// <summary>
        /// بيتنادى بعد ما المستخدم يسيب زرار الزووم. بيعيد بناء الشاشة المفتوحة
        /// بنسبة جديدة بدل ما يكبر الكنترولز في مكانها (التكبير المباشر بيجمع أخطاء تقريب).
        /// </summary>
        private void ApplyZoom(int percent)
        {
            percent = Math.Clamp(percent, clsZoomStore.Min, clsZoomStore.Max);

            // تغيير الزووم بيعيد بناء الشاشة، فأي إدخال مش متحفظ كان هيضيع.
            if (_currentScreen != null && clsUnsavedState.HasUnsavedInput(_currentScreen))
            {
                ucBottomBar1?.SetZoom(_zoomPercent);

                SabraToast.Warning(this, "احفظ أو اقفل الشاشة الأول، وبعدها غيّر الزووم.");

                return;
            }

            _zoomPercent = percent;

            clsZoomStore.Set(GetLoggedInUserName(), percent);

            // الزووم بيتطبق على كل التابات المفتوحة، مش على التاب الحالي بس:
            // قبل كده كل تاب كان بيفضل بنسبة مختلفة عن التاني.
            RebuildOpenTabsAtZoom();
        }

        /// <summary>بيعيد بناء كل التابات المفتوحة بالنسبة الجديدة.</summary>
        private void RebuildOpenTabsAtZoom()
        {
            if (_openTabs.Count == 0)
            {
                RebuildActiveScreenAtZoom();
                return;
            }

            MenuScreen current = _currentScreen == null
                ? MenuScreen.Main
                : (_openTabs.FirstOrDefault(t => ReferenceEquals(t.Content, _currentScreen))?.Screen ?? MenuScreen.Main);

            foreach (OpenTab tab in _openTabs.ToList())
            {
                _currentScreen = tab.Content;

                RebuildActiveScreenAtZoom();
            }

            // نرجع للتاب اللي المستخدم واقف عليه.
            if (_tabsByScreen.TryGetValue(current, out OpenTab active))
                ActivateTab(active);
        }

        private void RebuildActiveScreenAtZoom()
        {
            if (_currentScreen == null || _screenHost == null)
                return;

            OpenTab tab = _openTabs.FirstOrDefault(
                t => ReferenceEquals(t.Content, _currentScreen));

            if (tab == null)
                return;

            SabraUserControl fresh = CreateScreen(tab.Screen);

            if (fresh == null)
                return;

            ScaleForZoom(fresh);

            _screenHost.SuspendLayout();

            try
            {
                if (_screenHost.Controls.Contains(tab.Content))
                    _screenHost.Controls.Remove(tab.Content);

                _screenCache.Remove(tab.Screen);

                tab.Content.Dispose();

                WireScreenEvents(fresh);
                clsGridCopy.AttachAll(fresh);

                _screenCache[tab.Screen] = fresh;
                tab.Content = fresh;
                _currentScreen = fresh;

                fresh.Dock = DockStyle.Fill;
                fresh.Margin = new Padding(0);

                _screenHost.Controls.Add(fresh);
                fresh.BringToFront();
            }
            finally
            {
                _screenHost.ResumeLayout(true);
            }
        }

        /// <summary>بيكبّر جذر الشاشة بنسبة الزووم، والتخطيط بالمربعات بيعيد ترتيب نفسه بعدها.</summary>
        private void ScaleForZoom(SabraUserControl screen)
        {
            if (screen == null || Math.Abs(_zoomPercent - 100) < 1)
                return;

            float factor = _zoomPercent / 100f;

            screen.Scale(new SizeF(factor, factor));
        }

        #endregion

        private string GetLoggedInUserName()
        {
            if (clsAppSession.CurrentUser != null)
            {
                if (!string.IsNullOrWhiteSpace(
                    clsAppSession.CurrentUser.EmployeeName))
                {
                    return clsAppSession.CurrentUser.EmployeeName;
                }

                if (!string.IsNullOrWhiteSpace(
                    clsAppSession.CurrentUser.Username))
                {
                    return clsAppSession.CurrentUser.Username;
                }
            }

            return "المستخدم";
        }

        #endregion


        #region Form Closing

        protected override void OnFormClosed(FormClosedEventArgs e)
        {


            if (ucMenue1 != null)
            {
                ucMenue1.ScreenSelected -=
                    UcMenue1_ScreenSelected;
            }

            if (ucTopBar1 != null)
            {
                ucTopBar1.InventoryAlertsClicked -=
                    UcTopBar1_InventoryAlertsClicked;

                ucTopBar1.NewInvoiceClicked -=
                    UcTopBar1_NewInvoiceClicked;

                ucTopBar1.AddNewPartClicked -=
                    UcTopBar1_AddNewPartClicked;

                ucTopBar1.UserAvatarClicked -=
                    UcTopBar1_UserAvatarClicked;
            }


            foreach (SabraUserControl screen in _screenCache.Values)
            {
                if (screen == null)
                    continue;

                if (screen is ucInventoryAlerts inventoryAlerts)
                {
                    inventoryAlerts.CreatePurchaseOrderRequested -=
                        InventoryAlerts_CreatePurchaseOrderRequested;
                }

                if (screen is ucCustomers customers)
                {
                    customers.OpenScreenWithCustomerData -=
                        Customers_OpenScreenWithCustomerData;
                }

                screen.Dispose();
            }

            _screenCache.Clear();

            _currentScreen = null;

            if (_userMenu != null)
            {
                _userMenu.Dispose();
                _userMenu = null;
            }

            base.OnFormClosed(e);
        }

        #endregion
    }
}