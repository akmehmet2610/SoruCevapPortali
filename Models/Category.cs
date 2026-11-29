namespace SoruCevapPortali.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public ICollection<Question>? Questions { get; set; }
    }
}
