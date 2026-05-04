using Lab08_EsleyterBeniqueA.Models;

namespace Lab08_EsleyterBeniqueA.Services;

public interface ILinqService
{
    Task<IEnumerable<Client>> GetClientsByNameAsync(string nombre);
    Task<IEnumerable<Product>> GetProductsAbovePriceAsync(decimal precio);
    Task<IEnumerable<object>> GetOrderDetailsByOrderIdAsync(int orderId);
    Task<int> GetTotalQuantityByOrderIdAsync(int orderId);
    Task<Product?> GetMostExpensiveProductAsync();
    Task<IEnumerable<Order>> GetOrdersAfterDateAsync(DateTime fecha);
    Task<decimal> GetAveragePriceAsync();
    Task<IEnumerable<Product>> GetProductsWithoutDescriptionAsync();
    Task<object?> GetClientWithMostOrdersAsync();
    Task<IEnumerable<object>> GetAllOrdersWithDetailsAsync();
    Task<IEnumerable<object>> GetProductsByClientIdAsync(int clientId);
    Task<IEnumerable<object>> GetClientsByProductIdAsync(int productId);
}