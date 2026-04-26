using Assigment.Driver_repo;
using Assigment.Models;
using Assigment.Ride_repo;
using Assigment.User_repo;
using Assigment.VehicleType_repo;
using Microsoft.EntityFrameworkCore;

namespace Assigment
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppdbContext>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped<IUser, repo_user>();
            builder.Services.AddScoped<IVehicleTye,repo_vehicletype>();
            builder.Services.AddScoped<IDriver, repo_driver>();
            builder.Services.AddScoped<IRide, repo_Ride>();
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
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
