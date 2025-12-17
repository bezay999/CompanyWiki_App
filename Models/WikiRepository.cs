using System.Collections.Generic;
using System.Linq;

namespace CompanyWiki.Models
{
    public static class WikiRepository
    {
        public static List<WikiArticle> GetAllArticles()
        {
            return new List<WikiArticle>
            {
                new WikiArticle
                {
                    Id = 1,
                    Title = "Network Troubleshooting Guide",
                    Content = "Step-by-step guide for resolving common network connectivity issues.",
                    Department = "IT",
                    Category = "Troubleshooting",
                    LastUpdated = DateTime.Now.AddDays(-5),
                    Author = "John Smith"
                },
                new WikiArticle
                {
                    Id = 2,
                    Title = "Employee Benefits Overview",
                    Content = "Comprehensive guide to company benefits including health insurance and retirement plans.",
                    Department = "HR",
                    Category = "Benefits",
                    LastUpdated = DateTime.Now.AddDays(-10),
                    Author = "Sarah Johnson"
                },
                new WikiArticle
                {
                    Id = 3,
                    Title = "Campaign Creation Process",
                    Content = "How to create and launch marketing campaigns using our internal tools.",
                    Department = "Marketing",
                    Category = "Processes",
                    LastUpdated = DateTime.Now.AddDays(-3),
                    Author = "Mike Davis"
                },
                new WikiArticle
                {
                    Id = 4,
                    Title = "Hardware Replacement Policy",
                    Content = "Guidelines for requesting and replacing company hardware equipment.",
                    Department = "IT",
                    Category = "Hardware",
                    LastUpdated = DateTime.Now.AddDays(-7),
                    Author = "John Smith"
                },
                new WikiArticle
                {
                    Id = 5,
                    Title = "Performance Review Guidelines",
                    Content = "Instructions for conducting annual performance reviews.",
                    Department = "HR",
                    Category = "Performance",
                    LastUpdated = DateTime.Now.AddDays(-15),
                    Author = "Sarah Johnson"
                }
            };
        }

        public static List<WikiArticle> GetArticlesByDepartment(string department)
        {
            return GetAllArticles().Where(a => a.Department.Equals(department, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public static List<WikiArticle> GetArticlesByCategory(string department, string category)
        {
            return GetAllArticles().Where(a => 
                a.Department.Equals(department, StringComparison.OrdinalIgnoreCase) && 
                a.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public static List<WikiArticle> GetArticlesByYear(int year)
        {
            return GetAllArticles().Where(a => a.LastUpdated.Year == year).ToList();
        }

        public static List<string> GetDepartments()
        {
            return GetAllArticles().Select(a => a.Department).Distinct().ToList();
        }

        public static List<string> GetCategoriesByDepartment(string department)
        {
            return GetAllArticles()
                .Where(a => a.Department.Equals(department, StringComparison.OrdinalIgnoreCase))
                .Select(a => a.Category)
                .Distinct()
                .ToList();
        }
    }
}