
namespace ModernRecrut.MVC.Interfaces
{
    public interface IConsultationDocumentsService
    {
        Task<bool> PossedeDocumentAsync(
            string idUtilisateur,
            string typeDocument);
    }
}
