namespace APIProject.DTO
{
    public class CarDTO
    {
        public int CarId { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public DateOnly Year { get; set; }
    }

    public class CreateCarDTO
    {
        public string Make { get; set; }
        public string Model { get; set; }
        public DateOnly Year { get; set; }
    }

    public class GetAllCarDTO
    {
        public int CarId { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public DateOnly Year { get; set; }
        public int? BookingId { get; set; }           
        public int? ServiceRecordId { get; set; }     
        public List<int> ReviewIds { get; set; } = new List<int>();
    }
}
