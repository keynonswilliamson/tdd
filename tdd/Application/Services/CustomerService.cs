using tdd.Application.Interfaces;
using tdd.Domain;

namespace tdd.Application.Services;

/// <summary>
/// Handles all the customer business logic - think of this as the "brain" for customer operations.
/// 
/// Why this matters:
/// - Sits in the Application layer (where the real business rules live)
/// - Talks to interfaces, not concrete classes (super easy to test!)
/// - No idea what database we're using - that's someone else's problem 😊
/// 
/// This service orchestrates operations and enforces business rules like "can't delete a customer 
/// with active orders" or "must have email to create a customer".
/// </summary>
public class CustomerService : ICustomerService
{
    // This is where dependency injection shines! We get the repo injected instead of creating it ourselves.
    // Means we can swap out implementations (fake data, database, API) without touching this code at all.
    private readonly ICustomerRepository _customerRepository;

    /// <summary>
    /// Constructor that gets the repository injected. The DI container handles all this 
    /// magic automatically - we just say "I need this" and it gives it to us!
    /// 
    /// Why dependency injection is awesome:
    /// - Loose coupling - we don't create our dependencies
    /// - Super testable - just inject a mock in tests
    /// - Flexible - swap implementations without changing code
    /// - Single responsibility - we focus on business logic, not creating dependencies
    /// </summary>
    /// <param name="customerRepository">The repository gets injected automatically by the DI container</param>
    public CustomerService(ICustomerRepository customerRepository)
    {
        // Guard clause - make sure we actually got a repository. No nulls allowed!
        _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
    }

    /// <summary>
    /// Gets all customers. Right now it's just a pass-through to the repository, but 
    /// in a real app, we might add filtering, pagination, or caching here.
    /// </summary>
    public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
    {
        // Just ask the repository for everything. In production, might add:
        // - Caching (don't hit the DB every time)
        // - Mapping to DTOs (don't expose full entities)
        // - Permission checks (can this user see all customers?)
        // - Pagination (what if there are 10,000 customers?)
        return await _customerRepository.GetAllAsync();
    }

    /// <summary>
    /// Gets one customer by their ID. Returns null if they don't exist.
    /// </summary>
    public async Task<Customer?> GetCustomerByIdAsync(int id)
    {
        // Simple pass-through for now, but could add:
        // - Authorization checks (can this user view this customer?)
        // - Logging (track who's viewing what)
        // - Caching (don't hit DB if we just looked them up)
        return await _customerRepository.GetByIdAsync(id);
    }

    /// <summary>
    /// Creates a new customer. We validate the basics here before letting it through.
    /// </summary>
    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        // Gotta have a first name - can't be creating nameless customers! 😅
        if (string.IsNullOrWhiteSpace(customer.FirstName))
        {
            throw new ArgumentException("First name is required.", nameof(customer));
        }

        // Last name too - need to know who they are!
        if (string.IsNullOrWhiteSpace(customer.LastName))
        {
            throw new ArgumentException("Last name is required.", nameof(customer));
        }

        // Email is pretty important - how else do we contact them?
        if (string.IsNullOrWhiteSpace(customer.Email))
        {
            throw new ArgumentException("Email is required.", nameof(customer));
        }

        // In a production app, we might also:
        // - Validate email format (is it actually an email?)
        // - Check for duplicate emails (can't have two customers with same email)
        // - Set default values (maybe set Status to "Active" automatically)
        // - Send welcome email (trigger an event that sends email)

        // If we got here, validation passed - create the customer!
        return await _customerRepository.AddAsync(customer);
    }

    /// <summary>
    /// Updates an existing customer. We check they exist first, then update them.
    /// </summary>
    public async Task UpdateCustomerAsync(Customer customer)
    {
        // Can't update a customer that doesn't exist - that would be weird!
        var exists = await _customerRepository.ExistsAsync(customer.Id);
        if (!exists)
        {
            throw new InvalidOperationException($"Customer with ID {customer.Id} does not exist.");
        }

        // In production, might also:
        // - Check permissions (can this user edit this customer?)
        // - Only allow updating certain fields (maybe can't change email?)
        // - Track changes for auditing (who changed what and when)
        // - Validate email isn't already taken by another customer

        // All good - update them!
        await _customerRepository.UpdateAsync(customer);
    }

    /// <summary>
    /// Deletes a customer by ID. We check they exist first, then delete them.
    /// In a real app, might want business rules like "can't delete if they have active orders".
    /// </summary>
    public async Task DeleteCustomerAsync(int id)
    {
        // Can't delete a customer that doesn't exist - that would be pointless!
        var exists = await _customerRepository.ExistsAsync(id);
        if (!exists)
        {
            throw new InvalidOperationException($"Customer with ID {id} does not exist.");
        }

        // In production, might also:
        // - Check for active orders (can't delete customer with pending orders)
        // - Soft delete instead (mark as deleted but keep data for audit)
        // - Archive data (move to archive table instead of deleting)
        // - Log the deletion (track who deleted what and when)

        // All clear - delete them!
        await _customerRepository.DeleteAsync(id);
    }
}
