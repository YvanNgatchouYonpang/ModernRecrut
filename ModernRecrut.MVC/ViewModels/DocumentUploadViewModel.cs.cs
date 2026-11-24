
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ModernRecrut.MVC.ViewModels
{
    public class DocumentUploadViewModel
    {

        [Required(ErrorMessage = "Veuillez sélectionner un type de document.")]
        public string TypeDocument { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez sélectionner un document.")]
        public IFormFile Document { get; set; } = default!;
    }
}
