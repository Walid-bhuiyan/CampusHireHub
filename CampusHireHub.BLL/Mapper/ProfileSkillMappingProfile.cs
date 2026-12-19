using AutoMapper;
using CampusHireHub.BLL.DTOs;
using CampusHireHub.DAL.Model;

namespace CampusHireHub.BLL.Mapper;

public class ProfileSkillMappingProfile : AutoMapper.Profile
{
    public ProfileSkillMappingProfile()
    {
        CreateMap<CampusHireHub.DAL.Model.Profile, ProfileResponseDto>();
        CreateMap<Skill, SkillResponseDto>();
    }
}