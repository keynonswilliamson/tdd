using tdd.Domain;

namespace tdd.Application.Services;

/// <summary>
/// Service interface for customer business operations.
/// This interface defines the application use cases for customers.
/// 
/// In Clean Architecture:
/// - Services contain business logic and orchestrate operations
/// - They use repositories for data access (but don't know how data is stored)
/// - They can coordinate multiple repositories and enforce business rules
/// 
/// Benefits:
/// - Separates business logic from data access
/// - Makes business operations testable
/// - Provides a clear API for the presentation layer (Razor Pages)
/// </summary>
public interface ICustomerService
{
    /// <summary>
    /// Retrieves all customers asynchronously.
    /// </summary>
    Task<IEnumerable<Customer>> GetAllCustomersAsync();

    /// <summary>
    /// Retrieves a customer by ID asynchronously.
    /// </summary>
    /// <param name="id">The unique identifier of the customer</param>
    Task<Customer?> GetCustomerByIdAsync(int id);

    /// <summary>
    /// Creates a new customer asynchronously.
    /// May include validation and business rule enforcement.
    /// </summary>
    /// <param name="customer">The customer entity to create</param>
    Task<Customer> CreateCustomerAsync(Customer customer);

    /// <summary>
    /// Updates an existing customer asynchronously.
    /// </summary>
    /// <param name="customer">The customer entity with updated information</param>
    Task UpdateCustomerAsync(Customer customer);

    /// <summary>
    /// Deletes a customer by ID asynchronously.
    /// May include business rules (e.g., cannot delete customer with active orders).
    /// </summary>
    /// <param name="id">The unique identifier of the customer to delete</param>
    Task DeleteCustomerAsync(int id);
}

