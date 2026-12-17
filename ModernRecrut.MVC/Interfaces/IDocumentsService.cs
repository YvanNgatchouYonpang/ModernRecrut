using ModernRecrut.MVC.Models;
using ModernRecrut.MVC.ViewModels;

namespace ModernRecrut.MVC.Interfaces
{
    public interface IDocumentsService
    {
        Task<string?> EnregistrerDocument(string idUtilisateur, DocumentUploadViewModel documents);
        Task<List<string>> ObtenirDocumentsAsync(string idUtilisateur);
    }
}
