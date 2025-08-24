namespace SocialMediaNetwork.Models
{
    public class Article
    {
        public int Id { get; set; } = 0;
        public string Title { get; set; }=string.Empty;
        public string Content { get; set; }= string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public int IsActive { get; set; } = 0;
        public int IsApproved { get; set; } = 0;
        public string Type { get; set; } = "Page";
    }
}
