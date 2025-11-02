using tdd.Domain;

namespace tdd.Application.Services;

/// <summary>
/// Service interface for customer service record business operations.
/// Defines use cases for managing customer service interactions.
/// </summary>
public interface ICustomerServiceRecordService
{
    /// <summary>
    /// Retrieves all customer service records asynchronously.
    /// </summary>
    Task<IEnumerable<CustomerServiceRecord>> GetAllRecordsAsync();

    /// <summary>
    /// Retrieves a service record by ID asynchronously.
    /// </summary>
    /// <param name="id">The unique identifier of the service record</param>
    Task<CustomerServiceRecord?> GetRecordByIdAsync(int id);

    /// <summary>
    /// Retrieves all service records for a specific customer asynchronously.
    /// </summary>
    /// <param name="customerId">The unique identifier of the customer</param>
    Task<IEnumerable<CustomerServiceRecord>> GetRecordsByCustomerIdAsync(int customerId);

    /// <summary>
    /// Retrieves all service records related to a specific order asynchronously.
    /// </summary>
    /// <param name="orderId">The unique identifier of the order</param>
    Task<IEnumerable<CustomerServiceRecord>> GetRecordsByOrderIdAsync(int orderId);

    /// <summary>
    /// Creates a new customer service record asynchronously.
    /// </summary>
    /// <param name="record">The service record entity to create</param>
    Task<CustomerServiceRecord> CreateRecordAsync(CustomerServiceRecord record);

    /// <summary>
    /// Updates an existing customer service record asynchronously.
    /// </summary>
    /// <param name="record">The service record entity with updated information</param>
    Task UpdateRecordAsync(CustomerServiceRecord record);

    /// <summary>
    /// Deletes a customer service record by ID asynchronously.
    /// </summary>
    /// <param name="id">The unique identifier of the service record to delete</param>
    Task DeleteRecordAsync(int id);
}

