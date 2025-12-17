using Microsoft.AspNetCore.Mvc.RazorPages;
using CompanyWiki.Models;
using System.Collections.Generic;

namespace CompanyWiki.Pages
{
    public class YearlyArchiveModel : PageModel
    {
        public int Year { get; set; }
        public List<WikiArticle> Articles { get; set; }
        public string ErrorMessage { get; set; }

        public void OnGet(int year)
        {
            Year = year;

            if (year < 2020 || year > DateTime.Now.Year)
            {
                ErrorMessage = $"Invalid year: {year}. Please enter a year between 2020 and {DateTime.Now.Year}.";
                Articles = new List<WikiArticle>();
                return;
            }

            Articles = WikiRepository.GetArticlesByYear(year);

            if (!Articles.Any())
            {
                ErrorMessage = $"No articles found for year {year}.";
            }
        }
    }
}