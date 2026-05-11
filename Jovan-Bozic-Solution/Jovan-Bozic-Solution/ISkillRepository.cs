using System.Collections.Generic;

namespace Jovan_Bozic_Solution
{
    public interface ISkillRepository
    {
        List<Skill> GetAllSkills();
        Skill GetSkillById(int id);
        void AddSkill(Skill skill);
        void UpdateSkill(int id, Skill skill);
        void DeleteSkill(int id);
    }
}
