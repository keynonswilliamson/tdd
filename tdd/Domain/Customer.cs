namespace tdd.Domain;

/// <summary>
/// Our main customer entity - the heart of the ordering system.
/// This is where all the customer data lives. In Clean Architecture terms, 
/// this sits at the core and doesn't know about databases or UI - it's just pure business concepts.
/// </summary>
public class Customer
{
    /// <summary>
    /// Unique ID for each customer. In a real app, the database would generate this automatically.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Customer's first name - pretty essential stuff!
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Customer's last name - also essential.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Email address - how we contact them and identify unique customers.
    /// Should probably be unique and validated in a production app.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Phone number - optional but super handy when they need help.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Where to send their orders - gotta know where stuff goes!
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// When they first joined our system. Useful for analytics and knowing how long they've been around.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// All the orders this customer has placed. This navigation property makes it easy 
    /// to grab a customer and see everything they've ordered.
    /// </summary>
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    /// <summary>
    /// All the customer service interactions for this customer. 
    /// Helps us track how many times they've reached out for help.
    /// </summary>
    public virtual ICollection<CustomerServiceRecord> CustomerServiceRecords { get; set; } = new List<CustomerServiceRecord>();

    /// <summary>
    /// Just combines first and last name - a handy computed property that lives in the domain.
    /// No need to do this string concatenation all over the place.
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";
}
