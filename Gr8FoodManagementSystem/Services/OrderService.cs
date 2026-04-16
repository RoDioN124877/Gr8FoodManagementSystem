using System.Data;
using Gr8FoodManagementSystem.Data;
using Gr8FoodManagementSystem.Models;

namespace Gr8FoodManagementSystem.Services;

public class OrderService
{
    private readonly OrderRepository _orderRepository;
    private readonly WalletRepository _walletRepository;

    public OrderService(OrderRepository orderRepository, WalletRepository walletRepository)
    {
        _orderRepository = orderRepository;
        _walletRepository = walletRepository;
    }

    public int PlaceOrder(int customerUserId, IEnumerable<CartItem> cartItems) => _orderRepository.CreateOrder(customerUserId, cartItems);

    public void CancelOrder(int orderId, int customerUserId) => _orderRepository.CancelOrder(orderId, customerUserId);

    public void UpdateOrderStatus(int orderId, int chefUserId, string newStatus) => _orderRepository.UpdateOrderStatus(orderId, chefUserId, newStatus);

    public DataTable GetOrdersForChef() => _orderRepository.GetOrdersForChef();

    public DataTable GetOrdersForCustomer(int customerUserId) => _orderRepository.GetOrdersForCustomer(customerUserId);

    public decimal GetWalletBalance(int customerUserId) => _walletRepository.GetWalletBalance(customerUserId);
}
