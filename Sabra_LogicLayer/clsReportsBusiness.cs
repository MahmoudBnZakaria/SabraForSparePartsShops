using Sabra.DataLayer;
using Sabra.DataLayer.DataAccess;
using Sabra.DataLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sabra.LogicLayer
{
    /// <summary>
    /// قراءات التقارير.
    ///
    /// كل تقرير مالي أو مخزون بيتطلب نفس الصلاحية اللي الشاشة بتاعته بتتطلب،
    /// عشان الشاشة والمنطق يتفقوا على قاعدة واحدة (زي ما README بيقول).
    ///
    /// استثناء مقصود: الأرقام اللي شاشة الرئيسية بتعرضها مفتوحة لأي مستخدم داخل،
    /// لأن شاشة الرئيسية نفسها مفتوحة للكل في MenuPermissions. لو صاحب المحل
    /// عايز يخبّي الأرباح عن الكاشير، لازم تتغير شاشة الرئيسية كمان مش المنطق لوحده.
    /// </summary>
    public class clsReportsBusiness : clsBusinessBase
    {
        private readonly clsReportsDAL _reportsDAL = new clsReportsDAL();
        private readonly clsDashboardDAL _dashboardDAL = new clsDashboardDAL();

        private const string ReportsAction = "التقارير المالية";
        private const string SalesAction = "كشوف حساب العملاء";
        private const string PurchasesAction = "كشوف حساب الموردين";
        private const string TreasuryAction = "تقارير الخزنة";

        // ── الأرباح ─────────────────────────────────────────────
        public OperationResult<List<InvoiceProfitView>> GetInvoiceProfits(DateTime? from = null, DateTime? to = null) => Execute(()
            => PermissionFailure<List<InvoiceProfitView>>(Permission.Reports, ReportsAction)
               ?? OperationResult<List<InvoiceProfitView>>.Ok(_reportsDAL.GetInvoiceProfits(from, to)));

        /// <summary>أرقام أرباح: صلاحية التقارير. شاشة الرئيسية بتخفيها عن الكاشير كمان.</summary>
        public OperationResult<List<DailyProfitView>> GetDailyProfits(DateTime? from = null, DateTime? to = null) => Execute(()
            => PermissionFailure<List<DailyProfitView>>(Permission.Reports, ReportsAction)
               ?? OperationResult<List<DailyProfitView>>.Ok(_reportsDAL.GetDailyProfits(from, to)));

        public OperationResult<List<MonthlyProfitView>> GetMonthlyProfits(int? year = null) => Execute(()
            => PermissionFailure<List<MonthlyProfitView>>(Permission.Reports, ReportsAction)
               ?? OperationResult<List<MonthlyProfitView>>.Ok(_reportsDAL.GetMonthlyProfits(year)));

        public OperationResult<List<ProfitLossSummaryView>> GetProfitLoss(int? year = null) => Execute(()
            => PermissionFailure<List<ProfitLossSummaryView>>(Permission.Reports, ReportsAction)
               ?? OperationResult<List<ProfitLossSummaryView>>.Ok(_reportsDAL.GetProfitLoss(year)));

        // ── الخزنة ──────────────────────────────────────────────
        public OperationResult<List<DailyCashFlowView>> GetDailyCashFlow(DateTime? from = null, DateTime? to = null) => Execute(()
            => PermissionFailure<List<DailyCashFlowView>>(Permission.Treasury, TreasuryAction)
               ?? OperationResult<List<DailyCashFlowView>>.Ok(_reportsDAL.GetDailyCashFlow(from, to)));

        public OperationResult<TreasuryBalanceView> GetCurrentTreasuryBalance() => Execute(() =>
        {
            var denied = PermissionFailure<TreasuryBalanceView>(Permission.Treasury, TreasuryAction);
            if (denied != null) return denied;

            var balance = _reportsDAL.GetCurrentTreasuryBalance();
            return balance == null
                ? OperationResult<TreasuryBalanceView>.Fail("لا توجد حركات في الخزنة بعد.")
                : OperationResult<TreasuryBalanceView>.Ok(balance);
        });

        // ── المخزون ─────────────────────────────────────────────
        /// <summary>بتستخدمها شاشة تنبيهات المخزون ولوحة التحكم — تسجيل دخول بس.</summary>
        public OperationResult<List<LowStockView>> GetLowStockSuggestions() => Execute(()
            => PermissionFailure<List<LowStockView>>(Permission.None, "تنبيهات المخزون")
               ?? OperationResult<List<LowStockView>>.Ok(_reportsDAL.GetLowStockSuggestions()));

        /// <summary>تحليل مبيعات: صلاحية التقارير. شاشة الرئيسية بتخفيها عن الكاشير كمان.</summary>
        public OperationResult<List<TopSellingPartView>> GetTopSellingParts(int top = 10, DateTime? from = null, DateTime? to = null) => Execute(()
            => PermissionFailure<List<TopSellingPartView>>(Permission.Reports, ReportsAction)
               ?? OperationResult<List<TopSellingPartView>>.Ok(_reportsDAL.GetTopSellingParts(top <= 0 ? 10 : top, from, to)));

        public OperationResult<List<InventoryValuationView>> GetInventoryValuation() => Execute(()
            => PermissionFailure<List<InventoryValuationView>>(Permission.Reports, ReportsAction)
               ?? OperationResult<List<InventoryValuationView>>.Ok(_reportsDAL.GetInventoryValuation()));

        public OperationResult<List<DeadStockView>> GetDeadStock(int minDays = 90) => Execute(()
            => PermissionFailure<List<DeadStockView>>(Permission.Reports, ReportsAction)
               ?? OperationResult<List<DeadStockView>>.Ok(_reportsDAL.GetDeadStock(minDays <= 0 ? 90 : minDays)));

        public OperationResult<List<FastMovingStockView>> GetFastMovingStock() => Execute(()
            => PermissionFailure<List<FastMovingStockView>>(Permission.Reports, ReportsAction)
               ?? OperationResult<List<FastMovingStockView>>.Ok(_reportsDAL.GetFastMovingStock()));

        // ── العملاء والموردون ───────────────────────────────────
        public OperationResult<List<TopCustomerView>> GetTopCustomers(int top = 20) => Execute(()
            => PermissionFailure<List<TopCustomerView>>(Permission.Reports, ReportsAction)
               ?? OperationResult<List<TopCustomerView>>.Ok(_reportsDAL.GetTopCustomers(top <= 0 ? 20 : top)));

        public OperationResult<List<CustomersWithDebtView>> GetCustomersWithDebt() => Execute(()
            => PermissionFailure<List<CustomersWithDebtView>>(Permission.Reports, ReportsAction)
               ?? OperationResult<List<CustomersWithDebtView>>.Ok(_reportsDAL.GetCustomersWithDebt()));

        public OperationResult<List<CustomerStatementView>> GetCustomerStatement(int customerID, DateTime? from = null, DateTime? to = null) => Execute(()
            => PermissionFailure<List<CustomerStatementView>>(Permission.Sales, SalesAction)
               ?? OperationResult<List<CustomerStatementView>>.Ok(_reportsDAL.GetCustomerStatement(customerID, from, to)));

        public OperationResult<List<SupplierStatementView>> GetSupplierStatement(int supplierID) => Execute(()
            => PermissionFailure<List<SupplierStatementView>>(Permission.Purchases, PurchasesAction)
               ?? OperationResult<List<SupplierStatementView>>.Ok(_reportsDAL.GetSupplierStatement(supplierID)));

        public OperationResult<List<SupplierPerformanceView>> GetSupplierPerformance() => Execute(()
            => PermissionFailure<List<SupplierPerformanceView>>(Permission.Reports, ReportsAction)
               ?? OperationResult<List<SupplierPerformanceView>>.Ok(_reportsDAL.GetSupplierPerformance()));

        // ── الموظفون ────────────────────────────────────────────
        public OperationResult<List<EmployeePerformanceView>> GetEmployeePerformance() => Execute(()
            => PermissionFailure<List<EmployeePerformanceView>>(Permission.Reports, ReportsAction)
               ?? OperationResult<List<EmployeePerformanceView>>.Ok(_reportsDAL.GetEmployeePerformance()));

        public OperationResult<List<EmployeeFinancialSummaryView>> GetEmployeeFinancialSummary(int? employeeID = null) => Execute(()
            => PermissionFailure<List<EmployeeFinancialSummaryView>>(Permission.Reports, ReportsAction)
               ?? OperationResult<List<EmployeeFinancialSummaryView>>.Ok(_reportsDAL.GetEmployeeFinancialSummary(employeeID)));

        // ── لوحة التحكم ─────────────────────────────────────────
        public OperationResult<DashboardSummary> GetDashboardSummary(int topPartsCount = 5) => Execute(()
            => PermissionFailure<DashboardSummary>(Permission.None, "لوحة التحكم")
               ?? OperationResult<DashboardSummary>.Ok(_dashboardDAL.GetSummary(topPartsCount <= 0 ? 5 : topPartsCount)));
    }
}
