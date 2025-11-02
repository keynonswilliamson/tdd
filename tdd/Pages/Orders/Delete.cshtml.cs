using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tdd.Application.Services;

namespace tdd.Pages.Orders;

/// <summary>
/// Code-behind for the Order delete page - where users can delete orders.
/// 
/// Two-step delete process:
/// 1. GET: Show order details and ask "are you sure?"
/// 2. POST: Actually delete it
/// 
/// Prevents accidental deletions - no one wants to delete by mistake just by clicking a link!
/// </summary>
public class DeleteModel : PageModel
{
    // The order service gets injected automatically.
    private readonly IOrderService _orderService;

    /// <summary>
    /// Constructor that gets the service injected. DI handles it!
    /// </summary>
    public DeleteModel(IOrderService orderService)
    {
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
    }

    /// <summary>
    /// Property that holds the order data to show on the confirmation page.
    /// Gets filled when the page loads (GET request).
    /// </summary>
    public tdd.Domain.Order Order { get; set; } = default!;

    /// <summary>
    /// Called when the page loads (HTTP GET). 
    /// We load the order data to show "are you sure you want to delete order #123?"
    /// </summary>
    /// <param name="id">The order's ID - comes from the URL</param>
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Need an ID to delete - can't delete nothing!
        if (id == null)
        {
            return NotFound();
        }

        // Get the order so we can show what we're about to delete.
        var order = await _orderService.GetOrderByIdAsync(id.Value);

        // If it doesn't exist, can't delete it!
        if (order == null)
        {
            return NotFound();
        }

        // All good - show the confirmation page with the order info.
        Order = order;
        return Page();
    }

    /// <summary>
    /// Called when the user confirms deletion (HTTP POST). 
    /// This is where we actually delete it - the user has confirmed they want to do this.
    /// </summary>
    /// <param name="id">The order's ID to delete</param>
    public async Task<IActionResult> OnPostAsync(int? id)
    {
        // Need an ID to delete - can't delete nothing!
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            // Ask the service to delete the order. The service handles all 
            // the business logic - like checking if it can be deleted.
            await _orderService.DeleteOrderAsync(id.Value);

            // Success! Back to the list.
            return RedirectToPage("./Index");
        }
        catch (Exception)
        {
            // Something went wrong (maybe order doesn't exist or business rule violation).
            return NotFound();
        }
    }
}
