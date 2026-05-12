using AutoMapper;
using Jovan_Bozic_Solution.Domain;
using Jovan_Bozic_Solution.DTOs;

namespace Jovan_Bozic_Solution
{
    public class SelectionProfile : Profile
    {
        public SelectionProfile()
        {
            CreateMap<Candidate, CandidateDTO>().ReverseMap();
            CreateMap<Skill, SkillDTO>().ReverseMap();
        }
    }
}
