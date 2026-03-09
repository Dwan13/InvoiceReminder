using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace InvoiceReminder.Api.Models;

public class Factura
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("clienteEmail")]
    public string ClienteEmail { get; set; } = string.Empty;

    [BsonElement("estado")]
    public string Estado { get; set; } = string.Empty;

    [BsonElement("valor")]
    public double Valor { get; set; }
}           