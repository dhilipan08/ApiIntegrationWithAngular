using System.Text.Json.Serialization;

namespace APIProject.Models
{
    public class Review
    {
        public int ReviewId { get; set; }

        public string Rating { get; set; }
        public string Comments { get; set; }

        public int UserId { get; set; }
        [JsonIgnore]
        public User? User { get; set; }

        public int CarId { get; set; }
        public Car? Car { get; set; }
    }
}
