using MongoDB.Driver;
using InvoiceReminder.Api.Data;
using InvoiceReminder.Api.Models;

namespace InvoiceReminder.Api.Services;

public class FacturaService
{
    private readonly MongoContext _context;

    public FacturaService(MongoContext context)
    {
        _context = context;
    }

    public async Task<List<Factura>> GetFacturasAsync()
    {
        return await _context.Facturas.Find(_ => true).ToListAsync();
    }

    public async Task SeedDataAsync()
    {
        var count = await _context.Facturas.CountDocumentsAsync(_ => true);

        if (count == 0)
        {
            var facturasIniciales = new List<Factura>
            {
                new Factura
                {
                    ClienteEmail = "cliente1@email.com",
                    Estado = "primerrecordatorio",
                    Valor = 150.50
                },
                new Factura
                {
                    ClienteEmail = "cliente2@email.com",
                    Estado = "segundorecordatorio",
                    Valor = 320.75
                },
                new Factura
                {
                    ClienteEmail = "cliente3@email.com",
                    Estado = "primerrecordatorio",
                    Valor = 89.99
                }
            };

            await _context.Facturas.InsertManyAsync(facturasIniciales);
        }
    }
}