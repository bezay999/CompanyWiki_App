using Microsoft.AspNetCore.Mvc.RazorPages;
using CompanyWiki.Models;
using System.Collections.Generic;

namespace CompanyWiki.Pages
{
    public class FilteredSearchModel : PageModel
    {
        public string Category { get; set; }
        public int? Year { get; set; }
        public List<WikiArticle> Results { get; set; }
        public string ErrorMessage { get; set; }

        public void OnGet(string category, int? year)
        {
            Category = category;
            Year = year;

            if (string.IsNullOrEmpty(category))
            {
                ErrorMessage = "Category is required for filtered search.";
                Results = new List<WikiArticle>();
                return;
            }

            if (year.HasValue && (year < 2020 || year > DateTime.Now.Year))
            {
                ErrorMessage = $"Invalid year: {year}. Please enter a year between 2020 and {DateTime.Now.Year}.";
                Results = new List<WikiArticle>();
                return;
            }

            Results = WikiRepository.GetAllArticles()
                .Where(a => a.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (year.HasValue)
            {
                Results = Results.Where(a => a.LastUpdated.Year == year.Value).ToList();
            }

            if (!Results.Any())
            {
                ErrorMessage = $"No articles found for category '{category}'" + 
                               (year.HasValue ? $" in year {year}" : "");
            }
        }
    }
}