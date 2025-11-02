using tdd.Application.Interfaces;
using tdd.Domain;

namespace tdd.Application.Services;

/// <summary>
/// Handles all the order business logic - creating orders, validating them, managing status, etc.
/// 
/// This service needs both order and customer repositories because we enforce business rules 
/// like "can't create an order for a customer that doesn't exist".
/// </summary>
public class OrderService : IOrderService
{
    // We need both repos - order repo for order operations and customer repo to validate customers exist.
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;

    /// <summary>
    /// Constructor that gets both repositories injected. DI container handles all the magic!
    /// </summary>
    /// <param name="orderRepository">For order data access</param>
    /// <param name="customerRepository">For validating customers exist</param>
    public OrderService(IOrderRepository orderRepository, ICustomerRepository customerRepository)
    {
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
    }

    /// <summary>
    /// Gets all orders - everything we've got!
    /// </summary>
    public async Task<IEnumerable<Order>> GetAllOrdersAsync()
    {
        return await _orderRepository.GetAllAsync();
    }

    /// <summary>
    /// Gets one order by ID. Returns null if it doesn't exist.
    /// </summary>
    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        return await _orderRepository.GetByIdAsync(id);
    }

    /// <summary>
    /// Gets all orders for a specific customer - perfect for showing their order history.
    /// </summary>
    public async Task<IEnumerable<Order>> GetOrdersByCustomerIdAsync(int customerId)
    {
        // Could validate the customer exists first, but keeping it simple for now.
        return await _orderRepository.GetByCustomerIdAsync(customerId);
    }

    /// <summary>
    /// Creates a new order. We validate a bunch of stuff first - customer must exist, 
    /// order needs a positive amount, etc.
    /// </summary>
    public async Task<Order> CreateOrderAsync(Order order)
    {
        // Can't create an order for a customer that doesn't exist - that would be weird!
        var customerExists = await _customerRepository.ExistsAsync(order.CustomerId);
        if (!customerExists)
        {
            throw new InvalidOperationException($"Customer with ID {order.CustomerId} does not exist.");
        }

        // Can't have an order with zero or negative amount - that's not a real order!
        if (order.TotalAmount <= 0)
        {
            throw new ArgumentException("Order total amount must be greater than zero.", nameof(order));
        }

        // If no status provided, default to "Pending" - makes sense, right?
        if (string.IsNullOrWhiteSpace(order.Status))
        {
            order.Status = "Pending";
        }

        // If no order date provided, use now - when else would they have ordered?
        if (order.OrderDate == default)
        {
            order.OrderDate = DateTime.UtcNow;
        }

        // In a production app, we might also:
        // - Check inventory (do we actually have this in stock?)
        // - Process payment (charge their card)
        // - Generate order number (like "ORD-2025-001234")
        // - Send confirmation email (hey, we got your order!)

        // All good - create the order!
        return await _orderRepository.AddAsync(order);
    }

    /// <summary>
    /// Updates an existing order. We check it exists first, then update it.
    /// </summary>
    public async Task UpdateOrderAsync(Order order)
    {
        // Can't update an order that doesn't exist - that makes no sense!
        var exists = await _orderRepository.ExistsAsync(order.Id);
        if (!exists)
        {
            throw new InvalidOperationException($"Order with ID {order.Id} does not exist.");
        }

        // In production, might also:
        // - Validate status transitions (can't go from "Shipped" back to "Pending")
        // - Restrict amount changes (maybe can't change amount after it's paid?)
        // - Check permissions (can this user edit this order?)

        // All clear - update it!
        await _orderRepository.UpdateAsync(order);
    }

    /// <summary>
    /// Deletes an order by ID. We check it exists first, then delete it.
    /// </summary>
    public async Task DeleteOrderAsync(int id)
    {
        // Can't delete an order that doesn't exist - pointless operation!
        var exists = await _orderRepository.ExistsAsync(id);
        if (!exists)
        {
            throw new InvalidOperationException($"Order with ID {id} does not exist.");
        }

        // In production, might also:
        // - Check status (can't delete shipped orders - too late!)
        // - Soft delete instead (mark as deleted but keep data)
        // - Cancel instead (refund payment, update inventory, etc.)

        // All good - delete it!
        await _orderRepository.DeleteAsync(id);
    }
}
