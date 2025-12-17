using Microsoft.AspNetCore.Mvc.RazorPages;
using CompanyWiki.Models;
using System.Collections.Generic;

namespace CompanyWiki.Pages
{
    public class ArchivesModel : PageModel
    {
        public Dictionary<int, List<WikiArticle>> ArticlesByYear { get; set; }
        public List<int> AvailableYears { get; set; }

        public void OnGet()
        {
            var allArticles = WikiRepository.GetAllArticles();
            ArticlesByYear = allArticles
                .GroupBy(a => a.LastUpdated.Year)
                .ToDictionary(g => g.Key, g => g.ToList());
            
            AvailableYears = ArticlesByYear.Keys.OrderByDescending(y => y).ToList();
        }
    }
}