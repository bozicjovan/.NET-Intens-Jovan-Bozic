using AutoMapper;
using Jovan_Bozic_Solution.Domain;
using Jovan_Bozic_Solution.DTOs;
using Jovan_Bozic_Solution.RepositoryInterfaces;
using Jovan_Bozic_Solution.ServiceInterfaces;
using System.Collections.Generic;

namespace Jovan_Bozic_Solution.Services
{
    public class CandidateService : ICandidateService
    {
        private readonly ICandidateRepository _candidateRepository;
        private readonly IMapper _mapper;

        public CandidateService(ICandidateRepository candidateRepository, IMapper mapper)
        {
            _candidateRepository = candidateRepository;
            _mapper = mapper;
        }

        public CandidateDTO Create(CandidateDTO candidate)
        {
            var result = _candidateRepository.Create(_mapper.Map<Candidate>(candidate));
            return _mapper.Map<CandidateDTO>(result);
        }

        public void Delete(int id)
        {
            _candidateRepository.Delete(id);
        }

        public List<CandidateDTO> GetAll()
        {
            var result = _candidateRepository.GetAll();
            return _mapper.Map<List<CandidateDTO>>(result);
        }

        public CandidateDTO GetById(int id)
        {
            var result = _candidateRepository.GetById(id);
            return _mapper.Map<CandidateDTO>(result);
        }

        public CandidateDTO Update(int id, CandidateDTO candidate)
        {
            var result = _candidateRepository.Update(id, _mapper.Map<Candidate>(candidate));
            return _mapper.Map<CandidateDTO>(result);
        }

        public bool AddSkillToCandidate(int candidateId, int skillId)
        {
            return _candidateRepository.AddSkillToCandidate(candidateId, skillId);
        }

        public bool RemoveSkillFromCandidate(int candidateId, int skillId)
        {
            return _candidateRepository.RemoveSkillFromCandidate(candidateId, skillId);
        }

        public CandidateDTO GetCandidateByFullNameOrSkill(string fullName, int skillId)
        {
            var result = _candidateRepository.GetCandidateByFullNameOrSkill(fullName, skillId);
            return _mapper.Map<CandidateDTO>(result);
        }
    }
}
