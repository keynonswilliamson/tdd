using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tdd.Application.Services;
using tdd.Domain;

namespace tdd.Pages.Customers;

/// <summary>
/// Code-behind for the Customer details page - shows everything about a customer 
/// including their orders and service records.
/// 
/// This demonstrates Clean Architecture - the presentation layer (this page) uses 
/// multiple Application layer services. Each service handles its own domain, and 
/// they don't know about UI or each other - just what they need to do their job.
/// </summary>
public class DetailsModel : PageModel
{
    // We need multiple services to show all the related data - customer, orders, and service records.
    // Clean Architecture: Presentation layer can use multiple Application services.
    private readonly ICustomerService _customerService;
    private readonly IOrderService _orderService;
    private readonly ICustomerServiceRecordService _serviceRecordService;

    /// <summary>
    /// Constructor that gets all the services injected. DI container handles it all!
    /// </summary>
    public DetailsModel(
        ICustomerService customerService,
        IOrderService orderService,
        ICustomerServiceRecordService serviceRecordService)
    {
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        _serviceRecordService = serviceRecordService ?? throw new ArgumentNullException(nameof(serviceRecordService));
    }

    /// <summary>
    /// Property that holds the customer data to display.
    /// </summary>
    public Customer Customer { get; set; } = default!;

    /// <summary>
    /// Property that holds all the orders for this customer.
    /// The view uses this to show their order history.
    /// </summary>
    public IList<Order> Orders { get; set; } = new List<Order>();

    /// <summary>
    /// Property that holds all the service records for this customer.
    /// The view uses this to show their support history.
    /// </summary>
    public IList<CustomerServiceRecord> ServiceRecords { get; set; } = new List<CustomerServiceRecord>();

    /// <summary>
    /// Called when the page loads (HTTP GET). 
    /// We load the customer and all their related data - orders and service records.
    /// </summary>
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Need an ID to show details - can't show details of nothing!
        if (id == null)
        {
            return NotFound();
        }

        // Get the customer data.
        var customer = await _customerService.GetCustomerByIdAsync(id.Value);
        if (customer == null)
        {
            return NotFound();
        }

        Customer = customer;

        // Get all their orders - perfect for showing their order history.
        var orders = await _orderService.GetOrdersByCustomerIdAsync(id.Value);
        Orders = orders.ToList();

        // Get all their service records - perfect for seeing their support history.
        var serviceRecords = await _serviceRecordService.GetRecordsByCustomerIdAsync(id.Value);
        ServiceRecords = serviceRecords.ToList();

        return Page();
    }
}
