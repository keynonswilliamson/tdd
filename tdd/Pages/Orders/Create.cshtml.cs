using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using tdd.Application.Services;
using tdd.Domain;

namespace tdd.Pages.Orders;

/// <summary>
/// Code-behind for the Order create page - where users add new orders.
/// 
/// We need both order and customer services - order service to create orders, 
/// customer service to populate the dropdown list of customers.
/// </summary>
public class CreateModel : PageModel
{
    // Need both services - order service to create orders, customer service for the dropdown.
    private readonly IOrderService _orderService;
    private readonly ICustomerService _customerService;

    /// <summary>
    /// Constructor that gets both services injected. DI handles it all!
    /// </summary>
    public CreateModel(IOrderService orderService, ICustomerService customerService)
    {
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
    }

    /// <summary>
    /// Property bound to the form - holds the order data being created.
    /// </summary>
    [BindProperty]
    public Order Order { get; set; } = default!;

    /// <summary>
    /// Property for the customer dropdown list - lets users pick which customer 
    /// this order is for.
    /// </summary>
    public SelectList Customers { get; set; } = default!;

    /// <summary>
    /// Called when the page loads (HTTP GET). 
    /// Sets up the form and loads customers for the dropdown.
    /// </summary>
    /// <param name="customerId">Optional - if provided (like from customer details page), 
    /// we pre-fill the customer dropdown</param>
    public async Task OnGetAsync(int? customerId = null)
    {
        // Create a fresh order object for the form.
        Order = new Order();
        
        // If customerId is provided (like when clicking "Create Order" from customer details), 
        // pre-fill it so the user doesn't have to pick it again.
        if (customerId.HasValue)
        {
            Order.CustomerId = customerId.Value;
        }
        
        // Load all customers for the dropdown - users need to pick who this order is for!
        var customers = await _customerService.GetAllCustomersAsync();
        
        // Create the dropdown list - shows customer full name, but uses customer ID as value.
        Customers = new SelectList(customers, nameof(Domain.Customer.Id), nameof(Domain.Customer.FullName));
    }

    /// <summary>
    /// Called when the form is submitted (HTTP POST). 
    /// We validate, then create the order.
    /// </summary>
    public async Task<IActionResult> OnPostAsync()
    {
        // Check if the form data is valid.
        if (!ModelState.IsValid)
        {
            // Validation failed - reload customers for the dropdown and show errors.
            var customers = await _customerService.GetAllCustomersAsync();
            Customers = new SelectList(customers, nameof(Domain.Customer.Id), nameof(Domain.Customer.FullName));
            return Page();
        }

        try
        {
            // Ask the service to create the order. The service handles all the business 
            // logic - like validating the customer exists, checking amounts, etc.
            await _orderService.CreateOrderAsync(Order);

            // Success! Back to the list.
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            // Something went wrong (maybe customer doesn't exist or validation failed).
            ModelState.AddModelError(string.Empty, ex.Message);
            
            // Reload customers for the dropdown.
            var customers = await _customerService.GetAllCustomersAsync();
            Customers = new SelectList(customers, nameof(Domain.Customer.Id), nameof(Domain.Customer.FullName));
            
            return Page();
        }
    }
}
