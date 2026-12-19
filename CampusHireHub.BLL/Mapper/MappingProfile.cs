using AutoMapper;
using CampusHireHub.BLL.DTOs.Application;
using CampusHireHub.BLL.DTOs.Auth;
using CampusHireHub.DAL.Model;

namespace CampusHireHub.BLL.Mapper
{
    public class MappingProfile : AutoMapper.Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>();

            CreateMap<TaskApplication, ApplicationDto>()
                .ForMember(d => d.TaskTitle, o => o.MapFrom(s => s.Task != null ? s.Task.Title : string.Empty))
                .ForMember(d => d.ApplicantName, o => o.MapFrom(s => s.Applicant != null ? s.Applicant.FullName : string.Empty));

            CreateMap<TaskAssignment, AssignmentDto>()
                .ForMember(d => d.TaskTitle, o => o.MapFrom(s => s.Task != null ? s.Task.Title : string.Empty))
                .ForMember(d => d.WorkerName, o => o.MapFrom(s => s.Worker != null ? s.Worker.FullName : string.Empty));
        }
    }
}
