using GLMS.Web.Data;
using GLMS.Web.Repositories;
using GLMS.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Controllers + Views
            builder.Services.AddControllersWithViews();

            // Database
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Repositories
            builder.Services.AddScoped<IContractRepository, ContractRepository>();
            builder.Services.AddScoped<IClientRepository, ClientRepository>(); 

            // Services
            builder.Services.AddScoped<FileService>();
            builder.Services.AddScoped<CurrencyService>();
            builder.Services.AddScoped<IServiceRequestRepository, ServiceRequestRepository>();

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