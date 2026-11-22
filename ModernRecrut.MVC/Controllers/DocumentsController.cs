using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModernRecrut.MVC.Interfaces;
using ModernRecrut.MVC.ViewModels;
using System.Security.Claims;


namespace ModernRecrut.MVC.Controllers
{
    public class DocumentsController : Controller
    {

        private readonly IDocumentsService _documentsService;

        public DocumentsController(IDocumentsService documentsService)
        {
            _documentsService = documentsService;
        }



        [HttpGet]
        [Authorize(Roles = "Candidat,Admin")]
        public async Task<IActionResult> Index()
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            List<string> nomsFichiers =
                await _documentsService.ObtenirDocumentsAsync(userId);

            var documents = new List<DocumentViewModel>();

            foreach (string nomFichier in nomsFichiers)
            {
                documents.Add(new DocumentViewModel
                {
                    NomFichier = nomFichier
                });
            }

            return View(documents);
        }




        [HttpGet]
        [Authorize(Roles = "Candidat,Admin")]
        public IActionResult Ajouter()
        {
            return View();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Candidat,Admin")]
        public IActionResult Ajouter(DocumentUploadViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string extension = Path.GetExtension(model.Document.FileName)
                                   .ToLowerInvariant();

            string[] extensionsAutorisees = { ".pdf", ".doc", ".docx" };

            if (!extensionsAutorisees.Contains(extension))
            {
                ModelState.AddModelError(
                    "Document",
                    "Seuls les fichiers Word et PDF sont autorisés."
                );

                return View(model);
            }

            // L'envoi vers Documents.API sera ajouté ensuite.

            return View(model);
        }



    }
}
