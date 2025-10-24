using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CLDV6212_POE.Models
{
    public class ContactModel
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Message { get; set; }

        [Required]
        public IFormFile File { get; set; }
    }
}
