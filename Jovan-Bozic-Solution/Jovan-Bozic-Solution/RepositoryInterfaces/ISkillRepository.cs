using System.Collections.Generic;
using Jovan_Bozic_Solution.Domain;

namespace Jovan_Bozic_Solution.RepositoryInterfaces
{
    public interface ISkillRepository
    {
        List<Skill> GetAll();
        Skill GetById(int id);
        Skill Create(Skill skill);
        Skill Update(int id, Skill skill);
        void Delete(int id);
    }
}
