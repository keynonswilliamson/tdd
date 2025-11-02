using Microsoft.AspNetCore.Mvc.RazorPages;
using tdd.Application.Services;
using tdd.Domain;

namespace tdd.Pages.Customers;

/// <summary>
/// Code-behind for the Customer list page - shows all customers in the system.
/// 
/// This is in the Presentation layer (Razor Pages). It uses Application layer services, 
/// not repositories directly. This follows Clean Architecture - outer layers depend on 
/// inner layers, not the other way around.
/// </summary>
public class IndexModel : PageModel
{
    // The customer service gets injected automatically by ASP.NET Core's DI container.
    // How it works:
    // 1. Container creates FakeCustomerRepository (registered in Program.cs)
    // 2. Container injects it into CustomerService constructor
    // 3. Container creates CustomerService with the repository
    // 4. Container injects CustomerService into this PageModel constructor
    // All this magic happens automatically - we just ask for it!
    private readonly ICustomerService _customerService;

    /// <summary>
    /// Constructor that gets the customer service injected. DI container handles it all!
    /// </summary>
    /// <param name="customerService">Gets injected automatically by the DI container</param>
    public IndexModel(ICustomerService customerService)
    {
        // Guard clause - make sure we actually got a service!
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
    }

    /// <summary>
    /// Property that holds the list of customers to display. 
    /// The Razor view uses @Model.Customers to display them.
    /// </summary>
    public IList<Customer> Customers { get; set; } = default!;

    /// <summary>
    /// Called when the page loads (HTTP GET). This is the default handler.
    /// Uses async/await so we don't block threads - keeps the server responsive!
    /// </summary>
    public async Task OnGetAsync()
    {
        // Ask the service for all customers. The service calls the repository, 
        // which accesses our fake data. Using async/await lets the server handle 
        // other requests while waiting for data - much better performance!
        var customers = await _customerService.GetAllCustomersAsync();
        
        // Convert to list for the view to display.
        Customers = customers.ToList();
    }
}
