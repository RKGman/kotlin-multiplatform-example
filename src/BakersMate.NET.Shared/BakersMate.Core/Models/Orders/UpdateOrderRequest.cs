using System;
using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Orders;

/// <summary>
/// Request model for updating an existing order
/// </summary>
public class UpdateOrderRequest
{
    /// <summary>
    /// Customer name
    /// </summary>
    [JsonPropertyName("customerName")]
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>
    /// Product being ordered
    /// </summary>
    [JsonPropertyName("productName")]
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// Quantity ordered
    /// </summary>
    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }

    /// <summary>
    /// Due date for the order
    /// </summary>
    [JsonPropertyName("dueDate")]
    public DateTime DueDate { get; set; }
}
