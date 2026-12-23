using AirbnbProject.Dtos.AmenityDtos;
using AirbnbProject.Dtos.AppUserDtos;
using AirbnbProject.Dtos.CategoryDtos;
using AirbnbProject.Dtos.CityDtos;
using AirbnbProject.Dtos.DistrictDtos;
using AirbnbProject.Dtos.HouseDtos;
using AirbnbProject.Dtos.ReservationDtos;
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
            CreateMap<Review, ResultReviewWithAppUsersDto>().ForMember(x => x.FirstName, opt => opt.Ignore()).ForMember(x => x.LastName, opt => opt.Ignore()).ForMember(x => x.HouseTitle, opt => opt.Ignore());


            CreateMap<AppUser, CreateAppUserDto>().ReverseMap();
            CreateMap<AppUser, UpdateAppUserDto>().ReverseMap();
            CreateMap<AppUser, ResultAppUserDto>().ReverseMap();
            CreateMap<AppUser, GetByIdAppUserDto>().ReverseMap();
            CreateMap<AppUser, ResultAppUserWithStatisticsDto>().ForMember(x => x.ReservationCount, opt => opt.Ignore()).ForMember(x => x.TotalSpent, opt => opt.Ignore()).ForMember(x => x.LastStayDate, opt => opt.Ignore()).ForMember(x => x.Segment, opt => opt.Ignore());

            
            CreateMap<District , CreateDistrictDto>().ReverseMap();
            CreateMap<District , UpdateDistrictDto>().ReverseMap();
            CreateMap<District , ResultDistrictDto>().ReverseMap();
            CreateMap<District , GetByIdDistrictDto>().ReverseMap();
            CreateMap<District, ResultDistrictWithStatisticsDto>().ForMember(x => x.HouseCount, opt => opt.Ignore()).ForMember(x => x.AveragePrice, opt => opt.Ignore()).ForMember(x => x.ReservationCount, opt => opt.Ignore()).ForMember(x => x.TotalRevenue, opt => opt.Ignore()).ForMember(x => x.AverageRating, opt => opt.Ignore()).ForMember(x => x.ReviewCount, opt => opt.Ignore());

            CreateMap<Amenity, CreateAmenityDto>().ReverseMap();
            CreateMap<Amenity, UpdateAmenityDto>().ReverseMap();
            CreateMap<Amenity, ResultAmenityDto>().ReverseMap();
            CreateMap<Amenity, GetByIdAmenityDto>().ReverseMap();

            CreateMap<Reservation, CreateReservationDto>().ReverseMap();
            CreateMap<Reservation, UpdateReservationDto>().ReverseMap();
            CreateMap<Reservation, ResultReservationDto>().ReverseMap();
            CreateMap<Reservation, GetByIdReservationDto>().ReverseMap();
            CreateMap<Reservation, ResultReservationWithHouseAppUserDto>().ForMember(x => x.FirstName, opt => opt.Ignore()).ForMember(x => x.LastName, opt => opt.Ignore()).ForMember(x => x.PhoneNumber, opt => opt.Ignore()).ForMember(x => x.HouseTitle, opt => opt.Ignore());

        }
    }
}
