using Microsoft.AspNetCore.Mvc.RazorPages;
using CompanyWiki.Models;
using System.Collections.Generic;

namespace CompanyWiki.Pages
{
    public class SearchModel : PageModel
    {
        public string SearchTerm { get; set; }
        public List<WikiArticle> SearchResults { get; set; }
        public bool HasSearched { get; set; }

        public void OnGet(string? term)
        {
            SearchTerm = term;
            SearchResults = new List<WikiArticle>();

            if (!string.IsNullOrWhiteSpace(term))
            {
                HasSearched = true;
                SearchResults = WikiRepository.GetAllArticles()
                    .Where(a => a.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                                a.Content.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                                a.Department.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                                a.Category.Contains(term, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
        }
    }
}