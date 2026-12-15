using GLMS.Web.Data;
using Microsoft.EntityFrameworkCore;
using GLMS.Web.Patterns.Factory;
using GLMS.Web.Patterns.Observer;
using GLMS.Web.Patterns.Strategy;
using GLMS.Web.Services;
using GLMS.Web.ApiServices;

namespace GLMS.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            // Keep DbContext for FileService and direct DB needs
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Session for storing JWT token
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(8);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
            builder.Services.AddHttpContextAccessor();

            // ApiClient - points to GLMS.API
            builder.Services.AddHttpClient<ApiClient>(client =>
            {
                client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!);
            });

            // Keep existing services
            builder.Services.AddScoped<StandardContractFactory>();
            builder.Services.AddScoped<PremiumContractFactory>();
            builder.Services.AddScoped<ExpressContractFactory>();
            builder.Services.AddScoped<ContractStatusNotifier>();
            builder.Services.AddScoped<LoggingObserver>();
            builder.Services.AddScoped<ExpiryAlertObserver>();
            builder.Services.AddScoped<ActiveContractValidationStrategy>();
            builder.Services.AddScoped<DateRangeValidationStrategy>();
            builder.Services.AddScoped<ContractValidationContext>();
            builder.Services.AddScoped<ContractValidationService>();
            builder.Services.AddScoped<FileService>();
            builder.Services.AddHttpClient<CurrencyService>();

            var app = builder.Build();

           
            // Seed the database (skip if DB unavailable e.g. in Docker without direct DB access)
            try
            {
                using (var scope = app.Services.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    SeedData.InitializeAsync(context).GetAwaiter().GetResult();
                }
            }
            catch (Exception ex)
            {
                var logger = app.Services.GetRequiredService<ILogger<Program>>();
                logger.LogWarning("Seeding skipped: {Message}", ex.Message);
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (UnauthorizedAccessException)
                {
                    context.Response.Redirect("/Account/Login");
                }
            });
            app.UseRouting();
            app.UseSession();
            app.UseAuthorization();
            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}