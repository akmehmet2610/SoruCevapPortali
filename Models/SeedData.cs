using Microsoft.EntityFrameworkCore;
using NETCore.Encrypt.Extensions;

namespace SoruCevapPortali.Models
{
    public static class SeedData
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            var seedDate = new DateTime(2026, 11, 29, 0, 0, 0, DateTimeKind.Utc);
            var defaultPass = ("123" + "QWERT.5123!ASD").MD5();

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FullName = "Sistem Yöneticisi",
                    UserName = "admin",
                    Email = "admin@sorucevap.local",
                    Password = defaultPass,
                    Role = "Admin",
                    PhotoUrl = "no-img.png",
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new User
                {
                    Id = 2,
                    FullName = "Örnek Üye",
                    UserName = "uye1",
                    Email = "uye1@sorucevap.local",
                    Password = defaultPass,
                    Role = "Uye",
                    PhotoUrl = "no-img.png",
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Yazılım Geliştirme", IsActive = true, Created = seedDate, Updated = seedDate },
                new Category { Id = 2, Name = "Veritabanı", IsActive = true, Created = seedDate, Updated = seedDate },
                new Category { Id = 3, Name = "Web Tasarım", IsActive = true, Created = seedDate, Updated = seedDate }
            );

            modelBuilder.Entity<Question>().HasData(
                new Question
                {
                    Id = 1,
                    Title = "ASP.NET Core MVC'de Repository Deseni neden kullanılır?",
                    Content = "Code-First yaklaşımında GenericRepository kullanmanın controller katmanına sağladığı avantajlar nelerdir?",
                    CategoryId = 1,
                    UserId = 2,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 2,
                    Title = "Entity Framework Core'da Migration nasıl alınır?",
                    Content = "Model değişikliklerinden sonra SQL Server veritabanını güncellemek için hangi komutları çalıştırmalıyız?",
                    CategoryId = 2,
                    UserId = 2,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 3,
                    Title = "jQuery AJAX ile sayfa yenilenmeden veri nasıl eklenir?",
                    Content = "Form verilerini JSON dönen bir controller action'ına $.ajax ile nasıl gönderebiliriz?",
                    CategoryId = 3,
                    UserId = 1,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                }
            );

            modelBuilder.Entity<Answer>().HasData(
                new Answer
                {
                    Id = 1,
                    Content = "Veritabanı erişim kodlarını merkezileştirir, kod tekrarını önler ve test edilebilirliği artırır.",
                    IsAccepted = true,
                    QuestionId = 1,
                    UserId = 1,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Answer
                {
                    Id = 2,
                    Content = "Package Manager Console üzerinden Add-Migration ve ardından Update-Database komutları çalıştırılır.",
                    IsAccepted = true,
                    QuestionId = 2,
                    UserId = 1,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Answer
                {
                    Id = 3,
                    Content = "$.ajax({ url: '/Controller/Action', method: 'POST', data: obj, success: function(res) { ... } }) yapısını kullanabilirsiniz.",
                    IsAccepted = false,
                    QuestionId = 3,
                    UserId = 2,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                }
            );
        }
    }
}
