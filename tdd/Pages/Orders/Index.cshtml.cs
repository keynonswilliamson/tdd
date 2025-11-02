using Microsoft.AspNetCore.Mvc.RazorPages;
using tdd.Application.Services;
using tdd.Domain;

namespace tdd.Pages.Orders;

/// <summary>
/// Code-behind for the Order list page - shows all orders in the system.
/// 
/// Clean Architecture: This is in the Presentation layer (Razor Pages).
/// It uses Application layer services, not repositories directly.
/// </summary>
public class IndexModel : PageModel
{
    // The order service gets injected automatically.
    private readonly IOrderService _orderService;

    /// <summary>
    /// Constructor that gets the service injected. DI handles it!
    /// </summary>
    public IndexModel(IOrderService orderService)
    {
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
    }

    /// <summary>
    /// Property that holds all orders to display. The view uses @Model.Orders to show them.
    /// </summary>
    public IList<Order> Orders { get; set; } = default!;

    /// <summary>
    /// Called when the page loads (HTTP GET). 
    /// We ask the service for all orders and display them.
    /// </summary>
    public async Task OnGetAsync()
    {
        // Ask the service for all orders. The service calls the repository, 
        // which accesses our fake data.
        var orders = await _orderService.GetAllOrdersAsync();
        
        // Convert to list for the view to display.
        Orders = orders.ToList();
    }
}
