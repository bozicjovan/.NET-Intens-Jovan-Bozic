using System.Collections.Generic;

namespace Jovan_Bozic_Solution
{
    public interface ICandidateRepository
    {
        List<Candidate> GetAll();
        Candidate GetById(int id);
        Candidate Create(Candidate candidate);
        Candidate Update(int id, Candidate candidate);
        void Delete(int id);
    }
}
