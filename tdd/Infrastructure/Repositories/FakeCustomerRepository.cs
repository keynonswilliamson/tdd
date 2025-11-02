using tdd.Application.Interfaces;
using tdd.Domain;

namespace tdd.Infrastructure.Repositories;

/// <summary>
/// Fake customer repository using in-memory storage. This is our "fake database" 
/// for development and testing - no actual database needed!
/// 
/// In Clean Architecture, this lives in Infrastructure layer because it deals with 
/// data persistence (even though it's fake for now).
/// 
/// When you're ready for a real database:
/// 1. Create a new implementation (like DbCustomerRepository using EF Core)
/// 2. Update Program.cs to use the new one
/// 3. Keep this one around for tests - it's super useful!
/// 
/// Why this approach is great:
/// - No database setup needed during development
/// - Super fast development - no DB setup, no migrations, just code!
/// - Easy to reset/test different scenarios
/// - Can be used in tests instead of setting up a real DB
/// </summary>
public class FakeCustomerRepository : ICustomerRepository
{
    // Our "database" - just a list in memory! 
    // Static so it persists across requests (simulates a database that doesn't reset).
    // In production, this would be a DbContext or database connection.
    private static readonly List<Customer> _customers = new()
    {
        // Some sample customers to start with. In TDD, you'd typically start empty 
        // and add what you need through tests, but having some sample data is nice for demos.
        new Customer
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            PhoneNumber = "555-0101",
            Address = "123 Main St, Anytown, ST 12345",
            CreatedAt = DateTime.UtcNow.AddDays(-30)
        },
        new Customer
        {
            Id = 2,
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane.smith@example.com",
            PhoneNumber = "555-0102",
            Address = "456 Oak Ave, Somewhere, ST 67890",
            CreatedAt = DateTime.UtcNow.AddDays(-20)
        },
        new Customer
        {
            Id = 3,
            FirstName = "Bob",
            LastName = "Johnson",
            Email = "bob.johnson@example.com",
            PhoneNumber = "555-0103",
            Address = "789 Pine Rd, Elsewhere, ST 11223",
            CreatedAt = DateTime.UtcNow.AddDays(-10)
        }
    };

    // Counter for generating IDs. In a real database, the DB would handle this 
    // automatically with auto-increment or sequences.
    private static int _nextId = 4;

    /// <summary>
    /// Gets all customers. Using Task.FromResult to simulate async behavior 
    /// with in-memory data. In a real database, this would be an actual async I/O operation.
    /// </summary>
    public Task<IEnumerable<Customer>> GetAllAsync()
    {
        // Return a copy so callers can't mess with our internal list.
        // In a real DB, queries return new instances anyway, so this matches that behavior.
        return Task.FromResult<IEnumerable<Customer>>(_customers.ToList());
    }

    /// <summary>
    /// Gets one customer by ID. Uses LINQ to find them, returns null if they don't exist.
    /// </summary>
    public Task<Customer?> GetByIdAsync(int id)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);
        return Task.FromResult(customer);
    }

    /// <summary>
    /// Adds a new customer. We assign an ID and add them to our list.
    /// In production, the database would generate the ID automatically.
    /// </summary>
    public Task<Customer> AddAsync(Customer customer)
    {
        // Simulate async by wrapping in Task. In production, this would be await _context.SaveChangesAsync().
        customer.Id = _nextId++;
        customer.CreatedAt = DateTime.UtcNow;
        _customers.Add(customer);
        
        return Task.FromResult(customer);
    }

    /// <summary>
    /// Updates an existing customer. We find them first, then update their properties 
    /// (but keep the ID - IDs shouldn't change!).
    /// </summary>
    public Task UpdateAsync(Customer customer)
    {
        var existingCustomer = _customers.FirstOrDefault(c => c.Id == customer.Id);
        
        if (existingCustomer != null)
        {
            // Update all the properties except ID (that stays the same).
            // In production with EF Core, you'd track the entity and call SaveChangesAsync().
            existingCustomer.FirstName = customer.FirstName;
            existingCustomer.LastName = customer.LastName;
            existingCustomer.Email = customer.Email;
            existingCustomer.PhoneNumber = customer.PhoneNumber;
            existingCustomer.Address = customer.Address;
        }
        
        return Task.CompletedTask;
    }

    /// <summary>
    /// Deletes a customer by ID. Just removes them from our list.
    /// </summary>
    public Task DeleteAsync(int id)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);
        if (customer != null)
        {
            _customers.Remove(customer);
        }
        
        return Task.CompletedTask;
    }

    /// <summary>
    /// Quick check - does this customer exist? Handy for validation.
    /// </summary>
    public Task<bool> ExistsAsync(int id)
    {
        return Task.FromResult(_customers.Any(c => c.Id == id));
    }
}
