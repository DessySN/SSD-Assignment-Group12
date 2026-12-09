
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SSD_LAB1.Data;
using SSD_LAB1.Models;

namespace SSD_LAB1
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Hide the Kestrel server header
            builder.WebHost.ConfigureKestrel(options =>
            {
                options.AddServerHeader = false;
            });

            builder.Logging.SetMinimumLevel(LogLevel.Debug);

            // Get the database connection string from configuration
            var connectionString = builder.Configuration
                .GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' not found.");

            // Register the database
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            // Configure antiforgery cookie security
            builder.Services.AddAntiforgery(options =>
            {
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            // Configure ASP.NET Core Identity
            builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;

                // Account lockout settings
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            // Add HTTP security response headers
            app.Use(async (context, next) =>
            {
                context.Response.OnStarting(() =>
                {
                    context.Response.Headers["Content-Security-Policy"] =
                        "default-src 'self'; object-src 'none'; " +
                        "frame-ancestors 'self'; base-uri 'self'";

                    context.Response.Headers["X-Frame-Options"] =
                        "SAMEORIGIN";

                    context.Response.Headers["X-Content-Type-Options"] =
                        "nosniff";

                    // Disable the obsolete browser XSS filter
                    context.Response.Headers["X-XSS-Protection"] = "0";

                    context.Response.Headers["Cache-Control"] =
                        "no-store";

                    return Task.CompletedTask;
                });

                await next();
            });

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.MapRazorPages()
                .WithStaticAssets();

            // Initialize roles and users and check database
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();

                var connection = db.Database.GetDbConnection();

                Console.WriteLine("========== DATABASE CHECK ==========");
                Console.WriteLine($"Server: {connection.DataSource}");
                Console.WriteLine($"Database: {connection.Database}");
                Console.WriteLine("====================================");

                await DbInitializer.SeedUsersAndRoles(
                    scope.ServiceProvider);
            }

            app.Run();
        }
    }
}
