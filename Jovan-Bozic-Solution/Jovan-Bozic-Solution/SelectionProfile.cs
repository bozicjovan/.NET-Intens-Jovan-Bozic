using AutoMapper;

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
