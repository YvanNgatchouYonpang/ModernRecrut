namespace ModernRecrut.MVC.Interfaces
{
    public interface IDocumentsService
    {
        Task<List<string>> ObtenirDocumentsAsync(string userId);
    }
}
