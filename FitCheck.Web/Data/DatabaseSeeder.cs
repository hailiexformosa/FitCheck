using FitCheck.Web.Models.Domain;
using FitCheck.Web.Repositories;
using Microsoft.AspNetCore.Identity;

namespace FitCheck.Web.Data
{
    public class DatabaseSeeder
    {
        public static void SeedUsers(IServiceProvider services)
        {
            using (var scope = services.CreateScope())
            {
                var userRepository = scope.ServiceProvider
                    .GetRequiredService<IUserRepository>();

                var passwordHasher = scope.ServiceProvider
                    .GetRequiredService<IPasswordHasher<User>>();

                var configuration = scope.ServiceProvider
                    .GetRequiredService<IConfiguration>();

                var password1 = configuration["TestUsers:User1Password"];
                var password2 = configuration["TestUsers:User2Password"];

                if (userRepository.GetByEmail("testuser1@fitcheck.com") == null)
                {
                    if (string.IsNullOrWhiteSpace(password1))
                    {
                        throw new InvalidOperationException(
                            "Test User 1 password is not configured.");
                    }

                    var user = new User
                    {
                        Id = Guid.NewGuid(),
                        Username = "TestUser1",
                        Email = "testuser1@fitcheck.com"
                    };

                    user.PasswordHash =
                        passwordHasher.HashPassword(user, password1);

                    userRepository.Add(user);
                }

                if (userRepository.GetByEmail("testuser2@fitcheck.com") == null)
                {
                    if (string.IsNullOrWhiteSpace(password2))
                    {
                        throw new InvalidOperationException(
                            "Test User 2 password is not configured.");
                    }

                    var user = new User
                    {
                        Id = Guid.NewGuid(),
                        Username = "TestUser2",
                        Email = "testuser2@fitcheck.com"
                    };

                    user.PasswordHash =
                        passwordHasher.HashPassword(user, password2);

                    userRepository.Add(user);
                }
            }
        }
    }
}