using System.Data;
using Gr8FoodManagementSystem.Data;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Services;

public class ReportService
{
    private readonly ReportRepository _reportRepository;
    private readonly UserRepository _userRepository;
    private readonly CategoryRepository _categoryRepository;

    public ReportService(ReportRepository reportRepository, UserRepository userRepository, CategoryRepository categoryRepository)
    {
        _reportRepository = reportRepository;
        _userRepository = userRepository;
        _categoryRepository = categoryRepository;
    }

    public DataTable GetSalesReport(int month, int year, int categoryId, int chefUserId) => _reportRepository.GetSalesReport(month, year, categoryId, chefUserId);

    public decimal GetTotalSales(int month, int year, int categoryId, int chefUserId)
    {
        var table = GetSalesReport(month, year, categoryId, chefUserId);
        return table.AsEnumerable().Sum(row => row.Field<decimal>("LineTotal"));
    }

    public DataTable GetWalletReport(int customerUserId, int month, int year) => _reportRepository.GetWalletReport(customerUserId, month, year);

    public (decimal TopUp, decimal Payment, decimal Refund) GetWalletSummary(int customerUserId, int month, int year)
    {
        var table = GetWalletReport(customerUserId, month, year);
        decimal topUp = 0;
        decimal payment = 0;
        decimal refund = 0;

        foreach (DataRow row in table.Rows)
        {
            var type = row.Field<string>("TransactionType") ?? string.Empty;
            var amount = row.Field<decimal>("Amount");

            switch (type)
            {
                case ApplicationConstants.WalletTransactionTypes.TopUp:
                    topUp += amount;
                    break;
                case ApplicationConstants.WalletTransactionTypes.Payment:
                    payment += amount;
                    break;
                case ApplicationConstants.WalletTransactionTypes.Refund:
                    refund += amount;
                    break;
            }
        }

        return (topUp, payment, refund);
    }

    public DataTable GetChefs() => _userRepository.GetUsersByRole(ApplicationConstants.Roles.Chef);

    public DataTable GetCustomers() => _userRepository.GetUsersByRole(ApplicationConstants.Roles.Customer);

    public DataTable GetCategories() => _categoryRepository.GetCategories();
}
