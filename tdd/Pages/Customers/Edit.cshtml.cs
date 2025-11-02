using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tdd.Application.Services;

namespace tdd.Pages.Customers;

/// <summary>
/// Code-behind for the Customer edit page - where users update existing customers.
/// </summary>
public class EditModel : PageModel
{
    // The customer service gets injected automatically.
    private readonly ICustomerService _customerService;

    /// <summary>
    /// Constructor that gets the service injected. DI handles it!
    /// </summary>
    public EditModel(ICustomerService customerService)
    {
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
    }

    /// <summary>
    /// Property bound to the form - holds the customer data we're editing.
    /// </summary>
    [BindProperty]
    public tdd.Domain.Customer Customer { get; set; } = default!;

    /// <summary>
    /// Called when the page loads (HTTP GET). 
    /// We grab the customer data first to populate the form.
    /// </summary>
    /// <param name="id">The customer's ID - comes from the URL</param>
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Need an ID to edit - can't edit nothing!
        if (id == null)
        {
            return NotFound();
        }

        // Get the customer from the service.
        var customer = await _customerService.GetCustomerByIdAsync(id.Value);

        // If they don't exist, can't edit them!
        if (customer == null)
        {
            return NotFound();
        }

        // All good - populate the form with their data.
        Customer = customer;
        return Page();
    }

    /// <summary>
    /// Called when the form is submitted (HTTP POST). 
    /// We validate, then save the updated customer info.
    /// </summary>
    public async Task<IActionResult> OnPostAsync()
    {
        // Check if the form data is valid.
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            // Ask the service to update the customer. The service handles all 
            // the validation and business logic - we just pass it along!
            await _customerService.UpdateCustomerAsync(Customer);

            // Success! Back to the list.
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            // Something went wrong (maybe customer doesn't exist or validation failed).
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }
    }
}
