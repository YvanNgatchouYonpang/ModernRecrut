using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ModernRecrut.Postulations.API.Interfaces;
using ModernRecrut.Postulations.API.Models;

namespace ModernRecrut.Postulations.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostulationsController : ControllerBase
    {
        private readonly IPostulationService _postulationService;

        public PostulationsController(IPostulationService postulationService)
        {
            _postulationService = postulationService;
        }

        /// <summary>
        /// Récupère toutes les postulations enregistrées dans la base de données.
        /// </summary>
        /// <remarks>
        /// Exemple de requête :
        ///
        /// GET /api/Postulations
        ///
        /// </remarks>
        /// <response code="200">Liste des postulations récupérée avec succès.</response>
        /// <response code="500">Oops! Le service est indisponible pour le moment.</response>
        // GET : api/Postulations
        [HttpGet]
        public async Task<IActionResult> ObtenirToutes()
        {
            var postulations = await _postulationService.ObtenirTousAsync();

            return Ok(postulations);
        }


        /// <summary>
        /// Récupère une postulation existante selon son identifiant.
        /// </summary>
        /// <remarks>
        /// Exemple de requête :
        ///
        /// GET /api/Postulations/abc123
        ///
        /// </remarks>
        /// <response code="200">Postulation récupérée avec succès.</response>
        /// <response code="404">Aucune postulation trouvée avec cet identifiant.</response>
        /// <response code="500">Oops! Le service est indisponible pour le moment.</response>
        // GET : api/Postulations/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenirSelonId(string id)
        {
            var postulation = await _postulationService.ObtenirSelonIdAsync(id);

            if (postulation == null)
                return NotFound(new { message = "Postulation introuvable." });

            return Ok(postulation);
        }


        /// <summary>
        /// Ajoute une nouvelle postulation dans la base de données.
        /// </summary>
        /// <remarks>
        /// Lors de l'ajout, une évaluation salariale est générée automatiquement.
        ///
        /// Exemple de requête :
        ///
        /// POST /api/Postulations
        ///
        /// {
        ///     "idCandidat": "CAND-001",
        ///     "offreEmploiID": 1,
        ///     "pretentionSalariale": 45000,
        ///     "dateDisponibilite": "2027-01-15T00:00:00"
        /// }
        ///
        /// </remarks>
        /// <response code="201">Postulation créée avec succès.</response>
        /// <response code="400">Erreur de validation des données.</response>
        /// <response code="500">Oops! Le service est indisponible pour le moment.</response>
        // POST : api/Postulations
        [HttpPost]
        public async Task<IActionResult> Ajouter([FromBody] Postulation postulation)
        {

            var resultat = await _postulationService.AjouterAsync(postulation);

            return CreatedAtAction(
                nameof(ObtenirSelonId),
                new { id = resultat.ID },
                resultat
            );
        }


        /// <summary>
        /// Modifie une postulation existante dans la base de données.
        /// </summary>
        /// <remarks>
        /// Exemple de requête :
        ///
        /// PUT /api/Postulations/abc123
        ///
        /// {
        ///     "idCandidat": "CAND-001",
        ///     "offreEmploiID": 1,
        ///     "pretentionSalariale": 50000,
        ///     "dateDisponibilite": "2027-02-01T00:00:00"
        /// }
        ///
        /// </remarks>
        /// <response code="204">Postulation modifiée avec succès.</response>
        /// <response code="404">Postulation introuvable.</response>
        /// <response code="400">Erreur de validation.</response>
        /// <response code="500">Oops! Le service est indisponible pour le moment.</response>
        // PUT : api/Postulations/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Modifier(
            string id,
            [FromBody] Postulation postulation)
        {
            var resultat = await _postulationService.ModifierAsync(id, postulation);

            if (!resultat)
                return NotFound(new { message = "Postulation introuvable." });

            return NoContent();
        }


        /// <summary>
        /// Supprime une postulation existante de la base de données.
        /// </summary>
        /// <remarks>
        /// Exemple de requête :
        ///
        /// DELETE /api/Postulations/abc123
        ///
        /// </remarks>
        /// <response code="204">Postulation supprimée avec succès.</response>
        /// <response code="404">Postulation introuvable.</response>
        /// <response code="500">Oops! Le service est indisponible pour le moment.</response>
        // DELETE : api/Postulations/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Supprimer(string id)
        {
            var resultat = await _postulationService.SupprimerAsync(id);

            if (!resultat)
                return NotFound(new { message = "Postulation introuvable." });

            return NoContent();
        }
    }
}
