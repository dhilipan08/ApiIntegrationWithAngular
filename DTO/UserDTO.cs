namespace APIProject.DTO
{
    public class UserDTO
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public long PhoneNumber { get; set; }
    }

    public class CreateUserDTO
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public long PhoneNumber { get; set; }
    }

    public class GetAllUserDTO
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public long PhoneNumber { get; set; }
        public List<int> BookingIds { get; set; } = new List<int>();
        public List<int> ReviewIds { get; set; } = new List<int>();
    }
}
