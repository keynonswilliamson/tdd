using tdd.Application.Interfaces;
using tdd.Domain;

namespace tdd.Infrastructure.Repositories;

/// <summary>
/// Fake order repository using in-memory storage. Our "fake database" for orders!
/// 
/// In Clean Architecture, this lives in Infrastructure layer because it handles 
/// data persistence (even though it's fake). It implements the interface from 
/// Application layer (dependency inversion) and has no business logic - just data access.
/// </summary>
public class FakeOrderRepository : IOrderRepository
{
    // Our "database" - just a list in memory!
    // Static so it persists across requests (simulates a database that doesn't reset).
    private static readonly List<Order> _orders = new()
    {
        // Some sample orders to start with. Nice for demos!
        new Order
        {
            Id = 1,
            CustomerId = 1,
            Status = "Delivered",
            TotalAmount = 99.99m,
            OrderDate = DateTime.UtcNow.AddDays(-15),
            ShippingAddress = "123 Main St, Anytown, ST 12345",
            Notes = "Please leave at front door",
            CreatedAt = DateTime.UtcNow.AddDays(-15)
        },
        new Order
        {
            Id = 2,
            CustomerId = 1,
            Status = "Shipped",
            TotalAmount = 149.50m,
            OrderDate = DateTime.UtcNow.AddDays(-5),
            ShippingAddress = "123 Main St, Anytown, ST 12345",
            CreatedAt = DateTime.UtcNow.AddDays(-5)
        },
        new Order
        {
            Id = 3,
            CustomerId = 2,
            Status = "Processing",
            TotalAmount = 79.99m,
            OrderDate = DateTime.UtcNow.AddDays(-2),
            ShippingAddress = "456 Oak Ave, Somewhere, ST 67890",
            CreatedAt = DateTime.UtcNow.AddDays(-2)
        }
    };

    // Counter for generating IDs. In production, the database would handle this automatically.
    private static int _nextId = 4;

    /// <summary>
    /// Gets all orders. Returns a copy so callers can't mess with our internal list.
    /// </summary>
    public Task<IEnumerable<Order>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<Order>>(_orders.ToList());
    }

    /// <summary>
    /// Gets one order by ID. Returns null if it doesn't exist.
    /// </summary>
    public Task<Order?> GetByIdAsync(int id)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        return Task.FromResult(order);
    }

    /// <summary>
    /// Gets all orders for a specific customer - perfect for showing order history.
    /// </summary>
    public Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId)
    {
        var customerOrders = _orders.Where(o => o.CustomerId == customerId).ToList();
        return Task.FromResult<IEnumerable<Order>>(customerOrders);
    }

    /// <summary>
    /// Adds a new order. We assign an ID and timestamp, then add it to our list.
    /// </summary>
    public Task<Order> AddAsync(Order order)
    {
        order.Id = _nextId++;
        order.CreatedAt = DateTime.UtcNow;
        
        // If no order date provided, use now - when else would they have ordered?
        if (order.OrderDate == default)
        {
            order.OrderDate = DateTime.UtcNow;
        }
        
        _orders.Add(order);
        return Task.FromResult(order);
    }

    /// <summary>
    /// Updates an existing order. We find it first, then update all the properties 
    /// except ID (that stays the same!).
    /// </summary>
    public Task UpdateAsync(Order order)
    {
        var existingOrder = _orders.FirstOrDefault(o => o.Id == order.Id);
        
        if (existingOrder != null)
        {
            existingOrder.CustomerId = order.CustomerId;
            existingOrder.Status = order.Status;
            existingOrder.TotalAmount = order.TotalAmount;
            existingOrder.OrderDate = order.OrderDate;
            existingOrder.ShippingAddress = order.ShippingAddress;
            existingOrder.Notes = order.Notes;
        }
        
        return Task.CompletedTask;
    }

    /// <summary>
    /// Deletes an order by ID. Just removes it from our list.
    /// </summary>
    public Task DeleteAsync(int id)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        if (order != null)
        {
            _orders.Remove(order);
        }
        
        return Task.CompletedTask;
    }

    /// <summary>
    /// Quick check - does this order exist? Handy for validation.
    /// </summary>
    public Task<bool> ExistsAsync(int id)
    {
        return Task.FromResult(_orders.Any(o => o.Id == id));
    }
}
