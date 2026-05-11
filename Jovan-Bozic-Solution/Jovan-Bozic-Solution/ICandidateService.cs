using System.Collections.Generic;

namespace Jovan_Bozic_Solution
{
    public interface ICandidateService
    {
        List<CandidateDTO> GetAllCandidates();
        CandidateDTO GetCandidateById(int id);
        void AddCandidate(CandidateDTO candidate);
        void UpdateCandidate(int id, CandidateDTO candidate);
        void DeleteCandidate(int id);
    }
}
