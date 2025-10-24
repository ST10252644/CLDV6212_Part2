using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Azure.Storage.Files.Shares;
using System.IO;
using System.Threading.Tasks;
using Azure;

namespace CLDV6212_POE.Pages
{
    public class ContactModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public ContactModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Message { get; set; }

        [BindProperty]
        public IFormFile File { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                if (File != null && File.Length > 0)
                {
                    string connectionString = _configuration.GetConnectionString("AzureStorageConnection");
                    ShareClient share = new ShareClient(connectionString, "myfileshare");
                    await share.CreateIfNotExistsAsync(); 

                    ShareDirectoryClient directory = share.GetDirectoryClient("mydirectory");
                    await directory.CreateIfNotExistsAsync(); 

                    ShareFileClient fileClient = directory.GetFileClient(File.FileName);
                    using (var stream = File.OpenReadStream())
                    {
                        await fileClient.CreateAsync(stream.Length); 
                        await fileClient.UploadRangeAsync(new HttpRange(0, stream.Length), stream);
                    }

                    TempData["Success"] = "Your message has been sent successfully!";
                }
                else
                {
                    TempData["Error"] = "Please upload a valid file.";
                }
                return RedirectToPage();
            }

            return Page();
        }
    }
}
