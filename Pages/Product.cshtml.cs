using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CLDV6212_POE.Pages
{
    public class ProductModel : PageModel
    {
        public List<Product> Products { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SortOrder { get; set; }

        public async Task OnGetAsync()
        {
            
            Products = new List<Product>
        {
            new Product { Name = "Product A", Price = 100 },
            new Product { Name = "Product B", Price = 200 },
            new Product { Name = "Product C", Price = 50 }
        };

            
            switch (SortOrder)
            {
                case "price_desc":
                    Products = Products.OrderByDescending(p => p.Price).ToList();
                    break;
                case "price_asc":
                    Products = Products.OrderBy(p => p.Price).ToList();
                    break;
            }
        }

        public IActionResult OnPostClearFilters()
        {
            
            SortOrder = null;
            return RedirectToPage();
        }
    }

    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
