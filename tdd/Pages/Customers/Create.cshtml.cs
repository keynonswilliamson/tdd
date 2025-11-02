using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tdd.Application.Services;
using tdd.Domain;

namespace tdd.Pages.Customers;

/// <summary>
/// Code-behind for the Customer create page - where users add new customers.
/// 
/// Model binding: The [BindProperty] attribute tells ASP.NET Core to automatically 
/// fill the Customer property from the form data when the user submits. Pretty neat!
/// </summary>
public class CreateModel : PageModel
{
    // The customer service gets injected automatically.
    private readonly ICustomerService _customerService;

    /// <summary>
    /// Constructor that gets the service injected. DI container handles it!
    /// </summary>
    public CreateModel(ICustomerService customerService)
    {
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
    }

    /// <summary>
    /// Called when the page first loads (HTTP GET). 
    /// Just sets up an empty customer object for the form.
    /// </summary>
    public IActionResult OnGet()
    {
        // Create a fresh customer object for the form - makes sure all fields are initialized.
        Customer = new Customer();
        return Page();
    }

    /// <summary>
    /// Property that's bound to the form on the page. The [BindProperty] attribute 
    /// makes ASP.NET Core automatically fill this from the form data when submitted.
    /// Super convenient!
    /// </summary>
    [BindProperty]
    public Customer Customer { get; set; } = default!;

    /// <summary>
    /// Called when the form is submitted (HTTP POST). 
    /// We validate the data, then create the customer.
    /// </summary>
    public async Task<IActionResult> OnPostAsync()
    {
        // Check if the model is valid - ASP.NET Core validates based on data annotations.
        // In production, you'd add validation attributes to the Customer entity.
        if (!ModelState.IsValid)
        {
            // Validation failed - show the form again with error messages.
            return Page();
        }

        try
        {
            // Ask the service to create the customer. The service handles all the business 
            // logic and validation - we just tell it what to do!
            await _customerService.CreateCustomerAsync(Customer);

            // Success! Redirect to the list page. This follows POST-REDIRECT-GET pattern 
            // to prevent duplicate submissions if the user refreshes.
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            // Something went wrong (probably validation error from service).
            // In production, you'd probably log this error somewhere.
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }
    }
}
