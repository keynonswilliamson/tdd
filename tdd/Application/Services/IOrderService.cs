using tdd.Domain;

namespace tdd.Application.Services;

/// <summary>
/// Service interface for order business operations.
/// Defines the use cases for managing orders in the system.
/// </summary>
public interface IOrderService
{
    /// <summary>
    /// Retrieves all orders asynchronously.
    /// </summary>
    Task<IEnumerable<Order>> GetAllOrdersAsync();

    /// <summary>
    /// Retrieves an order by ID asynchronously.
    /// </summary>
    /// <param name="id">The unique identifier of the order</param>
    Task<Order?> GetOrderByIdAsync(int id);

    /// <summary>
    /// Retrieves all orders for a specific customer asynchronously.
    /// </summary>
    /// <param name="customerId">The unique identifier of the customer</param>
    Task<IEnumerable<Order>> GetOrdersByCustomerIdAsync(int customerId);

    /// <summary>
    /// Creates a new order asynchronously.
    /// </summary>
    /// <param name="order">The order entity to create</param>
    Task<Order> CreateOrderAsync(Order order);

    /// <summary>
    /// Updates an existing order asynchronously.
    /// </summary>
    /// <param name="order">The order entity with updated information</param>
    Task UpdateOrderAsync(Order order);

    /// <summary>
    /// Deletes an order by ID asynchronously.
    /// </summary>
    /// <param name="id">The unique identifier of the order to delete</param>
    Task DeleteOrderAsync(int id);
}

