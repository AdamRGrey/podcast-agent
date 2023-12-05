namespace podcast_agent
{
    using System.Xml.Linq;
    public class Configuration
    {
        public string OutputDir { get; set; } = "../";
        public string UserAgent { get; set; } = "secret-chinese-spy-drone/0.1";
        public List<string> PodcastUrls { get; set; }
    }
}