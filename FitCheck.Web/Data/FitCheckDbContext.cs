using FitCheck.Web.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace FitCheck.Web.Data
{
    public class FitCheckDbContext : DbContext
    {
        public FitCheckDbContext(DbContextOptions<FitCheckDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> User { get; set; }

        public DbSet<OutfitAnalysis> OutfitAnalysis { get; set; }
    }
}