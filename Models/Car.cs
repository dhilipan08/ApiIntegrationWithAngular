using System.Text.Json.Serialization;

namespace APIProject.Models
{
    public class Car
    {
        public int CarId { get; set; }

        public string Make { get; set; }
        public string Model { get; set; }

        public DateOnly Year { get; set; }

        public Booking? Booking { get; set; }
        public ServiceRecord? ServiceRecord { get; set; }

        [JsonIgnore]
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
