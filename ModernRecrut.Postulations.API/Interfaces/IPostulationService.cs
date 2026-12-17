using ModernRecrut.Postulations.API.Models;

namespace ModernRecrut.Postulations.API.Interfaces
{
    public interface IPostulationService
    {
        Task<IEnumerable<Postulation>> ObtenirToutes();

        Task<Postulation?> ObtenirSelonId(string id);

        Task<Postulation> Ajouter(Postulation postulation);

        Task<bool> Modifier(string id, Postulation postulation);

        Task<bool> Supprimer(string id);
    }
}
