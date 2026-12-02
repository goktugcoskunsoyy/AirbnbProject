using AirbnbProject.Dtos.CategoryDtos;
using AirbnbProject.Dtos.HouseDtos;
using AirbnbProject.Entitites;
using AutoMapper;

namespace AirbnbProject.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            CreateMap<Category, CreateCategoryDto>();
            CreateMap<Category, UpdateCategoryDto>();
            CreateMap<Category, ResultCategoryDto>().ReverseMap();
            CreateMap<Category, GetByIdCategoryDto>().ReverseMap();

            CreateMap<House, CreateHouseDto>();
            CreateMap<House, UpdateHouseDto>();
            CreateMap<House, ResultHouseDto>().ReverseMap();
            CreateMap<House, GetByIdHouseDto>().ReverseMap();
        }
    }
}
