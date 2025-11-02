namespace tdd.Domain;

/// <summary>
/// Represents an order in our system. Each order belongs to a customer and tracks 
/// the status, total, shipping info, etc. 
/// 
/// In Clean Architecture, this doesn't care about how we store it or display it - 
/// just the business concept of "an order".
/// </summary>
public class Order
{
    /// <summary>
    /// Unique ID for the order. In production, might want something more user-friendly 
    /// like "ORD-2025-001234" but this works for now.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Which customer placed this order - the foreign key connection.
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Navigation property so we can easily grab the full customer object from an order.
    /// Super convenient!
    /// </summary>
    public virtual Customer Customer { get; set; } = null!;

    /// <summary>
    /// Current status - like "Pending", "Shipped", "Delivered", etc.
    /// In production, this would probably be an enum for type safety, but string works fine for now.
    /// </summary>
    public string Status { get; set; } = "Pending";

    /// <summary>
    /// How much this order costs. In a more complex system, this would be calculated 
    /// from order items, but we're keeping it simple.
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// When the order was placed. Important for tracking and analytics.
    /// </summary>
    public DateTime OrderDate { get; set; }

    /// <summary>
    /// Where to ship this order - might be different from their default address 
    /// if it's a gift or they have multiple locations.
    /// </summary>
    public string? ShippingAddress { get; set; }

    /// <summary>
    /// Any special notes or instructions for this order. 
    /// "Leave at back door" kind of stuff.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// When this order record was created in our system. 
    /// Useful for auditing and tracking.
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
