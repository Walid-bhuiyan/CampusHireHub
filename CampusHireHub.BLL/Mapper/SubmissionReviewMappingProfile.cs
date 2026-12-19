using AutoMapper;
using CampusHireHub.BLL.DTOs;
using CampusHireHub.DAL.Model;

namespace CampusHireHub.BLL.Mapper;

public class SubmissionReviewMappingProfile : AutoMapper.Profile
{
    public SubmissionReviewMappingProfile()
    {
        CreateMap<Review, ReviewDto>();
        CreateMap<SubmissionFile, SubmissionFileDto>();
        CreateMap<Submission, SubmissionDto>()
            .ForMember(d => d.Links, o => o.MapFrom(s => s.Links.Select(l => l.Url)));
    }
}