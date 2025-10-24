using CLDV6212_POE.Models;
using CLDV6212_POE.Services; // Make sure to include this namespace
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace CLDV6212_POE.Models
{
    public class AdminModel : PageModel
    {
        private readonly string storageConnectionString = "YourConnectionStringHere"; // Replace with your Azure storage connection string
        private readonly BlobStorageService blobStorageService;
        private readonly ProductTableService productTableService;

        public AdminModel()
        {
            blobStorageService = new BlobStorageService(storageConnectionString);
            productTableService = new ProductTableService(storageConnectionString, "Products");
        }

        public async Task<IActionResult> OnPostAsync(IFormFile productImage, string productName, string productCategory, string productDescription, decimal productPrice)
        {
            if (productImage == null || productImage.Length == 0)
            {
                ModelState.AddModelError("productImage", "Image is required.");
                return Page();
            }

            // Generate a unique name for the image
            var blobName = Guid.NewGuid().ToString() + Path.GetExtension(productImage.FileName);
            string imageUrl;

            // Upload the image to Azure Blob Storage
            using (var stream = productImage.OpenReadStream())
            {
                imageUrl = await blobStorageService.UploadFileAsync(stream, blobName, "product-images"); // Specify the container name
            }

            // Create a new product entity
            var productId = Guid.NewGuid().ToString(); // Generate a unique ID for RowKey
            var productEntity = new ProductEntity(productCategory, productId)
            {
                Name = productName,
                Description = productDescription,
                Price = productPrice,
                URL = imageUrl
            };

            // Insert or merge the product entity into Azure Table Storage
            await productTableService.InsertOrMergeProductAsync(productEntity);

            return RedirectToPage("Admin"); // Redirect to the admin page after submission
        }
    }
}
