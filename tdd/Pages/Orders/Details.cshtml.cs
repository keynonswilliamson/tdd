using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tdd.Application.Services;
using tdd.Domain;

namespace tdd.Pages.Orders;

/// <summary>
/// Code-behind for the Order details page - shows everything about an order 
/// including customer info and related service records.
/// 
/// We need multiple services to show all the related data - order service, customer service, 
/// and service record service. This demonstrates Clean Architecture - the presentation 
/// layer uses multiple Application services, each handling their own domain.
/// </summary>
public class DetailsModel : PageModel
{
    // We need multiple services to show all the related data - order, customer, and service records.
    private readonly IOrderService _orderService;
    private readonly ICustomerService _customerService;
    private readonly ICustomerServiceRecordService _serviceRecordService;

    /// <summary>
    /// Constructor that gets all services injected. DI handles it all!
    /// </summary>
    public DetailsModel(
        IOrderService orderService,
        ICustomerService customerService,
        ICustomerServiceRecordService serviceRecordService)
    {
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        _serviceRecordService = serviceRecordService ?? throw new ArgumentNullException(nameof(serviceRecordService));
    }

    /// <summary>
    /// Property that holds the order data to display.
    /// </summary>
    public Order Order { get; set; } = default!;

    /// <summary>
    /// Property that holds the customer data to display. 
    /// We load this so we can show who placed the order.
    /// </summary>
    public Customer? Customer { get; set; }

    /// <summary>
    /// Property that holds all service records related to this order.
    /// The view uses this to show all support tickets about this order.
    /// </summary>
    public IList<CustomerServiceRecord> ServiceRecords { get; set; } = new List<CustomerServiceRecord>();

    /// <summary>
    /// Called when the page loads (HTTP GET). 
    /// We load the order, customer, and related service records.
    /// </summary>
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Need an ID to show details - can't show details of nothing!
        if (id == null)
        {
            return NotFound();
        }

        // Get the order data.
        var order = await _orderService.GetOrderByIdAsync(id.Value);
        if (order == null)
        {
            return NotFound();
        }

        Order = order;

        // Get the customer info - it's nice to see who placed this order!
        if (order.CustomerId > 0)
        {
            Customer = await _customerService.GetCustomerByIdAsync(order.CustomerId);
        }

        // Get all service records related to this order - super useful when someone 
        // calls about "order #123" and you want to see all the tickets about it.
        var serviceRecords = await _serviceRecordService.GetRecordsByOrderIdAsync(id.Value);
        ServiceRecords = serviceRecords.ToList();

        return Page();
    }
}
