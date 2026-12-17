using ModernRecrut.MVC.Models;

namespace ModernRecrut.MVC.Interfaces
{
    public interface IPostulationService
    {
        Task<List<Postulation>> ObtenirTousAsync();

        Task<Postulation?> ObtenirSelonIdAsync(string id);

        Task AjouterAsync(Postulation postulation);

        Task ModifierAsync(Postulation postulation);

        Task SupprimerAsync(string id);
    }
}
