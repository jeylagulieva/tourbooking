using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public User? GetByEmail(string email)
        {
            using AppDbContext context = new AppDbContext();
            return context.Users.FirstOrDefault(u => u.Email == email);
        }
    }
}
