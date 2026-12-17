using ModernRecrut.Postulations.API.Models;

namespace ModernRecrut.Postulations.API.Interfaces
{
    public interface IEvaluationService
    {
        Note GenererEvaluation(decimal pretentionSalariale);
    }
}
