using System.Collections.Generic;

namespace Jovan_Bozic_Solution
{
    public interface ISkillService
    {
        List<SkillDTO> GetAllSkills();
        SkillDTO GetSkillById(int id);
        void AddSkill(SkillDTO skill);
        void UpdateSkill(int id, SkillDTO skill);
        void DeleteSkill(int id);
    }
}
