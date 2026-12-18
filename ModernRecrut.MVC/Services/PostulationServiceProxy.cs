
using ModernRecrut.MVC.Interfaces;
using ModernRecrut.MVC.Models;
using System.Net;

namespace ModernRecrut.MVC.Services
{
    public class PostulationServiceProxy : IPostulationService
    {
        private readonly HttpClient _httpClient;
        private readonly string _postulationsApiUrl = "api/Postulations";

        public PostulationServiceProxy(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Récupérer toutes les postulations
        public async Task<List<Postulation>> ObtenirTousAsync()
        {
            var result = await _httpClient
                .GetFromJsonAsync<List<Postulation>>(
                    $"{_postulationsApiUrl}");

            return result ?? new List<Postulation>();
        }

        // Récupérer une postulation par son identifiant
        public async Task<Postulation?> ObtenirSelonIdAsync(string id)
        {
            var response = await _httpClient.GetAsync(
                $"{_postulationsApiUrl}/{Uri.EscapeDataString(id)}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<Postulation>();
        }

        // Ajouter une postulation
        public async Task AjouterAsync(Postulation postulation)
        {
            var donnees = new
            {
                IdCandidat = postulation.IdCandidat,
                OffreEmploiID = postulation.OffreEmploiID,
                PretentionSalariale = postulation.PretentionSalariale,
                DateDisponibilite = postulation.DateDisponibilite
            };
            Console.WriteLine(
    $"Offre sélectionnée : {postulation.OffreEmploiID}");
            var response = await _httpClient.PostAsJsonAsync(
                $"{_postulationsApiUrl}",
                donnees);

            response.EnsureSuccessStatusCode();

            var resultat = await response.Content
                .ReadFromJsonAsync<Postulation>();

            if (resultat != null)
                postulation.Id = resultat.Id;
        }

        // Modifier une postulation
        public async Task ModifierAsync(Postulation postulation)
        {
            var donnees = new
            {
                IdCandidat = postulation.IdCandidat,
                OffreEmploiID = postulation.OffreEmploiID,
                PretentionSalariale = postulation.PretentionSalariale,
                DateDisponibilite = postulation.DateDisponibilite
            };

            var response = await _httpClient.PutAsJsonAsync(
                $"{_postulationsApiUrl}/{Uri.EscapeDataString(postulation.Id)}",
                donnees);

            response.EnsureSuccessStatusCode();
        }

        // Supprimer une postulation
        public async Task SupprimerAsync(string id)
        {
            var response = await _httpClient.DeleteAsync(
                $"{_postulationsApiUrl}/{Uri.EscapeDataString(id)}");

            response.EnsureSuccessStatusCode();
        }
    }
}
