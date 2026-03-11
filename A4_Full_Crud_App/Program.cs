using A4_Full_Crud_App.Models;
using Microsoft.EntityFrameworkCore;

namespace A4_Full_Crud_App
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Inject the DbContext child class.
            // The controller will use it by receiving it as a parameter in its constructor.
            builder.Services.AddDbContext<CarDbContext>(options =>
                options.UseSqlite(builder.Configuration.GetConnectionString("CarDb"))
            );

            // Authentication
            builder.Services.AddAuthentication("app-cookie")
                .AddCookie("app-cookie", options =>
                {
                    options.LoginPath = "/Auth/Login";
                    options.AccessDeniedPath = "/Auth/Denied";
                });

            // Authorization with Admin policy
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy =>
                    policy.RequireAssertion(context =>
                        context.User.HasClaim(c => c.Type == "IsAdmin" && c.Value == "true")));
            });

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
