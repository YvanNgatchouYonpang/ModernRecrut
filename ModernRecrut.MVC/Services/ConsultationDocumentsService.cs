
using Microsoft.EntityFrameworkCore;
using ModernRecrut.MVC.Data;
using ModernRecrut.MVC.Interfaces;

namespace ModernRecrut.MVC.Services
{
    public class ConsultationDocumentsService
        : IConsultationDocumentsService
    {
        private readonly ApplicationDbContext _context;

        public ConsultationDocumentsService(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> PossedeDocumentAsync(
            string idUtilisateur,
            string typeDocument)
        {
            return await _context.Documents.AnyAsync(d =>
                d.IdUtilisateur == idUtilisateur &&
                d.Type == typeDocument &&
                d.Chemin != null &&
                d.Chemin != "");
        }
    }
}
