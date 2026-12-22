using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace SoruCevapPortali.Models
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<AppDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<AppRole>>();

            var roles = new (string Name, string Description)[]
            {
                ("Admin", "Sistem yöneticisi - tüm panel, kullanıcı ve rol yetkilerine sahiptir."),
                ("Moderator", "İçerik yöneticisi - soru, cevap ve kategori yönetimi yapabilir."),
                ("Uye", "Standart portal üyesi - soru sorabilir, cevap yazabilir ve kendi içeriğini yönetebilir.")
            };

            foreach (var (name, description) in roles)
            {
                if (!await roleManager.RoleExistsAsync(name))
                {
                    await roleManager.CreateAsync(new AppRole
                    {
                        Name = name,
                        Description = description,
                        Created = DateTime.Now
                    });
                }
            }

            var adminUser = await userManager.FindByNameAsync("admin");
            if (adminUser == null)
            {
                adminUser = new AppUser
                {
                    UserName = "admin",
                    Email = "admin@sorucevap.local",
                    EmailConfirmed = true,
                    FullName = "Sistem Yöneticisi",
                    PhotoUrl = "adminPhotos.jpg",
                    IsActive = true,
                    Created = DateTime.Now,
                    Updated = DateTime.Now
                };

                var result = await userManager.CreateAsync(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            var modUser = await userManager.FindByNameAsync("moderator");
            if (modUser == null)
            {
                modUser = new AppUser
                {
                    UserName = "moderator",
                    Email = "moderator@sorucevap.local",
                    EmailConfirmed = true,
                    FullName = "Portal Moderatörü",
                    PhotoUrl = "no-img.png",
                    IsActive = true,
                    Created = DateTime.Now,
                    Updated = DateTime.Now
                };

                var result = await userManager.CreateAsync(modUser, "Mod123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(modUser, "Moderator");
                }
            }

            var memberUser = await userManager.FindByNameAsync("uye1");
            if (memberUser == null)
            {
                memberUser = new AppUser
                {
                    UserName = "uye1",
                    Email = "uye1@sorucevap.local",
                    EmailConfirmed = true,
                    FullName = "Örnek Üye",
                    PhotoUrl = "no-img.png",
                    IsActive = true,
                    Created = DateTime.Now,
                    Updated = DateTime.Now
                };

                var result = await userManager.CreateAsync(memberUser, "Uye123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(memberUser, "Uye");
                }
            }

            if (!await context.Categories.AnyAsync())
            {
                var now = DateTime.Now;
                context.Categories.AddRange(
                    new Category { Name = "Yazılım Geliştirme", IsActive = true, Created = now, Updated = now },
                    new Category { Name = "Veritabanı", IsActive = true, Created = now, Updated = now },
                    new Category { Name = "Web Tasarım", IsActive = true, Created = now, Updated = now },
                    new Category { Name = "ASP.NET Core", IsActive = true, Created = now, Updated = now },
                    new Category { Name = "Genel", IsActive = true, Created = now, Updated = now }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.Questions.AnyAsync() && adminUser != null && memberUser != null)
            {
                var categories = await context.Categories.OrderBy(c => c.Id).ToListAsync();
                var catYazilim = categories.FirstOrDefault(c => c.Name == "Yazılım Geliştirme")?.Id ?? categories.First().Id;
                var catDb = categories.FirstOrDefault(c => c.Name == "Veritabanı")?.Id ?? categories.First().Id;
                var catWeb = categories.FirstOrDefault(c => c.Name == "Web Tasarım")?.Id ?? categories.First().Id;
                var catAspNet = categories.FirstOrDefault(c => c.Name == "ASP.NET Core")?.Id ?? categories.First().Id;

                var q1 = new Question
                {
                    Title = "ASP.NET Core MVC'de Repository Deseni neden kullanılır?",
                    Content = "Code-First yaklaşımında GenericRepository kullanmanın controller katmanına sağladığı avantajlar nelerdir? Özellikle büyük projelerde bakım kolaylığı açısından farkı ne olur?",
                    CategoryId = catYazilim,
                    UserId = memberUser.Id,
                    ViewCount = 42,
                    IsActive = true,
                    Created = DateTime.Now.AddDays(-3),
                    Updated = DateTime.Now.AddDays(-3)
                };

                var q2 = new Question
                {
                    Title = "Entity Framework Core'da Migration nasıl alınır?",
                    Content = "Model değişikliklerinden sonra SQL Server veritabanını güncellemek için hangi CLI veya Package Manager Console komutlarını çalıştırmalıyız?",
                    CategoryId = catDb,
                    UserId = memberUser.Id,
                    ViewCount = 35,
                    IsActive = true,
                    Created = DateTime.Now.AddDays(-2),
                    Updated = DateTime.Now.AddDays(-2)
                };

                var q3 = new Question
                {
                    Title = "jQuery AJAX ile sayfa yenilenmeden veri nasıl eklenir?",
                    Content = "Form verilerini JSON dönen bir controller action'ına $.ajax ile nasıl gönderebiliriz ve dönen sonucu kullanıcıya nasıl gösterebiliriz?",
                    CategoryId = catWeb,
                    UserId = adminUser.Id,
                    ViewCount = 28,
                    IsActive = true,
                    Created = DateTime.Now.AddDays(-1),
                    Updated = DateTime.Now.AddDays(-1)
                };

                var q4 = new Question
                {
                    Title = "ASP.NET Core SignalR ile yönetici panelinde anlık bildirim nasıl yapılır?",
                    Content = "Kullanıcı yeni bir soru sorduğunda yönetici panelindeki istatistik kartlarının ve aktivite akışının sayfa yenilenmeden güncellenmesi için Hub yapısı nasıl kurulmalıdır?",
                    CategoryId = catAspNet,
                    UserId = modUser?.Id ?? adminUser.Id,
                    ViewCount = 19,
                    IsActive = true,
                    Created = DateTime.Now.AddHours(-5),
                    Updated = DateTime.Now.AddHours(-5)
                };

                context.Questions.AddRange(q1, q2, q3, q4);
                await context.SaveChangesAsync();

                context.Answers.AddRange(
                    new Answer
                    {
                        Content = "Veritabanı erişim kodlarını merkezileştirir, kod tekrarını önler, bağımlılıkları azaltır ve birim test (unit test) yazmayı çok kolaylaştırır.",
                        IsAccepted = true,
                        QuestionId = q1.Id,
                        UserId = adminUser.Id,
                        IsActive = true,
                        Created = DateTime.Now.AddDays(-2),
                        Updated = DateTime.Now.AddDays(-2)
                    },
                    new Answer
                    {
                        Content = "CLI üzerinden 'dotnet ef migrations add MigrationAdi' ve ardından 'dotnet ef database update' komutlarını çalıştırarak veritabanını güncelleyebilirsiniz.",
                        IsAccepted = true,
                        QuestionId = q2.Id,
                        UserId = adminUser.Id,
                        IsActive = true,
                        Created = DateTime.Now.AddDays(-1),
                        Updated = DateTime.Now.AddDays(-1)
                    },
                    new Answer
                    {
                        Content = "$.ajax({ url: '/Controller/Action', method: 'POST', data: obj, success: function(res) { ... } }) yapısını kullanarak sayfa yenilenmeden JSON yanıtı işleyebilirsiniz.",
                        IsAccepted = false,
                        QuestionId = q3.Id,
                        UserId = memberUser.Id,
                        IsActive = true,
                        Created = DateTime.Now.AddHours(-12),
                        Updated = DateTime.Now.AddHours(-12)
                    }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
