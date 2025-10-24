
using CLDV6212_POE.Models; 
using CLDV6212_POE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CLDV6212_POE.Pages
{
    public class AdminOrdersModel : PageModel
    {
        private readonly AzureQueueService _queueService;

        public AdminOrdersModel(AzureQueueService queueService)
        {
            _queueService = queueService;
        }

        public List<OrderModel> Orders { get; set; } = new List<OrderModel>(); 
        [BindProperty]
        public string Message { get; set; }
        public bool MessageSent { get; set; }

        public async Task OnGetAsync()
        {
           Orders = await FetchOrdersFromTableAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!string.IsNullOrEmpty(Message))
            {
                await _queueService.SendMessageAsync(Message);
                MessageSent = true;
                Message = string.Empty; 
            }

           
            Orders = await FetchOrdersFromTableAsync();
            return Page();
        }

        private async Task<List<OrderModel>> FetchOrdersFromTableAsync() 
        {
            
            return await Task.FromResult(new List<OrderModel>
            {
                new OrderModel { PartitionKey = "PK1", RowKey = "RK1", Timestamp = DateTimeOffset.UtcNow, ProductID = "Prod1", CustomerID = "Cust1", Quantity = 10 },
                new OrderModel { PartitionKey = "PK2", RowKey = "RK2", Timestamp = DateTimeOffset.UtcNow, ProductID = "Prod2", CustomerID = "Cust2", Quantity = 5 }
            });
        }
    }
}
