namespace AirbnbProject.Dtos.AmenityDtos
{
    public class GetByIdAmenityDto
    {
        public string AmenityId { get; set; }
        public string AmenityName { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string GroupName { get; set; }
        public bool IsActive { get; set; }
    }
}
