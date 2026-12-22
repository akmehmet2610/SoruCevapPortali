using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class UserModel
    {
        public string Id { get; set; } = string.Empty;

        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz!")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Aktif mi?")]
        public bool IsActive { get; set; } = true;

        public string PhotoUrl { get; set; } = "no-img.png";
        public DateTime Created { get; set; }

        [Display(Name = "Roller")]
        public List<string> Roles { get; set; } = new();

        [Display(Name = "Fotoğraf")]
        public IFormFile? PhotoFile { get; set; }
    }
}
