using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class UserModel : BaseModel
    {
        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        public string Email { get; set; } = string.Empty;

        public string? Password { get; set; }

        [Display(Name = "Rol")]
        public string Role { get; set; } = "Uye";

        public string PhotoUrl { get; set; } = "no-img.png";
    }
}
