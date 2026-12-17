using ModernRecrut.Postulations.API.Interfaces;
using ModernRecrut.Postulations.API.Models;

namespace ModernRecrut.Postulations.API.Services
{
    public class GenererEvaluationService : IEvaluationService
    {
        public Note GenererEvaluation(decimal pretentionSalariale)
        {
            string message;

            if (pretentionSalariale < 20000)
            {
                message = "Salaire inférieur à la norme";
            }
            else if (pretentionSalariale >= 20000 && pretentionSalariale < 40000)
            {
                message = "Salaire proche mais inférieur à la norme";
            }
            else if (pretentionSalariale >= 40000 && pretentionSalariale < 80000)
            {
                message = "Salaire dans la norme";
            }
            else if (pretentionSalariale >= 80000 && pretentionSalariale < 100000)
            {
                message = "Salaire proche mais supérieur à la norme";
            }
            else
            {
                message = "Salaire supérieur à la norme";
            }

            return new Note
            {
                NoteTexte = message,
                NomEmeteur = "ApplicationPostulation"
            };
        }
    }
}
