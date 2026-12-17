
using ModernRecrut.MVC.Interfaces;
using ModernRecrut.MVC.Models;

namespace ModernRecrut.MVC.Services
{
    public class PostulationServiceProxy : IPostulationService
    {
        private readonly HttpClient _httpClient;

        public PostulationServiceProxy(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public Task<List<Postulation>> ObtenirTousAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Postulation?> ObtenirSelonIdAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task AjouterAsync(Postulation postulation)
        {
            throw new NotImplementedException();
        }

        public Task ModifierAsync(Postulation postulation)
        {
            throw new NotImplementedException();
        }

        public Task SupprimerAsync(string id)
        {
            throw new NotImplementedException();
        }
    }
}
