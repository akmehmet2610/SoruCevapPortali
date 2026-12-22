using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories
{
    public class QuestionRepository : GenericRepository<Question>
    {
        public QuestionRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Question>> GetAllWithDetailsAsync()
        {
            return await _context.Questions
                .Include(q => q.Category)
                .Include(q => q.User)
                .Include(q => q.Answers)
                .OrderByDescending(q => q.Id)
                .ToListAsync();
        }

        public async Task<List<Question>> GetActiveWithDetailsAsync(int? categoryId = null, string? search = null, string? sort = "newest")
        {
            var query = _context.Questions
                .Include(q => q.Category)
                .Include(q => q.User)
                .Include(q => q.Answers)
                .Where(q => q.IsActive && q.Category != null && q.Category.IsActive)
                .AsQueryable();

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(q => q.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(q =>
                    q.Title.ToLower().Contains(term) ||
                    q.Content.ToLower().Contains(term) ||
                    (q.Category != null && q.Category.Name.ToLower().Contains(term)));
            }

            query = sort switch
            {
                "mostAnswered" => query.OrderByDescending(q => q.Answers!.Count).ThenByDescending(q => q.Id),
                "unanswered" => query.Where(q => q.Answers == null || !q.Answers.Any()).OrderByDescending(q => q.Id),
                "solved" => query.Where(q => q.Answers != null && q.Answers.Any(a => a.IsAccepted)).OrderByDescending(q => q.Id),
                "popular" => query.OrderByDescending(q => q.ViewCount).ThenByDescending(q => q.Id),
                _ => query.OrderByDescending(q => q.Id)
            };

            return await query.ToListAsync();
        }

        public async Task<Question?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Questions
                .Include(q => q.Category)
                .Include(q => q.User)
                .Include(q => q.Answers!)
                    .ThenInclude(a => a.User)
                .FirstOrDefaultAsync(q => q.Id == id);
        }

        public async Task<List<Question>> GetByUserIdWithDetailsAsync(string userId)
        {
            return await _context.Questions
                .Include(q => q.Category)
                .Include(q => q.User)
                .Include(q => q.Answers)
                .Where(q => q.UserId == userId)
                .OrderByDescending(q => q.Id)
                .ToListAsync();
        }
    }
}
