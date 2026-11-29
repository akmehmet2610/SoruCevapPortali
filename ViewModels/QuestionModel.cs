using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class QuestionModel : BaseModel
    {
        [Display(Name = "Soru Başlığı")]
        [Required(ErrorMessage = "Soru Başlığı Giriniz!")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Soru İçeriği")]
        [Required(ErrorMessage = "Soru İçeriği Giriniz!")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Kategori")]
        [Required(ErrorMessage = "Kategori Seçiniz!")]
        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }

        public int UserId { get; set; }
        public string? UserName { get; set; }

        public int AnswerCount { get; set; }
    }
}
