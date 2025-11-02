using tdd.Application.Interfaces;
using tdd.Domain;

namespace tdd.Infrastructure.Repositories;

/// <summary>
/// Fake customer service record repository using in-memory storage. 
/// Our "fake database" for all those support tickets!
/// 
/// When you're ready for a real database:
/// 1. Create a new implementation using EF Core or your ORM of choice
/// 2. Update Program.cs to use the new one
/// 3. Keep this one around for integration tests - it's super handy!
/// </summary>
public class FakeCustomerServiceRecordRepository : ICustomerServiceRecordRepository
{
    // Our "database" - just a list in memory!
    private static readonly List<CustomerServiceRecord> _records = new()
    {
        // Some sample service records - nice for demos and testing.
        new CustomerServiceRecord
        {
            Id = 1,
            CustomerId = 1,
            OrderId = 1,
            RecordType = "Complaint",
            Subject = "Order delayed",
            Description = "Customer reports order was delivered late",
            Status = "Resolved",
            Resolution = "Apologized and provided refund for shipping",
            CreatedAt = DateTime.UtcNow.AddDays(-10),
            UpdatedAt = DateTime.UtcNow.AddDays(-9),
            ResolvedAt = DateTime.UtcNow.AddDays(-9)
        },
        new CustomerServiceRecord
        {
            Id = 2,
            CustomerId = 2,
            RecordType = "Inquiry",
            Subject = "Product availability question",
            Description = "Customer wants to know when a product will be back in stock",
            Status = "Open",
            CreatedAt = DateTime.UtcNow.AddDays(-3)
        },
        new CustomerServiceRecord
        {
            Id = 3,
            CustomerId = 1,
            OrderId = 2,
            RecordType = "Technical Support",
            Subject = "Unable to track shipment",
            Description = "Customer cannot access tracking information",
            Status = "In Progress",
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow.AddHours(-12)
        }
    };

    // Counter for generating IDs. In production, the database would handle this automatically.
    private static int _nextId = 4;

    /// <summary>
    /// Gets all service records - everything we've got!
    /// </summary>
    public Task<IEnumerable<CustomerServiceRecord>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<CustomerServiceRecord>>(_records.ToList());
    }

    /// <summary>
    /// Gets one service record by ID. Returns null if it doesn't exist.
    /// </summary>
    public Task<CustomerServiceRecord?> GetByIdAsync(int id)
    {
        var record = _records.FirstOrDefault(r => r.Id == id);
        return Task.FromResult(record);
    }

    /// <summary>
    /// Gets all service records for a specific customer - perfect for seeing their support history.
    /// </summary>
    public Task<IEnumerable<CustomerServiceRecord>> GetByCustomerIdAsync(int customerId)
    {
        var customerRecords = _records.Where(r => r.CustomerId == customerId).ToList();
        return Task.FromResult<IEnumerable<CustomerServiceRecord>>(customerRecords);
    }

    /// <summary>
    /// Gets all service records related to a specific order - super useful when someone 
    /// calls about "order #123" and you want to see all the tickets about that order.
    /// </summary>
    public Task<IEnumerable<CustomerServiceRecord>> GetByOrderIdAsync(int orderId)
    {
        var orderRecords = _records.Where(r => r.OrderId == orderId).ToList();
        return Task.FromResult<IEnumerable<CustomerServiceRecord>>(orderRecords);
    }

    /// <summary>
    /// Adds a new service record. Someone just called support? This is where it goes.
    /// </summary>
    public Task<CustomerServiceRecord> AddAsync(CustomerServiceRecord record)
    {
        record.Id = _nextId++;
        record.CreatedAt = DateTime.UtcNow;
        _records.Add(record);
        return Task.FromResult(record);
    }

    /// <summary>
    /// Updates an existing service record. We automatically set UpdatedAt timestamp 
    /// so we know when it was last touched.
    /// </summary>
    public Task UpdateAsync(CustomerServiceRecord record)
    {
        var existingRecord = _records.FirstOrDefault(r => r.Id == record.Id);
        
        if (existingRecord != null)
        {
            existingRecord.CustomerId = record.CustomerId;
            existingRecord.OrderId = record.OrderId;
            existingRecord.RecordType = record.RecordType;
            existingRecord.Subject = record.Subject;
            existingRecord.Description = record.Description;
            existingRecord.Status = record.Status;
            existingRecord.Resolution = record.Resolution;
            existingRecord.UpdatedAt = DateTime.UtcNow;
            
            // If status changed to resolved, set ResolvedAt - helps track how long it took to fix.
            if (record.Status == "Resolved" && existingRecord.ResolvedAt == null)
            {
                existingRecord.ResolvedAt = DateTime.UtcNow;
            }
        }
        
        return Task.CompletedTask;
    }

    /// <summary>
    /// Deletes a service record by ID. Just removes it from our list.
    /// </summary>
    public Task DeleteAsync(int id)
    {
        var record = _records.FirstOrDefault(r => r.Id == id);
        if (record != null)
        {
            _records.Remove(record);
        }
        
        return Task.CompletedTask;
    }

    /// <summary>
    /// Quick check - does this record exist? Handy for validation.
    /// </summary>
    public Task<bool> ExistsAsync(int id)
    {
        return Task.FromResult(_records.Any(r => r.Id == id));
    }
}
