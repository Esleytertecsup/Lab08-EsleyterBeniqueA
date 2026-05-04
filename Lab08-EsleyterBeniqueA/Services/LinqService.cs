using Lab08_EsleyterBeniqueA.Data;
using Lab08_EsleyterBeniqueA.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab08_EsleyterBeniqueA.Services;

public class LinqService : ILinqService
{
    private readonly ApplicationDbContext _context;

    public LinqService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Client>> GetClientsByNameAsync(string nombre)
    {
        return await _context.Clients
            .Where(c => c.Name.Contains(nombre))
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsAbovePriceAsync(decimal precio)
    {
        return await _context.Products
            .Where(p => p.Price > precio)
            .ToListAsync();
    }

    public async Task<IEnumerable<object>> GetOrderDetailsByOrderIdAsync(int orderId)
    {
        return await _context.Orderdetails
            .Where(od => od.Orderid == orderId)
            .Select(od => new
            {
                ProductName = od.Product.Name,
                od.Quantity
            })
            .ToListAsync<object>();
    }

    public async Task<int> GetTotalQuantityByOrderIdAsync(int orderId)
    {
        return await _context.Orderdetails
            .Where(od => od.Orderid == orderId)
            .Select(od => od.Quantity)
            .SumAsync();
    }

    public async Task<Product?> GetMostExpensiveProductAsync()
    {
        return await _context.Products
            .OrderByDescending(p => p.Price)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Order>> GetOrdersAfterDateAsync(DateTime fecha)
    {
        return await _context.Orders
            .Where(o => o.Orderdate > fecha)
            .ToListAsync();
    }

    public async Task<decimal> GetAveragePriceAsync()
    {
        return await _context.Products
            .Select(p => p.Price)
            .AverageAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsWithoutDescriptionAsync()
    {
        return await _context.Products
            .Where(p => string.IsNullOrEmpty(p.Description))
            .ToListAsync();
    }

    public async Task<object?> GetClientWithMostOrdersAsync()
    {
        return await _context.Orders
            .GroupBy(o => o.Clientid)
            .OrderByDescending(g => g.Count())
            .Select(g => new
            {
                ClientId = g.Key,
                TotalOrders = g.Count()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<object>> GetAllOrdersWithDetailsAsync()
    {
        return await _context.Orderdetails
            .Select(od => new
            {
                od.Orderid,
                ProductName = od.Product.Name,
                od.Quantity
            })
            .ToListAsync<object>();
    }

    public async Task<IEnumerable<object>> GetProductsByClientIdAsync(int clientId)
    {
        return await _context.Orders
            .Where(o => o.Clientid == clientId)
            .SelectMany(o => o.Orderdetails)
            .Select(od => new
            {
                ProductName = od.Product.Name
            })
            .ToListAsync<object>();
    }

    public async Task<IEnumerable<object>> GetClientsByProductIdAsync(int productId)
    {
        return await _context.Orderdetails
            .Where(od => od.Productid == productId)
            .Select(od => new
            {
                ClientName = od.Order.Client.Name
            })
            .ToListAsync<object>();
    }
}