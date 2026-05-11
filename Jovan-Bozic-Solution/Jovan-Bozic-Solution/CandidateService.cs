using AutoMapper;
using System.Collections.Generic;

namespace Jovan_Bozic_Solution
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
    }
}
