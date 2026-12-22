using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class PortalHomeViewModel
    {
        public List<QuestionModel> Questions { get; set; } = new();
        public List<CategorySummaryModel> Categories { get; set; } = new();
        public int? SelectedCategoryId { get; set; }
        public string? SearchQuery { get; set; }
        public string SortBy { get; set; } = "newest";

        public int TotalQuestions { get; set; }
        public int TotalAnswers { get; set; }
        public int TotalUsers { get; set; }
        public int SolvedQuestions { get; set; }
    }

    public class CategorySummaryModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int QuestionCount { get; set; }
    }

    public class ProfileViewModel
    {
        public UserModel User { get; set; } = new();
        public List<QuestionModel> Questions { get; set; } = new();
        public List<AnswerModel> Answers { get; set; } = new();
        public int AcceptedAnswerCount { get; set; }
        public ChangePasswordModel ChangePassword { get; set; } = new();
    }

    public class ChangePasswordModel
    {
        [Display(Name = "Mevcut Parola")]
        [Required(ErrorMessage = "Mevcut parolanızı giriniz!")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Display(Name = "Yeni Parola")]
        [Required(ErrorMessage = "Yeni parolanızı giriniz!")]
        [MinLength(4, ErrorMessage = "Parola en az 4 karakter olmalıdır.")]
        public string NewPassword { get; set; } = string.Empty;

        [Display(Name = "Yeni Parola Tekrar")]
        [Required(ErrorMessage = "Yeni parolanızı tekrar giriniz!")]
        [Compare("NewPassword", ErrorMessage = "Yeni parolalar eşleşmiyor!")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}
