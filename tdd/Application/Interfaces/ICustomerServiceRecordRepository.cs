using tdd.Domain;

namespace tdd.Application.Interfaces;

/// <summary>
/// Interface for customer service record data access. This defines how we interact 
/// with all those support tickets and customer interactions.
/// 
/// Why this is cool:
/// - Easy to mock for tests (just mock this interface)
/// - Can swap implementations (fake data now, database later)
/// - Business logic doesn't care HOW we store it, just WHAT we need
/// </summary>
public interface ICustomerServiceRecordRepository
{
    /// <summary>
    /// Gets all service records. Returns everything we've got!
    /// </summary>
    Task<IEnumerable<CustomerServiceRecord>> GetAllAsync();

    /// <summary>
    /// Gets one service record by ID. Returns null if it doesn't exist.
    /// </summary>
    /// <param name="id">The record's ID</param>
    Task<CustomerServiceRecord?> GetByIdAsync(int id);

    /// <summary>
    /// Gets all service records for a specific customer. Perfect for seeing 
    /// someone's complete support history.
    /// </summary>
    /// <param name="customerId">Which customer's records to get</param>
    Task<IEnumerable<CustomerServiceRecord>> GetByCustomerIdAsync(int customerId);

    /// <summary>
    /// Gets all service records related to a specific order. Super useful when 
    /// someone calls about "order #123" - you can see all the tickets about that order.
    /// </summary>
    /// <param name="orderId">Which order's records to get</param>
    Task<IEnumerable<CustomerServiceRecord>> GetByOrderIdAsync(int orderId);

    /// <summary>
    /// Adds a new service record. Someone just called support? This is where it goes.
    /// </summary>
    /// <param name="record">The service record to add</param>
    Task<CustomerServiceRecord> AddAsync(CustomerServiceRecord record);

    /// <summary>
    /// Updates an existing service record. Used when you update status, add resolution notes, etc.
    /// </summary>
    /// <param name="record">The record with updated info</param>
    Task UpdateAsync(CustomerServiceRecord record);

    /// <summary>
    /// Deletes a service record by ID.
    /// </summary>
    /// <param name="id">The record's ID to delete</param>
    Task DeleteAsync(int id);

    /// <summary>
    /// Quick check - does this record exist? Handy for validation.
    /// </summary>
    /// <param name="id">The ID to check</param>
    Task<bool> ExistsAsync(int id);
}
