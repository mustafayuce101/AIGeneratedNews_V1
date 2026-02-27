using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NewsPlatform.Domain.Entities;
using NewsPlatform.Infrastructure.Identity;

namespace NewsPlatform.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager)
    {
        await context.Database.MigrateAsync();

        // Seed roles
        foreach (var role in new[] { "Admin", "Editor" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
        }

        // Seed admin user
        if (await userManager.FindByEmailAsync("admin@newsplatform.local") == null)
        {
            var admin = new ApplicationUser
            {
                UserName = "admin",
                Email = "admin@newsplatform.local",
                FirstName = "Platform",
                LastName = "Admin",
                IsActive = true,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "Admin@1234!");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Seed editor user
        if (await userManager.FindByEmailAsync("editor@newsplatform.local") == null)
        {
            var editor = new ApplicationUser
            {
                UserName = "editor",
                Email = "editor@newsplatform.local",
                FirstName = "News",
                LastName = "Editor",
                IsActive = true,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(editor, "Editor@1234!");
            await userManager.AddToRoleAsync(editor, "Editor");
        }

        // Seed default categories
        if (!await context.Categories.AnyAsync())
        {
            var categories = new[]
            {
                Category.Create("World", "world", "International news coverage"),
                Category.Create("Politics", "politics", "Political news and analysis"),
                Category.Create("Technology", "technology", "Tech industry news"),
                Category.Create("Business", "business", "Business and finance"),
                Category.Create("Sports", "sports", "Sports coverage"),
                Category.Create("Science", "science", "Science and research")
            };

            int order = 0;
            foreach (var cat in categories)
            {
                cat.Update(cat.Name, cat.Slug, cat.Description, cat.Name + " | NewsPlatform",
                    $"Latest {cat.Name.ToLower()} news and analysis.", order++);
            }

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }

        // Seed default home page layout
        if (!await context.PageLayouts.AnyAsync())
        {
            var adminUser = await userManager.FindByEmailAsync("admin@newsplatform.local");
            var layout = PageLayout.Create("Home", "home", adminUser!.Id, isHomePage: true);
            await context.PageLayouts.AddAsync(layout);
            await context.SaveChangesAsync();
        }

        // Seed default site settings
        if (!await context.SiteSettings.AnyAsync())
        {
            var settings = new[]
            {
                SiteSetting.Create("site_name", "NewsPlatform", "Public site name"),
                SiteSetting.Create("site_tagline", "Your trusted news source", "Site tagline"),
                SiteSetting.Create("default_meta_description", "Latest news and breaking stories.", "Default SEO meta description"),
                SiteSetting.Create("articles_per_page", "20", "Number of articles per page"),
                SiteSetting.Create("enable_comments", "false", "Enable article comments"),
                SiteSetting.Create("analytics_id", "", "Google Analytics / tracking ID")
            };
            await context.SiteSettings.AddRangeAsync(settings);
            await context.SaveChangesAsync();
        }
    }
}
