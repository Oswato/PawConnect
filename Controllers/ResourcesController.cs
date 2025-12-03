using System;
using System.Collections.Generic;
using System.Web.Mvc;
using PawConnect.Models;

public class ResourcesController : Controller
{
    [HttpGet]
    public ActionResult Index()
    {
        var articles = new List<Article>
        {
            new Article { Id = 1, Title = "Dog Nutrition Guide", Content = "Dogs need balanced nutrition with proteins, fats, and carbohydrates. Feed high-quality dog food appropriate for their age and size. Fresh water should always be available. Consult with a vet about your dog's specific dietary needs.", Category = "Nutrition" },
            new Article { Id = 2, Title = "Cat Health Tips", Content = "Cats need regular check-ups, vaccinations, and dental care. Provide fresh water daily and quality cat food. Keep them active with toys and ensure they have a clean litter box. Watch for signs of illness like changes in eating or behavior.", Category = "Health" },
            new Article { Id = 3, Title = "Pet Exercise & Fitness", Content = "Regular exercise keeps pets healthy and happy. Dogs need daily walks and playtime. Cats benefit from interactive toys and climbing structures. Exercise prevents obesity and behavioral problems. Start slow and gradually increase activity levels.", Category = "Exercise" },
            new Article { Id = 4, Title = "Training Your Pet", Content = "Start training early with positive reinforcement. Use treats and praise to reward good behavior. Be consistent with commands and rules. Training sessions should be short (5-10 minutes). Consider professional trainers for behavioral issues.", Category = "Training" },
            new Article { Id = 5, Title = "Vaccination Schedule", Content = "Puppies need vaccines at 6-8 weeks, 10-12 weeks, and 14-16 weeks. Kittens follow a similar schedule. Adult pets need booster shots annually or as recommended. Rabies vaccination is often required by law. Consult your vet for the best schedule.", Category = "Health" },
            new Article { Id = 6, Title = "Pet Grooming Basics", Content = "Regular grooming keeps pets clean and healthy. Brush dogs 2-3 times weekly depending on coat type. Bathe them monthly or as needed. Trim nails every 4-6 weeks. Clean ears regularly. Professional grooming can help with difficult breeds.", Category = "Grooming" }
        };

        return View(articles);
    }

    [HttpGet]
    public ActionResult Details(int id)
    {
        var articles = new List<Article>
        {
            new Article { Id = 1, Title = "Dog Nutrition Guide", Content = "Dogs need balanced nutrition with proteins, fats, and carbohydrates. Feed high-quality dog food appropriate for their age and size. Fresh water should always be available. Consult with a vet about your dog's specific dietary needs.\n\nPuppies need more calories and nutrients for growth. Adult dogs need maintenance nutrition. Senior dogs may need specialized diets.\n\nAvoid toxic foods like chocolate, grapes, onions, and avocado. Always provide fresh drinking water.", Category = "Nutrition" },
            new Article { Id = 2, Title = "Cat Health Tips", Content = "Cats need regular check-ups, vaccinations, and dental care. Provide fresh water daily and quality cat food. Keep them active with toys and ensure they have a clean litter box. Watch for signs of illness like changes in eating or behavior.\n\nSchedule annual vet visits. Indoor cats may need more exercise. Monitor weight and dental health closely.", Category = "Health" },
            new Article { Id = 3, Title = "Pet Exercise & Fitness", Content = "Regular exercise keeps pets healthy and happy. Dogs need daily walks and playtime. Cats benefit from interactive toys and climbing structures. Exercise prevents obesity and behavioral problems. Start slow and gradually increase activity levels.\n\nAim for 30 minutes to 2 hours daily depending on breed. Adjust for age and health status.", Category = "Exercise" },
            new Article { Id = 4, Title = "Training Your Pet", Content = "Start training early with positive reinforcement. Use treats and praise to reward good behavior. Be consistent with commands and rules. Training sessions should be short (5-10 minutes). Consider professional trainers for behavioral issues.\n\nBasic commands: sit, stay, come, down. Use the same commands consistently. Keep training fun and engaging.", Category = "Training" },
            new Article { Id = 5, Title = "Vaccination Schedule", Content = "Puppies need vaccines at 6-8 weeks, 10-12 weeks, and 14-16 weeks. Kittens follow a similar schedule. Adult pets need booster shots annually or as recommended. Rabies vaccination is often required by law. Consult your vet for the best schedule.\n\nCommon vaccines: DHPP (dogs), FVRCP (cats), Rabies. Some may need Lyme disease or other vaccines based on location.", Category = "Health" },
            new Article { Id = 6, Title = "Pet Grooming Basics", Content = "Regular grooming keeps pets clean and healthy. Brush dogs 2-3 times weekly depending on coat type. Bathe them monthly or as needed. Trim nails every 4-6 weeks. Clean ears regularly. Professional grooming can help with difficult breeds.\n\nLong-haired breeds need more frequent brushing. Regular grooming prevents mats and skin issues. Grooming time is bonding time with your pet.", Category = "Grooming" }
        };

        var article = articles.Find(a => a.Id == id);
        if (article == null)
            return HttpNotFound();

        return View("ArticleDetail", article);
    }
}

public class Article
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string Category { get; set; }
}