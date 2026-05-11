using System.Collections.Generic;

namespace Jovan_Bozic_Solution
{
    public interface ISkillService
    {
        List<SkillDTO> GetAll();
        SkillDTO GetById(int id);
        SkillDTO Create(SkillDTO skill);
        SkillDTO Update(int id, SkillDTO skill);
        void Delete(int id);
    }
}
