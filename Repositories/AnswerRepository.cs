using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories
{
    public class AnswerRepository : GenericRepository<Answer>
    {
        public AnswerRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Answer>> GetAllWithDetailsAsync(int? questionId = null)
        {
            var query = _context.Answers
                .Include(a => a.Question)
                .Include(a => a.User)
                .AsQueryable();

            if (questionId.HasValue && questionId.Value > 0)
            {
                query = query.Where(a => a.QuestionId == questionId.Value);
            }

            return await query.OrderByDescending(a => a.Id).ToListAsync();
        }
    }
}
