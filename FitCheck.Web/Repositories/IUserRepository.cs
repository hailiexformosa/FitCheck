using FitCheck.Web.Models.Domain;

namespace FitCheck.Web.Repositories
{
    public interface IUserRepository
    {
        User Add(User user);

        User? Get(Guid id);

        User? GetByEmail(string email);
    }
}