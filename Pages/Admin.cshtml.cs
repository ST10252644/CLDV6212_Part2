using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Azure.Storage.Blobs;
using System.IO;
using System.Threading.Tasks;
using CLDV6212_POE.Models;
using CLDV6212_POE.Services;

namespace CLDV6212_POE.Pages
{
    public class AdminModel : PageModel
    {
        private readonly BlobStorageService _blobStorageService;
        private readonly ProductTableService _productTableService;

        
        public AdminModel(BlobStorageService blobStorageService, ProductTableService productTableService)
        {
            _blobStorageService = blobStorageService;
            _productTableService = productTableService;
        }

        
        [BindProperty]
        public string ProductName { get; set; }

        [BindProperty]
        public string ProductCategory { get; set; }

        [BindProperty]
        public string ProductDescription { get; set; }

        [BindProperty]
        public decimal ProductPrice { get; set; }

        [BindProperty]
        public IFormFile ProductImage { get; set; }

        
        public async Task<IActionResult> OnPostAsync()
        {
            
            if (ModelState.IsValid)
            {
                
                if (ProductImage != null && ProductImage.Length > 0)
                {
                   
                    var fileName = Path.GetFileName(ProductImage.FileName);

                    
                    using (var stream = ProductImage.OpenReadStream())
                    {
                        
                        var blobUri = await _blobStorageService.UploadFileAsync(stream, fileName, "products");

                        var productEntity = new ProductEntity(ProductCategory, Guid.NewGuid().ToString())
                        {
                            Description = ProductDescription,
                            Name = ProductName,
                            Price = ProductPrice,
                            URL = blobUri 
                        };

                        
                        await _productTableService.InsertOrMergeProductAsync(productEntity);
                    }
                }

               
                return RedirectToPage("Success"); 
            }

            
            return RedirectToPage("Success");
        }
    }
}
