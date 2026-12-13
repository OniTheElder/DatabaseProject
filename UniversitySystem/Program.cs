using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Contexts;
using UniversitySystem.Data;
using UniversitySystem.Mappings;
using UniversitySystem.Repositories.Classes;
using UniversitySystem.Repositories.Interfaces;
using UniversitySystem.Services.Classes;
using UniversitySystem.Services.Common;
using UniversitySystem.Services.Interfaces;

namespace UniversitySystem;

public class Program {
    public static async Task Main(string[] args) {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllersWithViews()
            .AddRazorOptions(o => {
                o.AreaViewLocationFormats.Clear();
                o.AreaViewLocationFormats.Add("/Views/{2}/{1}/{0}.cshtml");
                o.AreaViewLocationFormats.Add("/Views/Shared/{0}.cshtml");
            });
        builder.Services.AddDbContext<ApplicationDbContext>(options => {
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
        });
        
        builder.Services
            .AddIdentity<ApplicationUser, IdentityRole<int>>(o => {
                o.User.RequireUniqueEmail = true;
                o.Password.RequiredLength = 8;
                o.Password.RequireNonAlphanumeric = true;       
                o.Lockout.MaxFailedAccessAttempts = 3;       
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

        builder.Services.AddAutoMapper(cfg => cfg.LicenseKey = builder.Configuration["AutoMapper:LicenseKey"], typeof(Program));
        builder.Services.Configure<AcademicOptions>(builder.Configuration.GetSection("Academic"));

        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        builder.Services.AddScoped<ICourseRepository, CourseRepository>();
        builder.Services.AddScoped<IProfessorRepository, ProfessorRepository>();
        builder.Services.AddScoped<IStudentRepository, StudentRepository>();
        builder.Services.AddScoped<ISemesterRepository, SemesterRepository>();
        builder.Services.AddScoped<ISectionRepository, SectionRepository>();
        builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
        builder.Services.AddScoped<IAlertRepository, AlertRepository>();
        builder.Services.AddScoped<IReportRepository, ReportRepository>();

        builder.Services.AddScoped<IAccountService, AccountService>();
        builder.Services.AddScoped<IUserAccountService, UserAccountService>();
        builder.Services.AddScoped<IDepartmentService, DepartmentService>();
        builder.Services.AddScoped<ICourseService, CourseService>();
        builder.Services.AddScoped<IProfessorService, ProfessorService>();
        builder.Services.AddScoped<IStudentService, StudentService>();
        builder.Services.AddScoped<ISemesterService, SemesterService>();
        builder.Services.AddScoped<ISectionService, SectionService>();
        builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
        builder.Services.AddScoped<ITimetableService, TimetableService>();
        builder.Services.AddScoped<IGradeService, GradeService>();
        builder.Services.AddScoped<IFacultyService, FacultyService>();
        builder.Services.AddScoped<IAlertService, AlertService>();
        builder.Services.AddScoped<IReportService, ReportService>();

        var app = builder.Build();

        if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Account/Error");
        
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute("areas",   "{area:exists}/{controller}/{action=Index}/{id?}");
        app.MapControllerRoute("default", "{controller=Account}/{action=Login}/{id?}");

        await SeedData.EnsureRolesAndAdminAsync(app);  
        app.Run();
    }
}