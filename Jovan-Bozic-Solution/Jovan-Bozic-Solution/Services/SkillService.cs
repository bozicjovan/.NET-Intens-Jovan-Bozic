using AutoMapper;
using Jovan_Bozic_Solution.Domain;
using Jovan_Bozic_Solution.DTOs;
using Jovan_Bozic_Solution.RepositoryInterfaces;
using Jovan_Bozic_Solution.ServiceInterfaces;
using System.Collections.Generic;

namespace Jovan_Bozic_Solution.Services
{
    public class SkillService : ISkillService
    {
        private readonly ISkillRepository _skillRepository;
        private readonly IMapper _mapper;

        public SkillService(ISkillRepository skillRepository, IMapper mapper)
        {
            _skillRepository = skillRepository;
            _mapper = mapper;
        }

        public SkillDTO Create(SkillDTO skill)
        {
            var result = _skillRepository.Create(_mapper.Map<Skill>(skill));
            return _mapper.Map<SkillDTO>(result);
        }

        public void Delete(int id)
        {
            _skillRepository.Delete(id);
        }

        public List<SkillDTO> GetAll()
        {
            var result = _skillRepository.GetAll();
            return _mapper.Map<List<SkillDTO>>(result);
        }

        public SkillDTO GetById(int id)
        {
            var result = _skillRepository.GetById(id);
            return _mapper.Map<SkillDTO>(result);
        }

        public SkillDTO Update(int id, SkillDTO skill)
        {
            var result = _skillRepository.Update(id, _mapper.Map<Skill>(skill));
            return _mapper.Map<SkillDTO>(result);
        }
    }
}
