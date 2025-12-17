using Microsoft.AspNetCore.Mvc.RazorPages;
using CompanyWiki.Models;
using System.Collections.Generic;

namespace CompanyWiki.Pages
{
    public class CategoryModel : PageModel
    {
        public string DepartmentName { get; set; }
        public string CategoryName { get; set; }
        public List<WikiArticle> Articles { get; set; }
        public string ErrorMessage { get; set; }

        public void OnGet(string department, string? category)
        {
            DepartmentName = department;
            CategoryName = category ?? "All";



            Articles = WikiRepository.GetArticlesByCategory(department, category);

            if (!Articles.Any())
            {
                ErrorMessage = $"No articles found for {department} - {category}";
            }
        }
    }
}