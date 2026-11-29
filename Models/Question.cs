namespace SoruCevapPortali.Models
{
    public class Question : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public ICollection<Answer>? Answers { get; set; }
    }
}
