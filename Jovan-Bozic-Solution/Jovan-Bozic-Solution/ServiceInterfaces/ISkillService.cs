using System.Collections.Generic;
using Jovan_Bozic_Solution.DTOs;

namespace Jovan_Bozic_Solution.ServiceInterfaces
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
