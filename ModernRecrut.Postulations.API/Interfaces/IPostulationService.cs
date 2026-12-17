using ModernRecrut.Postulations.API.Models;

namespace ModernRecrut.Postulations.API.Interfaces
{
    public interface IPostulationService
    {
        Task<IEnumerable<Postulation>> ObtenirTousAsync();

        Task<Postulation?> ObtenirSelonIdAsync(string id);

        Task<Postulation> AjouterAsync(Postulation postulation);

        Task<bool> ModifierAsync(string id, Postulation postulation);

        Task<bool> SupprimerAsync(string id);
    }
}
