using GymManagmentSystem.Context;
using Microsoft.EntityFrameworkCore;
using MVC03.Repositories.Classes;
using MVC03.Repositories.Interfaces;

namespace GymManagmentSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<GymDBContext>(Options=>{
                Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddScoped<IPlanRepository,PlanRepository>();
            builder.Services.AddScoped<IMemberShipRepository, MemberShipRepository>();
            //builder.Services.AddSingleton<IPlanRepository, IPlanRepository>();
            //builder.Services.AddTransient<IPlanRepository, IPlanRepository>();
            var app = builder.Build();
            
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
