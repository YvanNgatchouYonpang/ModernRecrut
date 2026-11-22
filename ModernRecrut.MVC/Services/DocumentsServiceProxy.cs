
using ModernRecrut.MVC.Interfaces;

namespace ModernRecrut.MVC.Services
{
    public class DocumentsServiceProxy : IDocumentsService
    {
        private readonly HttpClient _httpClient;

        public DocumentsServiceProxy(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<string>> ObtenirDocumentsAsync(string userId)
        {
            // L'appel à Documents.API sera ajouté
            // lorsque la route sera confirmée.

            await Task.CompletedTask;

            return new List<string>();
        }
    }
}
