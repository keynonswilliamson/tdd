using tdd.Domain;

namespace tdd.Application.Interfaces;

/// <summary>
/// Interface for order data access. This is how we interact with order data - 
/// whether it's from fake in-memory storage or a real database.
/// 
/// The interface lives in Application layer (where we define what we need),
/// but the actual implementation goes in Infrastructure layer.
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Gets all orders. Async keeps things from blocking - better performance!
    /// </summary>
    Task<IEnumerable<Order>> GetAllAsync();

    /// <summary>
    /// Gets one order by ID. Returns null if it doesn't exist.
    /// </summary>
    /// <param name="id">The order's ID</param>
    Task<Order?> GetByIdAsync(int id);

    /// <summary>
    /// Gets all orders for a specific customer. Super useful when you want 
    /// to see someone's order history.
    /// </summary>
    /// <param name="customerId">Which customer's orders to get</param>
    Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId);

    /// <summary>
    /// Adds a new order. In production, we'd wrap this in a transaction and do validation.
    /// </summary>
    /// <param name="order">The order to add</param>
    Task<Order> AddAsync(Order order);

    /// <summary>
    /// Updates an existing order. Usually used to change status like "Pending" to "Shipped".
    /// </summary>
    /// <param name="order">The order with updated info</param>
    Task UpdateAsync(Order order);

    /// <summary>
    /// Deletes an order by ID. In production, might want soft deletes instead 
    /// (mark as deleted) for audit trails.
    /// </summary>
    /// <param name="id">The order's ID to delete</param>
    Task DeleteAsync(int id);

    /// <summary>
    /// Quick check - does this order exist? Handy for validation before operations.
    /// </summary>
    /// <param name="id">The ID to check</param>
    Task<bool> ExistsAsync(int id);
}
