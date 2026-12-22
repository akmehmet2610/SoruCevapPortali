using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class AnswerModel : BaseModel
    {
        [Display(Name = "Cevap İçeriği")]
        [Required(ErrorMessage = "Cevap İçeriği Giriniz!")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Kabul Edilen Cevap")]
        public bool IsAccepted { get; set; }

        [Display(Name = "Soru")]
        public int QuestionId { get; set; }
        public string? QuestionTitle { get; set; }

        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? UserFullName { get; set; }
        public string? UserPhotoUrl { get; set; }
    }
}
