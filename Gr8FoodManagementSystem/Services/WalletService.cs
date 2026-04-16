using Gr8FoodManagementSystem.Data;

namespace Gr8FoodManagementSystem.Services;

public class WalletService
{
    private readonly WalletRepository _walletRepository;

    public WalletService(WalletRepository walletRepository)
    {
        _walletRepository = walletRepository;
    }

    public decimal GetWalletBalance(int customerUserId) => _walletRepository.GetWalletBalance(customerUserId);

    public decimal TopUpWallet(int customerUserId, decimal amount) => _walletRepository.TopUpWallet(customerUserId, amount);
}
