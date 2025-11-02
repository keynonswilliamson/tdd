namespace tdd.Domain;

/// <summary>
/// Tracks all customer service interactions - complaints, questions, refunds, tech support, etc.
/// 
/// This is pure domain - it just knows about "a customer service record" and doesn't care 
/// about how we store it or show it in the UI.
/// </summary>
public class CustomerServiceRecord
{
    /// <summary>
    /// Unique ID for each service record.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Which customer this is about - the foreign key.
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Navigation property - easy way to get the full customer from a service record.
    /// </summary>
    public virtual Customer Customer { get; set; } = null!;

    /// <summary>
    /// Optional - if this service record is about a specific order, we link it here.
    /// Helps when someone calls about "order #123" - we can see all related tickets.
    /// </summary>
    public int? OrderId { get; set; }

    /// <summary>
    /// Navigation property to the related order (if there is one).
    /// </summary>
    public virtual Order? Order { get; set; }

    /// <summary>
    /// What kind of interaction is this? Like "Complaint", "Question", "Refund Request", etc.
    /// Helps categorize and analyze support patterns.
    /// </summary>
    public string RecordType { get; set; } = "Inquiry";

    /// <summary>
    /// Quick summary of what the issue is - like "Order delayed" or "Product question".
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// The full story - what the customer is asking about or complaining about.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Current status - "Open", "In Progress", "Resolved", "Closed", etc.
    /// Tracks where we are in the support lifecycle.
    /// </summary>
    public string Status { get; set; } = "Open";

    /// <summary>
    /// How we fixed it (if we did). Super important for knowledge management - 
    /// next time someone has the same issue, we know what worked.
    /// </summary>
    public string? Resolution { get; set; }

    /// <summary>
    /// When the customer first reached out. Helps us track response times.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last time we updated this record. Useful for tracking when things change.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// When we actually resolved the issue. Helps measure how long it took us to fix things.
    /// </summary>
    public DateTime? ResolvedAt { get; set; }
}
