using Microsoft.EntityFrameworkCore;
using DataAccess_Tier.Repositories;
using Business_Tier.Services;
using Business_Tier.IServices;
using DataAccess_Tier.IRepositories;
namespace N_Tier_Arcitecture
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            var config = builder.Configuration;
            builder.Services.AddDbContext<StudentDBContext>(options => options.UseSqlServer(config.GetConnectionString("dbcs")));
            builder.Services.AddScoped<IStudentService, StudentService>();
            builder.Services.AddTransient(typeof(IGenericRepository<>),typeof(GenericRepository<>));
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Student}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
