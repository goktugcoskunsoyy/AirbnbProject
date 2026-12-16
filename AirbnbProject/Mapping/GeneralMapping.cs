using AirbnbProject.Dtos.AmenityDtos;
using AirbnbProject.Dtos.AppUserDtos;
using AirbnbProject.Dtos.CategoryDtos;
using AirbnbProject.Dtos.CityDtos;
using AirbnbProject.Dtos.DistrictDtos;
using AirbnbProject.Dtos.HouseDtos;
using AirbnbProject.Dtos.ReviewDtos;
using AirbnbProject.Entitites;
using AutoMapper;

namespace AirbnbProject.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, ResultCategoryDto>().ReverseMap();
            CreateMap<Category, GetByIdCategoryDto>().ReverseMap();

            CreateMap<House, CreateHouseDto>().ReverseMap();
            CreateMap<House, UpdateHouseDto>().ReverseMap();
            CreateMap<House, ResultHouseDto>().ReverseMap();
            CreateMap<House, GetByIdHouseDto>().ReverseMap();
            CreateMap<House, ResultHouseWithCategoryDistrictDto>().ForMember(x => x.CategoryName, opt => opt.Ignore()).ForMember(x => x.DistrictName, opt => opt.Ignore());

            CreateMap<City , CreateCityDto>().ReverseMap();
            CreateMap<City , UpdateCityDto>().ReverseMap();
            CreateMap<City , ResultCityDto>().ReverseMap();
            CreateMap<City , GetByIdCityDto>().ReverseMap();

            CreateMap<Review, CreateReviewDto>().ReverseMap();
            CreateMap<Review, UpdateReviewDto>().ReverseMap();  
            CreateMap<Review, ResultReviewDto>().ReverseMap();
            CreateMap<Review, GetByIdReviewDto>().ReverseMap();

            CreateMap<AppUser, CreateAppUserDto>().ReverseMap();
            CreateMap<AppUser, UpdateAppUserDto>().ReverseMap();
            CreateMap<AppUser, ResultAppUserDto>().ReverseMap();
            CreateMap<AppUser, GetByIdAppUserDto>().ReverseMap();

            CreateMap<Review, ResultReviewWithAppUsersDto>().ForMember(x => x.FirstName, opt => opt.Ignore()).ForMember(x => x.LastName, opt => opt.Ignore());

            CreateMap<District , CreateDistrictDto>().ReverseMap();
            CreateMap<District , UpdateDistrictDto>().ReverseMap();
            CreateMap<District , ResultDistrictDto>().ReverseMap();
            CreateMap<District , GetByIdDistrictDto>().ReverseMap();

            CreateMap<Amenity, CreateAmenityDto>().ReverseMap();
            CreateMap<Amenity, UpdateAmenityDto>().ReverseMap();
            CreateMap<Amenity, ResultAmenityDto>().ReverseMap();
            CreateMap<Amenity, GetByIdAmenityDto>().ReverseMap();

        }
    }
}
