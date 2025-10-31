namespace APIProject.DTO
{
    public class BookingDTO
    {
        public int BookingId { get; set; }
        public DateTime Service { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        public int CarId { get; set; }
    }

    public class CreateBookingDTO
    {
        public DateTime Service { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        public int CarId { get; set; }
    }

    public class GetAllBookingDTO
    {
        public int BookingId { get; set; }
        public DateTime Service { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        public int CarId { get; set; }
    }
}
