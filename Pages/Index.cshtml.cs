using Microsoft.AspNetCore.Mvc.RazorPages;
using CompanyWiki.Models;
using System.Collections.Generic;

namespace CompanyWiki.Pages
{
    public class IndexModel : PageModel
    {
        public List<WikiArticle> RecentArticles { get; set; }
        public List<string> Departments { get; set; }

        public void OnGet()
        {
            RecentArticles = WikiRepository.GetAllArticles()
                .OrderByDescending(a => a.LastUpdated)
                .Take(5)
                .ToList();
            Departments = WikiRepository.GetDepartments();
        }
    }
}