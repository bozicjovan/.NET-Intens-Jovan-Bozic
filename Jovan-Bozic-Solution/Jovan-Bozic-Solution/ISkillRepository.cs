using System.Collections.Generic;

namespace Jovan_Bozic_Solution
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
