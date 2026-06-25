namespace AirbnbBookingApp.Models
{
    public class PropertyImage
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // e.g. "Bedroom", "Bathroom", "LivingRoom", "Kitchen", "CommonArea", "Balcony", "Exterior"
    }
}
