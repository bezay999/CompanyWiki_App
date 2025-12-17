
namespace CompanyWiki.Models
{
    public class WikiArticle
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Department { get; set; }
        public string Category { get; set; }
        public DateTime LastUpdated { get; set; }
        public string Author { get; set; }
    }
}