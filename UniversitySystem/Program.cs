using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Contexts;
using UniversitySystem.Data;

namespace UniversitySystem;

public class Program {
    public static async Task Main(string[] args) {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllersWithViews();
        builder.Services.AddDbContext<ApplicationDbContext>(options => {
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
        });
        
        builder.Services
            .AddIdentity<ApplicationUser, IdentityRole<int>>(o => {
                o.User.RequireUniqueEmail = true;
                o.Password.RequiredLength = 8;
                o.Password.RequireNonAlphanumeric = false;       
                o.Lockout.MaxFailedAccessAttempts = 5;       
                o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()       
            .AddDefaultTokenProviders()                              
            .AddClaimsPrincipalFactory<AppClaimsPrincipalFactory>(); 

        builder.Services.ConfigureApplicationCookie(o => {
            o.LoginPath = "/Account/Login";
            o.AccessDeniedPath = "/Account/AccessDenied";
            o.ExpireTimeSpan = TimeSpan.FromHours(8);
        });

        var app = builder.Build();

        if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Account/Error");
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();   // must be BEFORE UseAuthorization
        app.UseAuthorization();

        app.MapControllerRoute("areas",   "{area:exists}/{controller}/{action=Index}/{id?}");
        app.MapControllerRoute("default", "{controller=Account}/{action=Login}/{id?}");

        await SeedData.EnsureRolesAndAdminAsync(app);  
        app.Run();
    }
}