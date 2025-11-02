using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tdd.Application.Services;

namespace tdd.Pages.Customers;

/// <summary>
/// Code-behind for the Customer delete page - where users can delete customers.
/// 
/// Best practice: Two-step delete process:
/// 1. GET: Show customer details and ask "are you sure?"
/// 2. POST: Actually delete them
/// 
/// This prevents accidental deletions - no one wants to delete by mistake just by clicking a link!
/// </summary>
public class DeleteModel : PageModel
{
    // The customer service gets injected automatically.
    private readonly ICustomerService _customerService;

    /// <summary>
    /// Constructor that gets the service injected. DI handles it!
    /// </summary>
    public DeleteModel(ICustomerService customerService)
    {
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
    }

    /// <summary>
    /// Property that holds the customer data to show on the confirmation page.
    /// Gets filled when the page loads (GET request).
    /// </summary>
    public tdd.Domain.Customer Customer { get; set; } = default!;

    /// <summary>
    /// Called when the page loads (HTTP GET). 
    /// We load the customer data to show "are you sure you want to delete John Doe?"
    /// </summary>
    /// <param name="id">The customer's ID - comes from the URL</param>
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Need an ID to delete - can't delete nothing!
        if (id == null)
        {
            return NotFound();
        }

        // Get the customer so we can show who we're about to delete.
        var customer = await _customerService.GetCustomerByIdAsync(id.Value);

        // If they don't exist, can't delete them!
        if (customer == null)
        {
            return NotFound();
        }

        // All good - show the confirmation page with their info.
        Customer = customer;
        return Page();
    }

    /// <summary>
    /// Called when the user confirms deletion (HTTP POST). 
    /// This is where we actually delete them - the user has confirmed they want to do this.
    /// </summary>
    /// <param name="id">The customer's ID to delete</param>
    public async Task<IActionResult> OnPostAsync(int? id)
    {
        // Need an ID to delete - can't delete nothing!
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            // Ask the service to delete the customer. The service handles all 
            // the business logic - like checking if they can be deleted.
            await _customerService.DeleteCustomerAsync(id.Value);

            // Success! Back to the list.
            return RedirectToPage("./Index");
        }
        catch (Exception)
        {
            // Something went wrong (maybe customer doesn't exist or business rule violation).
            // In production, might want to show the error on the page instead.
            return NotFound();
        }
    }
}
