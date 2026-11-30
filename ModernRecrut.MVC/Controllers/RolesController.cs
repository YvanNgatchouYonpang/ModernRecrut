using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ModernRecrut.MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RolesController : Controller
    {

        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<EmploisController> _logger;

        private readonly UserManager<ModernRecrut.MVC.Data.ApplicationUser> _userManager;


        public RolesController(
            RoleManager<IdentityRole> roleManager,
            UserManager<ModernRecrut.MVC.Data.ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }


        public IActionResult Index()
        {
            var roles = _roleManager.Roles.ToList();
            _logger.LogInformation(
                   "Consultation des roles par {user}", _userManager.GetUserName(User)

               );
            return View(roles);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string nomRole)
        {
            // Vérifier que le nom du rôle n'est pas vide
            if (string.IsNullOrWhiteSpace(nomRole))
            {
                ModelState.AddModelError("", "Le nom du rôle est obligatoire.");
                return View();
            }

            nomRole = nomRole.Trim();

            // Vérifier si le rôle existe déjà
            if (await _roleManager.RoleExistsAsync(nomRole))
            {
                ModelState.AddModelError("", "Ce rôle existe déjà.");
                return View();
            }

            // Créer le nouveau rôle
            var resultat = await _roleManager.CreateAsync(
                new IdentityRole(nomRole));

            if (resultat.Succeeded)
            {
                _logger.LogInformation(
                   "Creation d'un role par {user}", _userManager.GetUserName(User)

               );
                return RedirectToAction(nameof(Index));
            }

            // Afficher les erreurs éventuelles
            foreach (var erreur in resultat.Errors)
            {
                ModelState.AddModelError("", erreur.Description);
            }

            return View();
        }


        [HttpGet]
        public IActionResult AssignRole()
        {
            // Récupérer les utilisateurs
            ViewBag.Utilisateurs = _userManager.Users
                .ToList()
                .Select(u => new SelectListItem
                {
                    Value = u.Id,
                    Text = u.Email ?? u.UserName ?? u.Id
                })
                .ToList();

            // Récupérer les rôles
            ViewBag.Roles = _roleManager.Roles
                .ToList()
                .Select(r => new SelectListItem
                {
                    Value = r.Name!,
                    Text = r.Name!
                })
                .ToList();

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(string userId, string roleName)
        {
            // Préparer les listes pour réafficher le formulaire si nécessaire
            void ChargerListes()
            {
                ViewBag.Utilisateurs = _userManager.Users
                    .ToList()
                    .Select(u => new SelectListItem
                    {
                        Value = u.Id,
                        Text = u.Email ?? u.UserName ?? u.Id
                    })
                    .ToList();

                ViewBag.Roles = _roleManager.Roles
                    .ToList()
                    .Select(r => new SelectListItem
                    {
                        Value = r.Name!,
                        Text = r.Name!
                    })
                    .ToList();
            }

            // Vérifier les valeurs reçues
            if (string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(roleName))
            {
                ModelState.AddModelError("", "Veuillez sélectionner un utilisateur et un rôle.");
                ChargerListes();
                return View();
            }

            // Rechercher l'utilisateur
            var utilisateur = await _userManager.FindByIdAsync(userId);

            if (utilisateur == null)
            {
                ModelState.AddModelError("", "Utilisateur introuvable.");
                ChargerListes();
                return View();
            }

            // Vérifier que le rôle existe
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                ModelState.AddModelError("", "Le rôle sélectionné n'existe pas.");
                ChargerListes();
                return View();
            }

            // Vérifier si l'utilisateur possède déjà ce rôle
            if (await _userManager.IsInRoleAsync(utilisateur, roleName))
            {
                ModelState.AddModelError("", "Cet utilisateur possède déjà ce rôle.");
                ChargerListes();
                return View();
            }

            // Attribuer le rôle
            var resultat = await _userManager.AddToRoleAsync(utilisateur, roleName);

            if (resultat.Succeeded)
            {
                _logger.LogInformation(
                   "Attribution d'un role a {nom} {prenom} par {admin}", utilisateur.Nom, utilisateur.Prenom, _userManager.GetUserName(User)

               );
                TempData["SuccessMessage"] = "Le rôle a été attribué avec succès.";
                return RedirectToAction(nameof(Index));
            }

            // Afficher les erreurs éventuelles
            foreach (var erreur in resultat.Errors)
            {
                ModelState.AddModelError("", erreur.Description);
            }

            ChargerListes();
            return View();
        }



    }
}
