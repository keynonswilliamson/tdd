using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tdd.Application.Services;

namespace tdd.Pages.CustomerServiceRecords;

/// <summary>
/// Code-behind for the Service Record delete page - where users can delete service records.
/// 
/// Two-step delete process:
/// 1. GET: Show service record details and ask "are you sure?"
/// 2. POST: Actually delete it
/// 
/// Prevents accidental deletions - no one wants to delete by mistake just by clicking a link!
/// </summary>
public class DeleteModel : PageModel
{
    // The service record service gets injected automatically.
    private readonly ICustomerServiceRecordService _recordService;

    /// <summary>
    /// Constructor that gets the service injected. DI handles it!
    /// </summary>
    public DeleteModel(ICustomerServiceRecordService recordService)
    {
        _recordService = recordService ?? throw new ArgumentNullException(nameof(recordService));
    }

    /// <summary>
    /// Property that holds the service record data to show on the confirmation page.
    /// Gets filled when the page loads (GET request).
    /// </summary>
    public tdd.Domain.CustomerServiceRecord CustomerServiceRecord { get; set; } = default!;

    /// <summary>
    /// Called when the page loads (HTTP GET). 
    /// We load the service record data to show "are you sure you want to delete this ticket?"
    /// </summary>
    /// <param name="id">The service record's ID - comes from the URL</param>
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Need an ID to delete - can't delete nothing!
        if (id == null)
        {
            return NotFound();
        }

        // Get the service record so we can show what we're about to delete.
        var record = await _recordService.GetRecordByIdAsync(id.Value);

        // If it doesn't exist, can't delete it!
        if (record == null)
        {
            return NotFound();
        }

        // All good - show the confirmation page with the service record info.
        CustomerServiceRecord = record;
        return Page();
    }

    /// <summary>
    /// Called when the user confirms deletion (HTTP POST). 
    /// This is where we actually delete it - the user has confirmed they want to do this.
    /// </summary>
    /// <param name="id">The service record's ID to delete</param>
    public async Task<IActionResult> OnPostAsync(int? id)
    {
        // Need an ID to delete - can't delete nothing!
        if (id == null)
        {
            return NotFound();
        }

        try
        {
            // Ask the service to delete the service record. The service handles all 
            // the business logic - like checking if it can be deleted.
            await _recordService.DeleteRecordAsync(id.Value);

            // Success! Back to the list.
            return RedirectToPage("./Index");
        }
        catch (Exception)
        {
            // Something went wrong (maybe record doesn't exist or business rule violation).
            return NotFound();
        }
    }
}
