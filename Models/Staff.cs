namespace SocialMediaNetwork.Models
{
    public class Staff
    {
        public int Id { get; set; } = 0;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string PhoneNo {  get; set; } = string.Empty;
        public int IsActive { get; set; } = 1;
    }
}
