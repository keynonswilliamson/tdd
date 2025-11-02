using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using tdd.Application.Services;
using tdd.Domain;

namespace tdd.Pages.CustomerServiceRecords;

/// <summary>
/// Code-behind for the Service Record create page - where users create new support tickets.
/// </summary>
public class CreateModel : PageModel
{
    // The service record service gets injected automatically.
    private readonly ICustomerServiceRecordService _recordService;

    /// <summary>
    /// Constructor that gets the service injected. DI handles it!
    /// </summary>
    public CreateModel(ICustomerServiceRecordService recordService)
    {
        _recordService = recordService ?? throw new ArgumentNullException(nameof(recordService));
    }

    /// <summary>
    /// Called when the page loads (HTTP GET). 
    /// Sets up the form and optionally pre-fills customer/order IDs if provided.
    /// </summary>
    /// <param name="customerId">Optional - if provided (like from customer details page), 
    /// we pre-fill the customer ID</param>
    /// <param name="orderId">Optional - if provided (like from order details page), 
    /// we pre-fill the order ID</param>
    public IActionResult OnGet(int? customerId = null, int? orderId = null)
    {
        // Create a fresh service record object for the form.
        CustomerServiceRecord = new CustomerServiceRecord();
        
        // If customerId is provided (like when clicking "Create Service Record" from customer details), 
        // pre-fill it so the user doesn't have to enter it again.
        if (customerId.HasValue)
        {
            CustomerServiceRecord.CustomerId = customerId.Value;
        }
        
        // If orderId is provided (like when clicking "Create Service Record" from order details), 
        // pre-fill it too - makes it super easy to create a ticket about a specific order!
        if (orderId.HasValue)
        {
            CustomerServiceRecord.OrderId = orderId.Value;
        }
        
        return Page();
    }

    /// <summary>
    /// Property bound to the form - holds the service record data being created.
    /// </summary>
    [BindProperty]
    public CustomerServiceRecord CustomerServiceRecord { get; set; } = default!;

    /// <summary>
    /// Called when the form is submitted (HTTP POST). 
    /// We validate, then create the service record.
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
            // Ask the service to create the service record. The service handles all 
            // the validation - like checking customer exists, order exists, etc.
            await _recordService.CreateRecordAsync(CustomerServiceRecord);
            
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
