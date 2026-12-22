using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class QuestionModel : BaseModel
    {
        [Display(Name = "Soru Başlığı")]
        [Required(ErrorMessage = "Soru Başlığı Giriniz!")]
        [StringLength(200, ErrorMessage = "Soru başlığı en fazla 200 karakter olabilir.")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Soru İçeriği")]
        [Required(ErrorMessage = "Soru İçeriği Giriniz!")]
        public string Content { get; set; } = string.Empty;

        public int ViewCount { get; set; }

        [Display(Name = "Kategori")]
        [Required(ErrorMessage = "Kategori Seçiniz!")]
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir kategori seçiniz!")]
        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }

        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? UserFullName { get; set; }
        public string? UserPhotoUrl { get; set; }

        public int AnswerCount { get; set; }
        public bool HasAcceptedAnswer { get; set; }
    }
}
