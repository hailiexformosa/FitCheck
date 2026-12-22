using FitCheck.Web.Data;
using FitCheck.Web.Repositories;
using FitCheck.Web.Models.Domain;
using FitCheck.Web.Models.Configuration;
using FitCheck.Web.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

namespace FitCheck.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddAntiforgery(options =>
            {
                options.HeaderName = "X-CSRF-TOKEN";

                options.Cookie.Name = "FitCheck.Antiforgery";

                options.Cookie.HttpOnly = true;

                options.Cookie.SecurePolicy =
                    CookieSecurePolicy.Always;

                options.Cookie.SameSite =
                    SameSiteMode.Strict;
            });

            builder.Services.AddDbContext<FitCheckDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString(
                        "FitCheckDbConnectionString")));

            builder.Services.AddScoped<IUserRepository,
                UserRepository>();

            builder.Services.AddScoped<IOutfitAnalysisRepository,
                OutfitAnalysisRepository>();

            builder.Services.AddScoped<IPasswordHasher<User>,
                PasswordHasher<User>>();

            builder.Services.Configure<CloudinarySettings>(
                builder.Configuration.GetSection("Cloudinary"));

            builder.Services.AddScoped<ICloudinaryService,
                CloudinaryService>();

            builder.Services.Configure<CodexSettings>(
                builder.Configuration.GetSection("Codex"));

            builder.Services.AddScoped<ICodexService,
                CodexService>();

            builder.Services.AddAuthentication(
                CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.AccessDeniedPath = "/Account/AccessDenied";

                    options.Cookie.Name = "FitCheck.Auth";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.Cookie.SameSite = SameSiteMode.Lax;

                    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);

                    options.Events.OnRedirectToLogin = context =>
                    {
                        if (context.Request.Path.StartsWithSegments("/api"))
                        {
                            context.Response.StatusCode = 401;
                        }
                        else
                        {
                            context.Response.Redirect(context.RedirectUri);
                        }

                        return Task.CompletedTask;
                    };

                    options.Events.OnRedirectToAccessDenied = context =>
                    {
                        if (context.Request.Path.StartsWithSegments("/api"))
                        {
                            context.Response.StatusCode = 403;
                        }
                        else
                        {
                            context.Response.Redirect(context.RedirectUri);
                        }

                        return Task.CompletedTask;
                    };
                });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                DatabaseSeeder.SeedUsers(app.Services);
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}