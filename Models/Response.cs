namespace SocialMediaNetwork.Models
{
    public class Response
    {
        
        public int StatusCode { get; set; } = 0;
        public string StatusMessage { get; set; } = string.Empty;

        // Registration
        public List<Registration>? listRegistration { get; set; } = new List<Registration>();
        public Registration? Registration { get; set; } = null;

        // Article
        public List<Article>? listArticle { get; set; } = new List<Article>();

        // News
        public List<News>? listNews { get; set; } = new List<News>();

        // Events
        public List<Events>? listEvents { get; set; } = new List<Events>();

        public List<Staff>? listStaff { get; set; } = new List<Staff>();



        //public int StatusCode { get; set; }
        //public string StatusMessage { get; set; }
        //public List<Registration> listRegistration { get; set; }
        //public Registration Registration { get; set; }
        //public List<Article> listArticle { get; set; }
        //public List<News> listNews { get; set; }
        //public List<Events> listEvents { get; set; }

    }
}
