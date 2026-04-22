using GLMS.Web.Data;
using Microsoft.EntityFrameworkCore;
using GLMS.Web.Patterns.Factory;
using GLMS.Web.Patterns.Observer;
using GLMS.Web.Patterns.Strategy;
using GLMS.Web.Services;



namespace GLMS.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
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

            // Seed the database
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                SeedData.InitializeAsync(context).GetAwaiter().GetResult();
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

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
