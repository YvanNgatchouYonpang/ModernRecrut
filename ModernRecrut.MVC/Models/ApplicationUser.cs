using Microsoft.AspNetCore.Identity;

namespace ModernRecrut.MVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Nom { get; set; } = string.Empty;

        public string Prenom { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;
    }
}

