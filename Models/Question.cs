namespace SoruCevapPortali.Models
{
    public class Question : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int ViewCount { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public string UserId { get; set; } = string.Empty;
        public AppUser? User { get; set; }

        public ICollection<Answer>? Answers { get; set; }
    }
}
