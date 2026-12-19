using AutoMapper;
using CampusHireHub.BLL.DTOs;
using CampusHireHub.DAL.Model;

namespace CampusHireHub.BLL.Mapper;

public class ProfileSkillMappingProfile : AutoMapper.Profile
{
    public ProfileSkillMappingProfile()
    {
        CreateMap<CampusHireHub.DAL.Model.Profile, ProfileResponseDto>()
            // we keep the stored file path in the db, the client gets a download url
            .ForMember(d => d.ProfilePictureUrl, o => o.MapFrom(s =>
                s.ProfilePictureUrl == null ? null : "/api/users/" + s.UserId + "/picture"));
        CreateMap<Skill, SkillResponseDto>();
    }
}