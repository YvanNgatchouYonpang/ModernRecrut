
using ModernRecrut.MVC.Interfaces;
using ModernRecrut.MVC.Models;
using ModernRecrut.MVC.ViewModels;

namespace ModernRecrut.MVC.Services
{
    public class DocumentsServiceProxy : IDocumentsService
    {
        private readonly HttpClient _httpClient;
        private readonly string _documentApiUrl = "api/Documents";

        public DocumentsServiceProxy(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        //public async Task<string?> EnregistrerDocument(string idUser, DocumentUploadViewModel document)
        //{
        //    if(document.Document==null || document.Document.Length == 0)
        //    {
        //        return null;
        //    }

        //    var doc = new
        //    {
        //        idUtilisateur = idUser,
        //        type = document.TypeDocument,
        //        file = document.Document
        //    };

        //    var response = await _httpClient.PostAsJsonAsync(_documentApiUrl, doc);

        //    if (!response.IsSuccessStatusCode)
        //        return null;
        //    var result = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        //    return result?["url"];
        //}


        public async Task<string?> EnregistrerDocument(string idUser,DocumentUploadViewModel document)
        {
            if (document.Document == null || document.Document.Length == 0)
            {
                return null;
            }

            using var contenu = new MultipartFormDataContent();

            contenu.Add( new StringContent(idUser), "IdUtilisateur");

            contenu.Add(new StringContent(document.TypeDocument), "TypeDocument");

            using var stream = document.Document.OpenReadStream();

            using var fichier = new StreamContent(stream);

            contenu.Add(fichier,"Fichier",document.Document.FileName);

            var response = await _httpClient.PostAsync(_documentApiUrl,contenu);

            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();

            return result != null && result.TryGetValue("url", out var url) ? url : null;
        }

        public async Task<List<string>> ObtenirDocumentsAsync(string idUtulisateur)
        {
            // L'appel à Documents.API sera ajouté
            // lorsque la route sera confirmée.

            await Task.CompletedTask;

            return new List<string>();
        }
    }
}
