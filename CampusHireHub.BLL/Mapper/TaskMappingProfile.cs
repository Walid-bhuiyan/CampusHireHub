using AutoMapper;
using CampusHireHub.BLL.DTOs.Category;
using CampusHireHub.DAL.Model;

namespace CampusHireHub.BLL.Mapper
{
    public class TaskMappingProfile : AutoMapper.Profile
    {
        public TaskMappingProfile()
        {
            CreateMap<Category, CategoryDto>();
        }
    }
}
