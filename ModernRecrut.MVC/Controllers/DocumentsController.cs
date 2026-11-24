using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModernRecrut.MVC.Data;
using ModernRecrut.MVC.Interfaces;
using ModernRecrut.MVC.Models;
using ModernRecrut.MVC.Services;
using ModernRecrut.MVC.ViewModels;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace ModernRecrut.MVC.Controllers
{
    public class DocumentsController : Controller
    {

        private readonly IDocumentsService _documentsService;
        private readonly ApplicationDbContext _context;

        public DocumentsController(
            IDocumentsService documentsService,
            ApplicationDbContext context)
        {
            _documentsService = documentsService;
            _context = context;
        }



        [HttpGet]
        [Authorize(Roles = "Candidat,Admin")]
        public async Task<IActionResult> Index()
        {
            var idUtilisateur =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(idUtilisateur))
                return Unauthorized();

            var documents = await _context.Documents
                .Where(d => d.IdUtilisateur == idUtilisateur)
                .Select(d => new DocumentViewModel
                {
                    Type = d.Type,
                    Chemin = d.Chemin
                })
                .ToListAsync();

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
        public async Task<IActionResult> Ajouter(DocumentUploadViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var idUtilisateur =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(idUtilisateur))
                return Unauthorized();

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

            // Envoi du fichier à l'API
            var chemin = await _documentsService.EnregistrerDocument(
                idUtilisateur,
                model);

            // Enregistrement des informations dans la BD MVC
            var document = new Document
            {
                Id = Guid.NewGuid(),
                IdUtilisateur = idUtilisateur,
                Type = model.TypeDocument,
                Chemin = chemin
            };

            _context.Documents.Add(document);

            await _context.SaveChangesAsync();

            TempData["Message"] =
                "Document enregistré avec succès.";

            return RedirectToAction("Index");

        }
    }
}
