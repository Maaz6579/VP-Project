namespace AirbnbBookingApp.Models
{
    public class Property
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Location { get; set; }
        public decimal PricePerNight { get; set; }
        public double Rating { get; set; }
        public string? ImageUrl { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public int? HostId { get; set; }
        public List<PropertyImage> Images { get; set; } = new();
    }
}
