using FitCheck.Web.Data;
using FitCheck.Web.Models.Domain;

namespace FitCheck.Web.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly FitCheckDbContext fitCheckDbContext;

        public UserRepository(FitCheckDbContext fitCheckDbContext)
        {
            this.fitCheckDbContext = fitCheckDbContext;
        }

        public User Add(User user)
        {
            fitCheckDbContext.User.Add(user);
            fitCheckDbContext.SaveChanges();

            return user;
        }

        public User? Get(Guid id)
        {
            return fitCheckDbContext.User
                .FirstOrDefault(x => x.Id == id);
        }

        public User? GetByEmail(string email)
        {
            return fitCheckDbContext.User
                .FirstOrDefault(x => x.Email == email);
        }
    }
}