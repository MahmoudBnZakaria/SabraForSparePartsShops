using FontAwesome.Sharp;
using Sabra.LogicLayer;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SabraForSpareParts
{
    public partial class ucMenue : SabraUserControl
    {
        private static readonly Color NormalBg = clsTheme.Navy;
        private static readonly Color ActiveBg = clsTheme.Primary;

        private Dictionary<MenuScreen, SabraButton> _screenButtons;

        private Dictionary<SabraLabel, SabraButton[]> _sectionMap;

        private SabraButton _activeButton;

        /// <summary>
        /// بتخفي أزرار الشاشات اللي مش مطابقة لكلمة البحث، والعناوين اللي مبقى تحتها حاجة ظاهرة.
        /// </summary>
        /// <summary>ارتفاع يكفي النص الحالي للّيبل، بحد أدنى الارتفاع المعتاد.</summary>
        private static int TextHeightFor(Label label, int minimum)
        {
            if (label == null || string.IsNullOrEmpty(label.Text))
                return minimum;

            int measured = TextRenderer.MeasureText(label.Text, label.Font).Height + 8;

            return Math.Max(minimum, measured);
        }

        private void FilterMenu(string term, TableLayoutPanel table)
        {
            if (table == null)
                return;

            bool filtering = !string.IsNullOrWhiteSpace(term);

            var controls = table.Controls.Cast<Control>().ToList();

            foreach (Control control in controls)
            {
                if (control is SabraLabel)
                    continue;

                bool matches = !filtering ||
                    (control.Text ?? string.Empty).IndexOf(term.Trim(), StringComparison.OrdinalIgnoreCase) >= 0;

                control.Visible = matches;
            }

            // العنوان يظهر بس لو تحته زرار ظاهر.
            for (int i = 0; i < controls.Count; i++)
            {
                if (!(controls[i] is SabraLabel header))
                    continue;

                bool anyVisible = false;

                for (int j = i + 1; j < controls.Count && !(controls[j] is SabraLabel); j++)
                {
                    if (controls[j].Visible)
                    {
                        anyVisible = true;
                        break;
                    }
                }

                header.Visible = !filtering || anyVisible;
            }
        }

        /// <summary>
        /// Event that's raised when a menu screen is selected.
        /// The parent form (frmMain) listens to this event and decides which screen to open.
        /// </summary>
        public event EventHandler<MenuScreenSelectedEventArgs> ScreenSelected;

        public ucMenue()
        {
            InitializeComponent();

            BuildLayout();

            BuildMaps();
            ApplyPermissions(MenuPermissions.AllowedScreens());
            SetActiveButton(MenuScreen.Main);   // Set the default active button to Main
        }

        private void BuildMaps()
        {
            _screenButtons = new Dictionary<MenuScreen, SabraButton>
            {
                { MenuScreen.Main, btnMainScreen },
                { MenuScreen.InventoryList, btnInventoryListScreen },
                { MenuScreen.AddPart, btnAddPartScreen },
                { MenuScreen.InventoryAlerts, btnInventroyAlertsScreen },
                { MenuScreen.CarCompatibility, btnCarCompatibilityScreen },
                { MenuScreen.InventoryTransaction, btnInventoryTransactionScreen },
                { MenuScreen.NewInvoice, btnNewInvoice },
                { MenuScreen.InvoicesList, btnInvoicesListScreen },
                { MenuScreen.Returns, btnReturnsScreen },
                { MenuScreen.NewPurchaseOrder, btnNewPurchaseOrderScreen },
                { MenuScreen.PurchaseOrdersList, btnPurchaseOrdersListScreen },
                { MenuScreen.ReceiveGoods, btnReceiveGoodsScreen },
                { MenuScreen.Customers, btnCustomersScreen },
                { MenuScreen.CustomerStatement, btnCustomerStatementScreen },
                { MenuScreen.Suppliers, btnSuppliersScreen },
                { MenuScreen.SupplierStatement, btnSupplierStatementScreen },
                { MenuScreen.Treasury, btnTreasury },
                { MenuScreen.Expenses, btnExpensesScreen },
                { MenuScreen.Salaries, btnSalariesScreen },
                { MenuScreen.Advances, btnAdvancesScreen },
                { MenuScreen.Reports, btnReportesScreen },
                { MenuScreen.CashFlow, btnCashFlowScreen },
                { MenuScreen.Employees, btnEmployeesScreen },
                { MenuScreen.Users, btnUsersScreen },
                { MenuScreen.Settings, btnSettingsScreen },
                { MenuScreen.Backup, btnBackupScreen },
                { MenuScreen.ActivityLog, btnActvityScreenScreen },
            };

            _sectionMap = new Dictionary<SabraLabel, SabraButton[]>
            {
                { lblGeneral, new[] { btnMainScreen } },
                { lblInventory, new[] { btnInventoryListScreen, btnAddPartScreen, btnInventroyAlertsScreen, btnCarCompatibilityScreen, btnInventoryTransactionScreen } },
                { lblSales, new[] { btnNewInvoice, btnInvoicesListScreen, btnReturnsScreen } },
                { lblPurchases, new[] { btnNewPurchaseOrderScreen, btnPurchaseOrdersListScreen, btnReceiveGoodsScreen } },
                { lblSuppliersAndCustomers, new[] { btnCustomersScreen, btnCustomerStatementScreen, btnSuppliersScreen, btnSupplierStatementScreen } },
                { lblFinancial, new[] { btnTreasury, btnExpensesScreen, btnSalariesScreen, btnAdvancesScreen, btnReportesScreen, btnCashFlowScreen } },
                { lblSystem, new[] { btnEmployeesScreen, btnUsersScreen, btnSettingsScreen, btnBackupScreen, btnActvityScreenScreen } },
            };

        }

        /// <summary>
        /// القائمة كلها تخطيط مش إحداثيات: بانل جذري بيملأ الأب، جواه جدول عمود واحد
        /// صفوفه AutoSize، وكل زرار Dock=Fill فبياخد عرض القائمة تلقائي.
        /// السكرول على البانل الأب مش على الجدول.
        /// </summary>
        private void BuildLayout()
        {
            var ordered = new Control[]
            {
                lblGeneral, btnMainScreen,
                lblInventory, btnInventoryListScreen, btnAddPartScreen, btnInventroyAlertsScreen,
                btnCarCompatibilityScreen, btnInventoryTransactionScreen,
                lblSales, btnNewInvoice, btnInvoicesListScreen, btnReturnsScreen,
                lblPurchases, btnNewPurchaseOrderScreen, btnPurchaseOrdersListScreen, btnReceiveGoodsScreen,
                lblSuppliersAndCustomers, btnCustomersScreen, btnCustomerStatementScreen,
                btnSuppliersScreen, btnSupplierStatementScreen,
                lblFinancial, btnTreasury, btnExpensesScreen, btnSalariesScreen, btnAdvancesScreen,
                btnReportesScreen, btnCashFlowScreen,
                lblSystem, btnEmployeesScreen, btnUsersScreen, btnSettingsScreen, btnBackupScreen,
                btnActvityScreenScreen
            };

            // نشيل الجدول القديم بعد ما نفك الكنترولز منه
            var oldTable = sabraTableLayoutPanel1;

            if (oldTable != null)
            {
                oldTable.Controls.Clear();
                Controls.Remove(oldTable);
                oldTable.Dispose();
                sabraTableLayoutPanel1 = null;
            }

            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.Transparent
            };

            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0, 8, 0, 8),
                BackColor = Color.Transparent
            };

            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            int row = 0;

            foreach (Control control in ordered)
            {
                if (control == null)
                    continue;

                bool isHeader = control is SabraLabel;

                control.Dock = DockStyle.Fill;
                control.Margin = isHeader
                    ? new Padding(12, 14, 12, 4)
                    : new Padding(8, 3, 8, 3);

                // الارتفاع بقى من محتوى العنصر مش رقم ثابت: النص الطويل أو
                // الخط الأكبر على شاشة عالية الـDPI كان بيتقص جوه ٢٨/٤٤.
                if (control is Label label)
                {
                    label.AutoSize = false;
                    label.Height = TextHeightFor(label, isHeader ? 28 : 40);
                }
                else
                {
                    control.Height = isHeader ? 28 : 40;
                }

                table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                clsTableLayoutSafe.Place(table, control, 0, row);

                row++;
            }

            table.RowCount = row;

            // خانة بحث فوق القايمة: ٢٧ زرار + ٧ عناوين = قايمة طويلة، فالبحث بيوصل بسرعة.
            var search = new SabraTextBox
            {
                Dock = DockStyle.Top,
                Height = 42,
                Margin = new Padding(8, 8, 8, 8),
                PlaceholderText = "ابحث عن شاشة...",
                TabIndex = 0
            };

            search.TextChanged += (_, _) => FilterMenu(search.Text, table);

            var searchHost = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                Padding = new Padding(8, 6, 8, 6),
                BackColor = Color.Transparent
            };

            searchHost.Controls.Add(search);

            scroll.Controls.Add(table);
            scroll.Controls.Add(searchHost);

            // الفوتر (رقم الإصدار) بيتثبت تحت ومش بيسكرول مع القائمة.
            var footer = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),

                // هامش صغير من الناحيتين عشان رقم الإصدار مايلزقش في حافة السايدبار.
                Padding = new Padding(12, 0, 12, 0),
                BackColor = Color.Transparent
            };

            if (lblVersion != null)
            {
                lblVersion.Dock = DockStyle.Fill;
                lblVersion.Margin = new Padding(0);
                footer.Controls.Add(lblVersion);
            }

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = Color.Transparent
            };

            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));

            clsTableLayoutSafe.Place(root, scroll, 0, 0);
            clsTableLayoutSafe.Place(root, footer, 0, 1);

            Controls.Add(root);
        }


        // ========================================================
        //                      Permissions
        // ========================================================

        public void ApplyPermissions(IEnumerable<MenuScreen> allowedScreens)
        {
            var allowed = new HashSet<MenuScreen>(allowedScreens ?? Enumerable.Empty<MenuScreen>());

            foreach (var kvp in _screenButtons)
                kvp.Value.Visible = allowed.Contains(kvp.Key);

            foreach (var section in _sectionMap)
                section.Key.Visible = section.Value.Any(b => b.Visible);

            UpdateRowsVisibility();
        }

        /// <summary>
        /// الصفوف AutoSize، فالكنترول المخفي صفه بيتقفل لوحده. مش محتاجين نلمس
        /// ارتفاعات الصفوف زي الأول، بس بنعيد التخطيط.
        /// </summary>
        private void UpdateRowsVisibility()
        {
            SuspendLayout();
            PerformLayout();
            ResumeLayout(true);
        }







        // ========================================================
        //                   Active Button Handling 
        // ========================================================

        /// <summary>
        /// a method to set the active screen from outside the control.
        /// This will change the active button's appearance and raise the ScreenSelected event.
        /// </summary>


        // The Entry Of the Menu Control to set the active screen from outside
        public void SetActiveScreen(MenuScreen screen)
        {
            SetActiveButton(screen);
        }


        // To handle the active button color change when a screen is selected
        private void SetActiveButton(MenuScreen screen)
        {
            // reset the previous active button's appearance
            if (_activeButton != null)
            {
                _activeButton.NormalColor = NormalBg;
                _activeButton.ForeColor = clsTheme.Surface;
                _activeButton.IconColor = clsTheme.Surface;
            }

            // activate the new button's appearance
            if (_screenButtons.TryGetValue(screen, out var button))
            {
                button.NormalColor = ActiveBg;
                button.ForeColor = clsTheme.Surface;
                button.IconColor = clsTheme.Surface;
                _activeButton = button;
            }
        }





        // ========================================================
        //                    button click events
        // ========================================================

        private void RaiseScreenSelected(MenuScreen screen)
        {
            SetActiveButton(screen);   
            ScreenSelected?.Invoke(this, new MenuScreenSelectedEventArgs(screen));
        }

        private void btnMainScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.Main);
        private void btnInventoryListScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.InventoryList);
        private void btnAddPartScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.AddPart);
        private void btnInventroyAlertsScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.InventoryAlerts);
        private void btnCarCompatibilityScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.CarCompatibility);
        private void btnInventoryTransactionScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.InventoryTransaction);
        private void btnNewInvoice_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.NewInvoice);
        private void btnInvoicesListScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.InvoicesList);
        private void btnReturnsScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.Returns);
        private void btnNewPurchaseOrderScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.NewPurchaseOrder);
        private void btnPurchaseOrdersListScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.PurchaseOrdersList);
        private void btnReceiveGoodsScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.ReceiveGoods);
        private void btnCustomersScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.Customers);
        private void btnCustomerStatementScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.CustomerStatement);
        private void btnSuppliersScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.Suppliers);
        private void btnSupplierStatementScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.SupplierStatement);
        private void btnTreasury_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.Treasury);
        private void btnExpensesScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.Expenses);
        private void btnSalariesScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.Salaries);
        private void btnAdvancesScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.Advances);
        private void btnReportesScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.Reports);
        private void btnCashFlowScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.CashFlow);
        private void btnEmployeesScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.Employees);
        private void btnUsersScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.Users);
        private void btnSettingsScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.Settings);
        private void btnBackupScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.Backup);
        private void btnActvityScreenScreen_Click(object sender, EventArgs e) => RaiseScreenSelected(MenuScreen.ActivityLog);
    }
}