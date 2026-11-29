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

        public async Task<Question?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Questions
                .Include(q => q.Category)
                .Include(q => q.User)
                .Include(q => q.Answers!)
                    .ThenInclude(a => a.User)
                .FirstOrDefaultAsync(q => q.Id == id);
        }
    }
}
