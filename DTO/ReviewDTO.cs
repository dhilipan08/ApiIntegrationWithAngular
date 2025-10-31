namespace APIProject.DTO
{
    public class ReviewDTO
    {
        public int ReviewId { get; set; }
        public string Rating { get; set; }
        public string Comments { get; set; }
        public int UserId { get; set; }
        public int CarId { get; set; }
    }

    public class CreateReviewDTO
    {
        public string Rating { get; set; }
        public string Comments { get; set; }
        public int UserId { get; set; }
        public int CarId { get; set; }
    }

    public class GetAllReviewDTO
    {
        public int ReviewId { get; set; }
        public string Rating { get; set; }
        public string Comments { get; set; }
        public int UserId { get; set; }
        public int CarId { get; set; }
    }
}
