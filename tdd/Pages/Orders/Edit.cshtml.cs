using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tdd.Application.Services;

namespace tdd.Pages.Orders;

/// <summary>
/// Code-behind for the Order edit page - where users update existing orders.
/// </summary>
public class EditModel : PageModel
{
    // The order service gets injected automatically.
    private readonly IOrderService _orderService;

    /// <summary>
    /// Constructor that gets the service injected. DI handles it!
    /// </summary>
    public EditModel(IOrderService orderService)
    {
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
    }

    /// <summary>
    /// Property bound to the form - holds the order data we're editing.
    /// </summary>
    [BindProperty]
    public tdd.Domain.Order Order { get; set; } = default!;

    /// <summary>
    /// Called when the page loads (HTTP GET). 
    /// We grab the order data first to populate the form.
    /// </summary>
    /// <param name="id">The order's ID - comes from the URL</param>
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Need an ID to edit - can't edit nothing!
        if (id == null)
        {
            return NotFound();
        }

        // Get the order from the service.
        var order = await _orderService.GetOrderByIdAsync(id.Value);

        // If it doesn't exist, can't edit it!
        if (order == null)
        {
            return NotFound();
        }

        // All good - populate the form with the order data.
        Order = order;
        return Page();
    }

    /// <summary>
    /// Called when the form is submitted (HTTP POST). 
    /// We validate, then save the updated order info.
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
            // Ask the service to update the order. The service handles all 
            // the validation and business logic - we just pass it along!
            await _orderService.UpdateOrderAsync(Order);

            // Success! Back to the list.
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            // Something went wrong (maybe order doesn't exist or validation failed).
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }
    }
}
