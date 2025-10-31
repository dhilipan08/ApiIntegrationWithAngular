using System.Text.Json.Serialization;

namespace APIProject.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public DateTime Service { get; set; } = DateTime.Now;

        public string Status { get; set; }

        public int UserId { get; set; }
        [JsonIgnore]
        public User? User { get; set; }

        public int CarId { get; set; }
        public Car? Car { get; set; }
    }
}
