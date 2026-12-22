using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Models;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Repositories
{
    public class CategoryRepository : GenericRepository<Category>
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<CategorySummaryModel>> GetActiveWithQuestionCountAsync()
        {
            return await _context.Categories
                .Where(c => c.IsActive)
                .Select(c => new CategorySummaryModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    QuestionCount = c.Questions != null ? c.Questions.Count(q => q.IsActive) : 0
                })
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
    }
}
