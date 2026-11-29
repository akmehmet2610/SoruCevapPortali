using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories
{
    public class UserRepository : GenericRepository<User>
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }
    }
}
