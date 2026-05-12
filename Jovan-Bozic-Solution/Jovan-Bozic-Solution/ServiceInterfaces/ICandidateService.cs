using System.Collections.Generic;
using Jovan_Bozic_Solution.DTOs;

namespace Jovan_Bozic_Solution.ServiceInterfaces
{
    public interface ICandidateService
    {
        List<CandidateDTO> GetAll();
        CandidateDTO GetById(int id);
        CandidateDTO Create(CandidateDTO candidate);
        CandidateDTO Update(int id, CandidateDTO candidate);
        void Delete(int id);
        bool AddSkillToCandidate(int candidateId, int skillId);
        bool RemoveSkillFromCandidate(int candidateId, int skillId);
        CandidateDTO GetCandidateByFullNameOrSkill(string fullName, int skillId);
    }
}
