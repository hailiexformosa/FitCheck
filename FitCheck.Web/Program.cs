using FitCheck.Web.Data;
using FitCheck.Web.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FitCheck.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<FitCheckDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString(
                        "FitCheckDbConnectionString")));

            builder.Services.AddScoped<IUserRepository, UserRepository>();

            builder.Services.AddScoped<IOutfitAnalysisRepository,
                OutfitAnalysisRepository>();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}