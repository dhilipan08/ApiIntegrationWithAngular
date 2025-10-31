using System.Text.Json.Serialization;

namespace APIProject.Models
{
    public class ServiceRecord
    {
        public int ServiceRecordId { get; set; }

        public DateOnly ServiceDate { get; set; }

        public decimal Cost { get; set; }

        public string Location { get; set; }

        public int CarId { get; set; }
        public Car? Car { get; set; }
    }
}
