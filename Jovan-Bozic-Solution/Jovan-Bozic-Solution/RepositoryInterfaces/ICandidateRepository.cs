using System.Collections.Generic;
using Jovan_Bozic_Solution.Domain;

namespace Jovan_Bozic_Solution.RepositoryInterfaces
{
    public interface ICandidateRepository
    {
        List<Candidate> GetAll();
        Candidate GetById(int id);
        Candidate Create(Candidate candidate);
        Candidate Update(int id, Candidate candidate);
        void Delete(int id);
        bool AddSkillToCandidate(int candidateId, int skillId);
        bool RemoveSkillFromCandidate(int candidateId, int skillId);

        Candidate GetCandidateByFullNameOrSkill(string fullName, int skillId);
    }
}
