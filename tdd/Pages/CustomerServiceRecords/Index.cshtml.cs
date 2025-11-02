using Microsoft.AspNetCore.Mvc.RazorPages;
using tdd.Application.Services;
using tdd.Domain;

namespace tdd.Pages.CustomerServiceRecords;

/// <summary>
/// Code-behind for the Service Record list page - shows all service records in the system.
/// </summary>
public class IndexModel : PageModel
{
    // The service record service gets injected automatically.
    private readonly ICustomerServiceRecordService _recordService;

    /// <summary>
    /// Constructor that gets the service injected. DI handles it!
    /// </summary>
    public IndexModel(ICustomerServiceRecordService recordService)
    {
        _recordService = recordService ?? throw new ArgumentNullException(nameof(recordService));
    }

    /// <summary>
    /// Property that holds all service records to display. The view uses @Model.CustomerServiceRecords to show them.
    /// </summary>
    public IList<CustomerServiceRecord> CustomerServiceRecords { get; set; } = default!;

    /// <summary>
    /// Called when the page loads (HTTP GET). 
    /// We ask the service for all service records and display them.
    /// </summary>
    public async Task OnGetAsync()
    {
        // Ask the service for all service records. The service calls the repository, 
        // which accesses our fake data.
        var records = await _recordService.GetAllRecordsAsync();
        CustomerServiceRecords = records.ToList();
    }
}
