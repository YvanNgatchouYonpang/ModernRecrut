using Microsoft.EntityFrameworkCore;
using ModernRecrut.Postulations.API.Data;
using ModernRecrut.Postulations.API.Interfaces;
using ModernRecrut.Postulations.API.Models;

namespace ModernRecrut.Postulations.API.Services
{
     public class PostulationService : IPostulationService
        {
            private readonly PostulationDbContext _context;
            private readonly IEvaluationService _evaluationService;

            public PostulationService(
                PostulationDbContext context,
                IEvaluationService evaluationService)
            {
                _context = context;
                _evaluationService = evaluationService;
            }

            public async Task<IEnumerable<Postulation>> ObtenirTousAsync()
            {
                return await _context.Postulations
                    .Include(p => p.Note)
                    .ToListAsync();
            }

            public async Task<Postulation?> ObtenirSelonIdAsync(string id)
            {
                return await _context.Postulations
                    .Include(p => p.Note)
                    .FirstOrDefaultAsync(p => p.ID == id);
            }

        public async Task<Postulation> AjouterAsync(Postulation postulation)
        {
           
            postulation.Note = _evaluationService.GenererEvaluation(
                postulation.PretentionSalariale
            );

            _context.Postulations.Add(postulation);

            await _context.SaveChangesAsync();

            return postulation;
           
        }

        public async Task<bool> ModifierAsync(string id, Postulation postulation)
            {
                var existante = await _context.Postulations
                    .FirstOrDefaultAsync(p => p.ID == id);

                if (existante == null)
                    return false;

                existante.IdCandidat = postulation.IdCandidat;
                existante.OffreEmploiID = postulation.OffreEmploiID;
                existante.PretentionSalariale = postulation.PretentionSalariale;
                existante.DateDisponibilite = postulation.DateDisponibilite;

                await _context.SaveChangesAsync();

                return true;
            }

            public async Task<bool> SupprimerAsync(string id)
            {
                var postulation = await _context.Postulations
                    .FirstOrDefaultAsync(p => p.ID == id);

                if (postulation == null)
                    return false;

                _context.Postulations.Remove(postulation);

                await _context.SaveChangesAsync();

                return true;
            }
     }
}
