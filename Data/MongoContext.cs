using MongoDB.Driver;
using InvoiceReminder.Api.Models;

namespace InvoiceReminder.Api.Data;

public class MongoContext
{
    private readonly IMongoDatabase _database;

    public MongoContext(IConfiguration configuration)
    {
        var connectionString = configuration["MongoDb:ConnectionString"];
        var databaseName = configuration["MongoDb:Database"];

        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);
    }

    public IMongoCollection<Factura> Facturas => _database.GetCollection<Factura>("facturas");
}