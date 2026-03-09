using Microsoft.AspNetCore.Mvc;
using InvoiceReminder.Api.Models;
using InvoiceReminder.Api.Services;

namespace InvoiceReminder.Api.Controllers;

[ApiController]
[Route("facturas")]
public class FacturasController : ControllerBase
{
    private readonly FacturaService _facturaService;

    public FacturasController(FacturaService facturaService)
    {
        _facturaService = facturaService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Factura>>> GetFacturas()
    {
        try
        {
            var facturas = await _facturaService.GetFacturasAsync();
            return Ok(facturas);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error al obtener las facturas", error = ex.Message });
        }
    }
}