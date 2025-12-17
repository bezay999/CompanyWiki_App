using Microsoft.AspNetCore.Mvc.RazorPages;
using CompanyWiki.Models;
using System.Collections.Generic;

namespace CompanyWiki.Pages
{
    public class DepartmentModel : PageModel
    {
        public string DepartmentName { get; set; }
        public List<WikiArticle> Articles { get; set; }
        public List<string> Categories { get; set; }
        public string ErrorMessage { get; set; }

        public void OnGet(string? department)
        {
            DepartmentName = department ?? "General";
            

            Articles = WikiRepository.GetArticlesByDepartment(department);
            Categories = WikiRepository.GetCategoriesByDepartment(department);

            if (!Articles.Any())
            {
                ErrorMessage = $"No articles found for department: {department}";
            }
        }
    }
}