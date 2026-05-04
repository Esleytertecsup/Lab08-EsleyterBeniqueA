using Lab08_EsleyterBeniqueA.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab08_EsleyterBeniqueA.Controllers;

[ApiController]
[Route("api/esleyter/[controller]")]
public class LinqController : ControllerBase
{
    private readonly ILinqService _linqService;

    public LinqController(ILinqService linqService)
    {
        _linqService = linqService;
    }

    // Ejercicio 1
    [HttpGet("clientes/nombre/{nombre}")]
    public async Task<IActionResult> GetClientesPorNombre(string nombre)
    {
        var result = await _linqService.GetClientsByNameAsync(nombre);
        return Ok(result);
    }

    // Ejercicio 2
    [HttpGet("productos/precio-mayor/{precio}")]
    public async Task<IActionResult> GetProductosPorPrecio(decimal precio)
    {
        var result = await _linqService.GetProductsAbovePriceAsync(precio);
        return Ok(result);
    }

    // Ejercicio 3
    [HttpGet("ordenes/{orderId}/detalle")]
    public async Task<IActionResult> GetDetalleOrden(int orderId)
    {
        var result = await _linqService.GetOrderDetailsByOrderIdAsync(orderId);
        return Ok(result);
    }

    // Ejercicio 4
    [HttpGet("ordenes/{orderId}/cantidad-total")]
    public async Task<IActionResult> GetCantidadTotalOrden(int orderId)
    {
        var result = await _linqService.GetTotalQuantityByOrderIdAsync(orderId);
        return Ok(new { OrderId = orderId, TotalQuantity = result });
    }

    // Ejercicio 5
    [HttpGet("productos/mas-caro")]
    public async Task<IActionResult> GetProductoMasCaro()
    {
        var result = await _linqService.GetMostExpensiveProductAsync();
        return Ok(result);
    }

    // Ejercicio 6
    [HttpGet("ordenes/despues-de/{fecha}")]
    public async Task<IActionResult> GetOrdenesDespuesDeFecha(DateTime fecha)
    {
        var result = await _linqService.GetOrdersAfterDateAsync(fecha);
        return Ok(result);
    }

    // Ejercicio 7
    [HttpGet("productos/precio-promedio")]
    public async Task<IActionResult> GetPrecioPromedio()
    {
        var result = await _linqService.GetAveragePriceAsync();
        return Ok(new { AveragePrice = result });
    }

    // Ejercicio 8
    [HttpGet("productos/sin-descripcion")]
    public async Task<IActionResult> GetProductosSinDescripcion()
    {
        var result = await _linqService.GetProductsWithoutDescriptionAsync();
        return Ok(result);
    }

    // Ejercicio 9
    [HttpGet("clientes/mas-pedidos")]
    public async Task<IActionResult> GetClienteConMasPedidos()
    {
        var result = await _linqService.GetClientWithMostOrdersAsync();
        return Ok(result);
    }

    // Ejercicio 10
    [HttpGet("ordenes/todas-con-detalle")]
    public async Task<IActionResult> GetTodasOrdenesConDetalle()
    {
        var result = await _linqService.GetAllOrdersWithDetailsAsync();
        return Ok(result);
    }

    // Ejercicio 11
    [HttpGet("clientes/{clientId}/productos")]
    public async Task<IActionResult> GetProductosPorCliente(int clientId)
    {
        var result = await _linqService.GetProductsByClientIdAsync(clientId);
        return Ok(result);
    }

    // Ejercicio 12
    [HttpGet("productos/{productId}/clientes")]
    public async Task<IActionResult> GetClientesPorProducto(int productId)
    {
        var result = await _linqService.GetClientsByProductIdAsync(productId);
        return Ok(result);
    }
}