using tdd.Domain;

namespace tdd.Application.Interfaces;

/// <summary>
/// Interface for customer data access operations. Think of this as the "contract" 
/// for how we interact with customer data.
/// 
/// Why interfaces are awesome:
/// - We can swap implementations without changing the code that uses them
/// - Easy to test - just mock this interface
/// - Follows dependency inversion - depend on abstractions, not concrete classes
/// 
/// In Clean Architecture, the interface lives here (Application layer) but 
/// the actual implementation goes in Infrastructure layer.
/// </summary>
public interface ICustomerRepository
{
    /// <summary>
    /// Gets all customers. Uses async so we don't block threads - keeps things snappy!
    /// </summary>
    Task<IEnumerable<Customer>> GetAllAsync();

    /// <summary>
    /// Gets one customer by their ID. Returns null if they don't exist.
    /// </summary>
    /// <param name="id">The customer's unique ID</param>
    Task<Customer?> GetByIdAsync(int id);

    /// <summary>
    /// Adds a new customer. In production, this would save to a database.
    /// </summary>
    /// <param name="customer">The customer to add</param>
    Task<Customer> AddAsync(Customer customer);

    /// <summary>
    /// Updates an existing customer. Customer needs to already exist first.
    /// </summary>
    /// <param name="customer">The customer with updated info</param>
    Task UpdateAsync(Customer customer);

    /// <summary>
    /// Deletes a customer by ID. In production, might want to do a "soft delete" 
    /// (mark as deleted) instead of actually removing it - helps with auditing.
    /// </summary>
    /// <param name="id">The customer's ID to delete</param>
    Task DeleteAsync(int id);

    /// <summary>
    /// Quick check to see if a customer exists. Useful before doing operations on them.
    /// </summary>
    /// <param name="id">The ID to check</param>
    Task<bool> ExistsAsync(int id);
}
