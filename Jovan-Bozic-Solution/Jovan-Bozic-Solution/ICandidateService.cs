using System.Collections.Generic;

namespace Jovan_Bozic_Solution
{
    public interface ICandidateService
    {
        List<CandidateDTO> GetAll();
        CandidateDTO GetById(int id);
        CandidateDTO Create(CandidateDTO candidate);
        CandidateDTO Update(int id, CandidateDTO candidate);
        void Delete(int id);
    }
}
