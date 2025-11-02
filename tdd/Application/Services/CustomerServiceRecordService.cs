using tdd.Application.Interfaces;
using tdd.Domain;

namespace tdd.Application.Services;

/// <summary>
/// Handles all the customer service record logic - creating tickets, updating status, 
/// managing resolutions, etc.
/// 
/// This service needs three repositories because we validate customers and orders exist 
/// when creating service records.
/// </summary>
public class CustomerServiceRecordService : ICustomerServiceRecordService
{
    // We need all three repos - record repo for record operations, customer and order repos for validation.
    private readonly ICustomerServiceRecordRepository _recordRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IOrderRepository _orderRepository;

    /// <summary>
    /// Constructor that gets all three repositories injected. DI handles it all!
    /// </summary>
    /// <param name="recordRepository">For service record data access</param>
    /// <param name="customerRepository">For validating customers exist</param>
    /// <param name="orderRepository">For validating orders exist</param>
    public CustomerServiceRecordService(
        ICustomerServiceRecordRepository recordRepository,
        ICustomerRepository customerRepository,
        IOrderRepository orderRepository)
    {
        _recordRepository = recordRepository ?? throw new ArgumentNullException(nameof(recordRepository));
        _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
    }

    /// <summary>
    /// Gets all service records - everything we've got!
    /// </summary>
    public async Task<IEnumerable<CustomerServiceRecord>> GetAllRecordsAsync()
    {
        return await _recordRepository.GetAllAsync();
    }

    /// <summary>
    /// Gets one service record by ID. Returns null if it doesn't exist.
    /// </summary>
    public async Task<CustomerServiceRecord?> GetRecordByIdAsync(int id)
    {
        return await _recordRepository.GetByIdAsync(id);
    }

    /// <summary>
    /// Gets all service records for a specific customer - perfect for seeing someone's support history.
    /// </summary>
    public async Task<IEnumerable<CustomerServiceRecord>> GetRecordsByCustomerIdAsync(int customerId)
    {
        return await _recordRepository.GetByCustomerIdAsync(customerId);
    }

    /// <summary>
    /// Gets all service records related to a specific order - super useful when someone 
    /// calls about "order #123" and you want to see all the tickets about that order.
    /// </summary>
    public async Task<IEnumerable<CustomerServiceRecord>> GetRecordsByOrderIdAsync(int orderId)
    {
        return await _recordRepository.GetByOrderIdAsync(orderId);
    }

    /// <summary>
    /// Creates a new service record. We validate that the customer exists (required), 
    /// and if they mention an order, that order needs to exist too.
    /// </summary>
    public async Task<CustomerServiceRecord> CreateRecordAsync(CustomerServiceRecord record)
    {
        // Customer must exist - can't create a ticket for a customer that doesn't exist!
        var customerExists = await _customerRepository.ExistsAsync(record.CustomerId);
        if (!customerExists)
        {
            throw new InvalidOperationException($"Customer with ID {record.CustomerId} does not exist.");
        }

        // If they mentioned an order, that order better exist!
        if (record.OrderId.HasValue)
        {
            var orderExists = await _orderRepository.ExistsAsync(record.OrderId.Value);
            if (!orderExists)
            {
                throw new InvalidOperationException($"Order with ID {record.OrderId.Value} does not exist.");
            }
        }

        // Gotta have a subject - need to know what the issue is about!
        if (string.IsNullOrWhiteSpace(record.Subject))
        {
            throw new ArgumentException("Subject is required.", nameof(record));
        }

        // Gotta have a description - what's the actual problem?
        if (string.IsNullOrWhiteSpace(record.Description))
        {
            throw new ArgumentException("Description is required.", nameof(record));
        }

        // If no status provided, default to "Open" - makes sense for a new ticket.
        if (string.IsNullOrWhiteSpace(record.Status))
        {
            record.Status = "Open";
        }

        // If no record type provided, default to "Inquiry" - generic catch-all.
        if (string.IsNullOrWhiteSpace(record.RecordType))
        {
            record.RecordType = "Inquiry";
        }

        // All validated - create the record!
        return await _recordRepository.AddAsync(record);
    }

    /// <summary>
    /// Updates an existing service record. We check it exists first, and if they're marking 
    /// it as resolved, we make sure they actually wrote down how they resolved it.
    /// </summary>
    public async Task UpdateRecordAsync(CustomerServiceRecord record)
    {
        // Can't update a record that doesn't exist - that's weird!
        var exists = await _recordRepository.ExistsAsync(record.Id);
        if (!exists)
        {
            throw new InvalidOperationException($"Customer service record with ID {record.Id} does not exist.");
        }

        // If you're marking it as resolved, you better tell us HOW you resolved it!
        // Can't just say "fixed it" without explaining what you did.
        if (record.Status == "Resolved" && string.IsNullOrWhiteSpace(record.Resolution))
        {
            throw new InvalidOperationException("Resolution is required when marking record as resolved.");
        }

        // In production, might also:
        // - Validate status transitions (can't go from "Resolved" back to "Open")
        // - Auto-set ResolvedAt timestamp when status changes to "Resolved"
        // - Send notifications (email customer when status changes)

        // All good - update it!
        await _recordRepository.UpdateAsync(record);
    }

    /// <summary>
    /// Deletes a service record by ID. We check it exists first, then delete it.
    /// </summary>
    public async Task DeleteRecordAsync(int id)
    {
        // Can't delete a record that doesn't exist - pointless!
        var exists = await _recordRepository.ExistsAsync(id);
        if (!exists)
        {
            throw new InvalidOperationException($"Customer service record with ID {id} does not exist.");
        }

        // In production, might also:
        // - Prevent deleting resolved records (audit requirement - keep the history!)
        // - Soft delete for compliance (mark as deleted but keep data)

        // All clear - delete it!
        await _recordRepository.DeleteAsync(id);
    }
}
