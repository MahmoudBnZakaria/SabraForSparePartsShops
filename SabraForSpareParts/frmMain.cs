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

        // شريط التابات: كل شاشة بتتفتح بتاخد تاب، والتاب بيتقفل من علامة ✕ عليه.
        private TabControl _tabs;

        private readonly Dictionary<MenuScreen, TabPage> _tabPages
            = new Dictionary<MenuScreen, TabPage>();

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

            InitializeNavigation();
        }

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

            _tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.Yes,
                RightToLeftLayout = true,
                DrawMode = TabDrawMode.OwnerDrawFixed,
                SizeMode = TabSizeMode.Fixed,
                ItemSize = new Size(170, 36),
                Font = new Font("Cairo", 10F, FontStyle.Bold),
                Padding = new Point(14, 6)
            };

            _tabs.DrawItem += Tabs_DrawItem;
            _tabs.MouseDown += Tabs_MouseDown;

            pnlContent.Controls.Add(_tabs);
            _tabs.BringToFront();
        }

        private void Tabs_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _tabs.TabPages.Count)
                return;

            TabPage page = _tabs.TabPages[e.Index];
            Rectangle rect = _tabs.GetTabRect(e.Index);
            bool selected = _tabs.SelectedIndex == e.Index;

            using (var back = new SolidBrush(selected ? Color.CornflowerBlue : Color.Gainsboro))
                e.Graphics.FillRectangle(back, rect);

            Rectangle closeRect = GetTabCloseRect(rect);
            var textRect = new Rectangle(
                rect.X + 4,
                rect.Y,
                Math.Max(rect.Width - closeRect.Width - 8, 10),
                rect.Height);

            TextRenderer.DrawText(
                e.Graphics,
                page.Text,
                _tabs.Font,
                textRect,
                selected ? Color.White : Color.DimGray,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.RightToLeft);

            TextRenderer.DrawText(
                e.Graphics,
                "✕",
                _tabs.Font,
                closeRect,
                selected ? Color.White : Color.DimGray,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private static Rectangle GetTabCloseRect(Rectangle tabRect)
            => new Rectangle(tabRect.Left + 2, tabRect.Top + 2, 22, Math.Max(tabRect.Height - 4, 10));

        private void Tabs_MouseDown(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < _tabs.TabPages.Count; i++)
            {
                Rectangle rect = _tabs.GetTabRect(i);

                if (!rect.Contains(e.Location))
                    continue;

                // علامة ✕ بتقفل التاب، وكمان كليك بالعجلة في أي حتة من التاب.
                if (GetTabCloseRect(rect).Contains(e.Location) || e.Button == MouseButtons.Middle)
                {
                    if (_tabs.TabPages[i].Tag is MenuScreen menuScreen)
                        CloseTab(menuScreen);
                }

                return;
            }
        }

        private void CloseTab(MenuScreen menuScreen)
        {
            if (_tabs == null || !_tabPages.TryGetValue(menuScreen, out TabPage page))
                return;

            // شاشات إدخال ممكن يكون فيها شغل مش محفوظ.
            if (menuScreen == MenuScreen.NewInvoice ||
                menuScreen == MenuScreen.NewPurchaseOrder ||
                menuScreen == MenuScreen.AddPart)
            {
                DialogResult confirm = MessageBox.Show(
                    "هل تريد قفل التاب؟ أي بيانات مكتوبة فيه ومش محفوظة هتتفقد.",
                    "قفل التاب",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (confirm != DialogResult.Yes)
                    return;
            }

            _tabPages.Remove(menuScreen);

            if (_screenCache.TryGetValue(menuScreen, out SabraUserControl cached))
            {
                _screenCache.Remove(menuScreen);
                page.Controls.Remove(cached);
                cached.Dispose();
            }

            _tabs.TabPages.Remove(page);
            page.Dispose();

            _currentScreen = null;

            // لو قفل آخر تاب، بنفتح الرئيسية بدل ما تفضل الشاشة فاضية.
            if (_tabs.TabPages.Count == 0)
                LoadScreen(MenuScreen.Main);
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
                _userMenu = new ContextMenuStrip { RightToLeft = System.Windows.Forms.RightToLeft.Yes };

                var settingsItem = new ToolStripMenuItem("الإعدادات");
                settingsItem.Click += (_, _) => LoadScreen(MenuScreen.Settings);

                var logoutItem = new ToolStripMenuItem("تسجيل خروج");
                logoutItem.Click += (_, _) => RequestLogout();

                _userMenu.Items.Add(settingsItem);
                _userMenu.Items.Add(logoutItem);
            }

            var anchor = ucTopBar1 ?? (Control)this;

            _userMenu.Show(
                anchor,
                new System.Drawing.Point(Math.Max(anchor.Width - 40, 0), anchor.Height));
        }

        /// <summary>
        /// تسجيل خروج: بنقفل الشاشة الرئيسية بس، وشاشة الدخول بتظهر تاني
        /// بدل ما البرنامج كله يتقفل ويحتاج يتفتح من الأول.
        /// </summary>
        public void RequestLogout()
        {
            var confirm = MessageBox.Show(
                "هل تريد تسجيل الخروج؟\nأي شغل مش محفوظ هيتفقد.",
                "تسجيل الخروج",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (confirm != DialogResult.Yes)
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

            bool alreadyOpen = _tabPages.ContainsKey(screen);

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

            SabraUserControl newScreen = CreateScreen(screen);

            if (newScreen == null)
                return null;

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

            MessageBox.Show(
                $"فتح دفعة للعميل رقم {customerID}",
                "دفعة العميل",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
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

            MessageBox.Show(
                $"تعديل بيانات العميل رقم {customerID}",
                "تعديل العميل",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        #endregion


        #region Show Screen

        /// <summary>
        /// بتفتح الشاشة في تاب. لو التاب بتاعها مفتوح بالفعل بتختاره
        /// بدل ما تفتح نسخة تانية من نفس الشاشة.
        /// </summary>
        private void ShowScreen(MenuScreen menuScreen, SabraUserControl screen)
        {
            if (screen == null || _tabs == null)
                return;

            if (!_tabPages.TryGetValue(menuScreen, out TabPage page))
            {
                page = new TabPage(menuScreen.GetDisplayName())
                {
                    Tag = menuScreen,
                    BackColor = Color.White,
                    Padding = new Padding(0)
                };

                screen.Dock = DockStyle.Fill;
                screen.Margin = new Padding(0);

                page.Controls.Add(screen);

                _tabPages[menuScreen] = page;
                _tabs.TabPages.Add(page);
            }

            if (!ReferenceEquals(_tabs.SelectedTab, page))
                _tabs.SelectedTab = page;

            _currentScreen = screen;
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
            }
        }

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