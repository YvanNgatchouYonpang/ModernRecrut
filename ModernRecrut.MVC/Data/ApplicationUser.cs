using Microsoft.AspNetCore.Identity;

namespace ModernRecrut.MVC.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public string Nom { get; set; } = string.Empty;

    public string Prenom { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;
}
