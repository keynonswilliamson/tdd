using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tdd.Application.Services;

namespace tdd.Pages.CustomerServiceRecords;

/// <summary>
/// Code-behind for the Service Record edit page - where users update existing service records.
/// </summary>
public class EditModel : PageModel
{
    // The service record service gets injected automatically.
    private readonly ICustomerServiceRecordService _recordService;

    /// <summary>
    /// Constructor that gets the service injected. DI handles it!
    /// </summary>
    public EditModel(ICustomerServiceRecordService recordService)
    {
        _recordService = recordService ?? throw new ArgumentNullException(nameof(recordService));
    }

    /// <summary>
    /// Property bound to the form - holds the service record data we're editing.
    /// </summary>
    [BindProperty]
    public tdd.Domain.CustomerServiceRecord CustomerServiceRecord { get; set; } = default!;

    /// <summary>
    /// Called when the page loads (HTTP GET). 
    /// We grab the service record data first to populate the form.
    /// </summary>
    /// <param name="id">The service record's ID - comes from the URL</param>
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Need an ID to edit - can't edit nothing!
        if (id == null)
        {
            return NotFound();
        }

        // Get the service record from the service.
        var record = await _recordService.GetRecordByIdAsync(id.Value);

        // If it doesn't exist, can't edit it!
        if (record == null)
        {
            return NotFound();
        }

        // All good - populate the form with the service record data.
        CustomerServiceRecord = record;
        return Page();
    }

    /// <summary>
    /// Called when the form is submitted (HTTP POST). 
    /// We validate, then save the updated service record info.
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
            // Ask the service to update the service record. The service handles all 
            // the validation and business logic - like checking if you can mark it 
            // as resolved without a resolution note, etc.
            await _recordService.UpdateRecordAsync(CustomerServiceRecord);

            // Success! Back to the list.
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            // Something went wrong (maybe record doesn't exist or validation failed).
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }
    }
}
