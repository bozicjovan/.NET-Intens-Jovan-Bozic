using System.Collections.Generic;

namespace Jovan_Bozic_Solution
{
    public interface ICandidateRepository
    {
        List<Candidate> GetAllCandidates();
        Candidate GetCandidateById(int id);
        void AddCandidate(Candidate candidate);
        void UpdateCandidate(int id, Candidate candidate);
        void DeleteCandidate(int id);
    }
}
