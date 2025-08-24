namespace SocialMediaNetwork.Models
{
    public class ArticleRequest
    {
        public string Type { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty; // optional, for user-specific
    }
}
