using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ModernRecrut.MVC.Controllers
{
    public class PostulationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


        [Authorize(Roles = "Candidat,Admin")]
        public IActionResult Postuler()
        {
            return View();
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
