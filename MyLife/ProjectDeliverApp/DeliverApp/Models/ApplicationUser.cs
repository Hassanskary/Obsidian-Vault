using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeliverApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Address { get; set; }

        public string RoleType { get; set; } = "Customer";

        public string? OwnershipDocumentUrl { get; set; } 

        [NotMapped]
        public IFormFile? OwnershipDocumentFile { get; set; } 

        public string? LicenseDocumentUrl { get; set; } 

        [NotMapped]
        public IFormFile? LicenseDocumentFile { get; set; }
    }
}
