using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tdd.Application.Services;

namespace tdd.Pages.CustomerServiceRecords;

/// <summary>
/// Code-behind for the Service Record details page - shows all the details 
/// about a specific service record.
/// </summary>
public class DetailsModel : PageModel
{
    // The service record service gets injected automatically.
    private readonly ICustomerServiceRecordService _recordService;

    /// <summary>
    /// Constructor that gets the service injected. DI handles it!
    /// </summary>
    public DetailsModel(ICustomerServiceRecordService recordService)
    {
        _recordService = recordService ?? throw new ArgumentNullException(nameof(recordService));
    }

    /// <summary>
    /// Property that holds the service record data to display.
    /// </summary>
    public tdd.Domain.CustomerServiceRecord CustomerServiceRecord { get; set; } = default!;

    /// <summary>
    /// Called when the page loads (HTTP GET). 
    /// We load the service record data and display all the details.
    /// </summary>
    /// <param name="id">The service record's ID - comes from the URL</param>
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Need an ID to show details - can't show details of nothing!
        if (id == null)
        {
            return NotFound();
        }

        // Get the service record from the service.
        var record = await _recordService.GetRecordByIdAsync(id.Value);

        // If it doesn't exist, can't show details!
        if (record == null)
        {
            return NotFound();
        }

        // All good - display the service record details.
        CustomerServiceRecord = record;
        return Page();
    }
}
