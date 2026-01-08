using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Orders;

/// <summary>
/// Order status enum
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum OrderStatus
{
    Pending,
    InProgress,
    Completed,
    Cancelled
}
