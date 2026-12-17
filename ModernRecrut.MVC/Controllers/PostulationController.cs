using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ModernRecrut.MVC.Models;
using System.Security.Claims;
using ModernRecrut.MVC.Interfaces;

namespace ModernRecrut.MVC.Controllers
{
    public class PostulationController : Controller
    {
        private readonly IConsultationDocumentsService _consultationDocumentsService;

        private readonly IPostulationService _postulationService;
        private readonly IEmploisService _emploisService;
        public PostulationController(
            IConsultationDocumentsService consultationDocumentsService,
            IPostulationService postulationService,
            IEmploisService emploisService)
        {
            _consultationDocumentsService = consultationDocumentsService;
            _postulationService = postulationService;
            _emploisService = emploisService;
        }

        [HttpGet]
        [Authorize(Roles = "Candidat,Admin")]
        public async Task<IActionResult> Index()
        {
            var idCandidat = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(idCandidat))
            {
                return Challenge();
            }

            var postulations = await _postulationService.ObtenirTousAsync();

            var postulationsCandidat = postulations
                .Where(p => p.IdCandidat == idCandidat)
                .ToList();

            return View(postulationsCandidat);
        }

        [HttpGet]
        [Authorize(Roles = "Candidat,Admin")]
        public IActionResult Postuler(int id)
        {
            var idCandidat = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(idCandidat))
            {
                return Challenge();
            }

            var postulation = new Postulation
            {
                IdCandidat = idCandidat,
                OffreDEmploiID = id
            };

            return View(postulation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Candidat,Admin")]
        public async Task<IActionResult> Postuler(Postulation postulation)
        {
            var idCandidat = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(idCandidat))
            {
                return Challenge();
            }

            postulation.IdCandidat = idCandidat;

            ModelState.Remove(nameof(Postulation.IdCandidat));

            // Vérification du CV
            if (!await _consultationDocumentsService
                .PossedeDocumentAsync(idCandidat, "CV"))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Un CV est obligatoire pour postuler. Veuillez déposer au préalable un CV dans votre espace Documents");
            }

            // Vérification de la lettre de motivation
            if (!await _consultationDocumentsService
                .PossedeDocumentAsync(idCandidat, "Lettre de motivation"))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Une lettre de motivation est obligatoire pour postuler. Veuillez déposer au préalable une lettre de motivation dans votre espace Documents");
            }

            // Vérification de la date de disponibilité
            var dateDuJour = DateTime.Today;
            var dateLimite = dateDuJour.AddDays(45);

            if (postulation.DateDisponibilite.Date <= dateDuJour ||
                postulation.DateDisponibilite.Date > dateLimite)
            {
                ModelState.AddModelError(
                    nameof(Postulation.DateDisponibilite),
                    $"La date de disponibilité doit être supérieure à la date du jour et inférieure au {dateLimite:dd/MM/yyyy}");
            }


            // Vérification de la prétention salariale
            if (postulation.PretentionSalariale > 150000)
            {
                ModelState.AddModelError(
                    nameof(Postulation.PretentionSalariale),
                    "Votre présentation salariale est au-delà de nos limites");
            }

            // Vérification de la validité du formulaire
            if (!ModelState.IsValid)
            {
                return View(postulation);
            }


            // Vérification de l'existence de l'offre d'emploi
            var emplois = await _emploisService.ObtenirTout();

            if (!emplois.Any(e => e.Id == postulation.OffreDEmploiID))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "L'offre d'emploi sélectionnée n'existe pas.");

                return View(postulation);
            }


            // Enregistrement de la postulation
            await _postulationService.AjouterAsync(postulation);

            // Redirection vers la liste des postulations
            return RedirectToAction(nameof(Index));


        }


        [HttpGet]
        [Authorize(Roles = "Candidat,Admin")]
        public async Task<IActionResult> Modifier(string id)
        {
            var idCandidat = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(idCandidat))
            {
                return Challenge();
            }

            var postulation = await _postulationService.ObtenirSelonIdAsync(id);

            if (postulation == null)
            {
                return NotFound();
            }

            // Vérification de l'appartenance de la postulation
            if (postulation.IdCandidat != idCandidat)
            {
                return Forbid();
            }

            // Vérification de la règle des cinq jours
            var dateDuJour = DateTime.Today;
            var dateMinimum = dateDuJour.AddDays(-5);
            var dateMaximum = dateDuJour.AddDays(5);

            if (postulation.DateDisponibilite.Date >= dateMinimum &&
                postulation.DateDisponibilite.Date <= dateMaximum)
            {
                return Forbid();
            }


            return View(postulation);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Candidat,Admin")]
        public async Task<IActionResult> Modifier(Postulation postulation)
        {
            var idCandidat = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(idCandidat))
            {
                return Challenge();
            }

            // Vérification de l'existence de la postulation
            var postulationExistante =
                await _postulationService.ObtenirSelonIdAsync(postulation.Id);

            if (postulationExistante == null)
            {
                return NotFound();
            }

            // Vérification de l'appartenance de la postulation
            if (postulationExistante.IdCandidat != idCandidat)
            {
                return Forbid();
            }

            // Vérification de la règle des cinq jours
            var dateDuJour = DateTime.Today;
            var dateMinimum = dateDuJour.AddDays(-5);
            var dateMaximum = dateDuJour.AddDays(5);

            if (postulationExistante.DateDisponibilite.Date >= dateMinimum &&
                postulationExistante.DateDisponibilite.Date <= dateMaximum)
            {
                return Forbid();
            }

            // Conservation des informations originales
            postulation.Id = postulationExistante.Id;
            postulation.IdCandidat = postulationExistante.IdCandidat;
            postulation.OffreDEmploiID = postulationExistante.OffreDEmploiID;

            ModelState.Remove(nameof(Postulation.Id));
            ModelState.Remove(nameof(Postulation.IdCandidat));
            ModelState.Remove(nameof(Postulation.OffreDEmploiID));

            // Vérification du CV
            if (!await _consultationDocumentsService
                .PossedeDocumentAsync(idCandidat, "CV"))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Un CV est obligatoire pour postuler. Veuillez déposer au préalable un CV dans votre espace Documents");
            }

            // Vérification de la lettre de motivation
            if (!await _consultationDocumentsService
                .PossedeDocumentAsync(idCandidat, "Lettre de motivation"))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Une lettre de motivation est obligatoire pour postuler. Veuillez déposer au préalable une lettre de motivation dans votre espace Documents");
            }

            // Vérification de la date de disponibilité
            var dateLimite = dateDuJour.AddDays(45);

            if (postulation.DateDisponibilite.Date <= dateDuJour ||
                postulation.DateDisponibilite.Date > dateLimite)
            {
                ModelState.AddModelError(
                    nameof(Postulation.DateDisponibilite),
                    $"La date de disponibilité doit être supérieure à la date du jour et inférieure au {dateLimite:dd/MM/yyyy}");
            }

            // Vérification de la prétention salariale
            if (postulation.PretentionSalariale > 150000)
            {
                ModelState.AddModelError(
                    nameof(Postulation.PretentionSalariale),
                    "Votre présentation salariale est au-delà de nos limites");
            }

            // Vérification de la validité du formulaire
            if (!ModelState.IsValid)
            {
                return View(postulation);
            }

            // Enregistrement des modifications
            await _postulationService.ModifierAsync(postulation);

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        [Authorize(Roles = "Candidat,Admin")]
        public async Task<IActionResult> Supprimer(string id)
        {
            var idCandidat = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(idCandidat))
            {
                return Challenge();
            }

            // Vérification de l'existence de la postulation
            var postulation = await _postulationService.ObtenirSelonIdAsync(id);

            if (postulation == null)
            {
                return NotFound();
            }

            // Vérification de l'appartenance de la postulation
            if (postulation.IdCandidat != idCandidat)
            {
                return Forbid();
            }

            // Vérification de la règle des cinq jours
            var dateDuJour = DateTime.Today;
            var dateMinimum = dateDuJour.AddDays(-5);
            var dateMaximum = dateDuJour.AddDays(5);

            if (postulation.DateDisponibilite.Date >= dateMinimum &&
                postulation.DateDisponibilite.Date <= dateMaximum)
            {
                return Forbid();
            }

            return View(postulation);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Candidat,Admin")]
        public async Task<IActionResult> Supprimer(Postulation postulation)
        {
            var idCandidat = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(idCandidat))
            {
                return Challenge();
            }

            // Vérification de l'existence de la postulation
            var postulationExistante = await _postulationService.ObtenirSelonIdAsync(postulation.Id);

            if (postulation == null)
            {
                return NotFound();
            }

            // Vérification de l'appartenance de la postulation
            if (postulation.IdCandidat != idCandidat)
            {
                return Forbid();
            }

            // Vérification de la règle des cinq jours
            var dateDuJour = DateTime.Today;
            var dateMinimum = dateDuJour.AddDays(-5);
            var dateMaximum = dateDuJour.AddDays(5);

            if (postulation.DateDisponibilite.Date >= dateMinimum &&
                postulation.DateDisponibilite.Date <= dateMaximum)
            {
                return Forbid();
            }

            // Suppression de la postulation
            await _postulationService.SupprimerAsync(postulation.Id);

            return RedirectToAction(nameof(Index));
        }





        [Authorize(Roles = "Employe,Admin")]
        public IActionResult ListePostulations()
        {
            return View();
        }


        [Authorize(Roles = "Employe,RH,Admin")]
        public IActionResult Notes()
        {
            // L'administrateur peut accéder à toutes les actions
            if (User.IsInRole("Admin"))
            {
                return View();
            }

            // Un employé doit également posséder le rôle RH
            if (User.IsInRole("Employe") && User.IsInRole("RH"))
            {
                return View();
            } 

            // Refuser l'accès aux autres utilisateurs
            return Forbid();
        }



    }
}
