namespace APIProject.DTO
{
    public class ServiceRecordDTO
    {
        public int ServiceRecordId { get; set; }
        public DateOnly ServiceDate { get; set; }
        public decimal Cost { get; set; }
        public string Location { get; set; }
        public int CarId { get; set; }
    }

    public class CreateServiceRecordDTO
    {
        public DateOnly ServiceDate { get; set; }
        public decimal Cost { get; set; }
        public string Location { get; set; }
        public int CarId { get; set; }
    }

    public class GetAllServiceRecordDTO
    {
        public int ServiceRecordId { get; set; }
        public DateOnly ServiceDate { get; set; }
        public decimal Cost { get; set; }
        public string Location { get; set; }
        public int CarId { get; set; }
    }
}
