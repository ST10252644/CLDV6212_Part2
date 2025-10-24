using CLDV6212_POE.Models;
using CLDV6212_POE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CLDV6212_POE.Pages.Customers
{
    public class IndexModel : PageModel
    {
        private readonly AzureTableStorageService _storageService;

        public IndexModel(AzureTableStorageService storageService)
        {
            _storageService = storageService;
        }

        [BindProperty]
        public Customer Customer { get; set; }

        public List<Customer> Customers { get; set; }

        public async Task OnGetAsync()
        {
            Customers = await _storageService.GetCustomersAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                
                Customers = await _storageService.GetCustomersAsync();
                return Page();
            }

            await _storageService.AddCustomerAsync(Customer);

            Customers = await _storageService.GetCustomersAsync();

           
            return RedirectToPage(); 
        }
    }
}
