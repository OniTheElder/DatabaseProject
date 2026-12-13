using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Contexts;
using UniversitySystem.Helpers;
using UniversitySystem.Migrations;

namespace UniversitySystem.Data;

public static class SeedData {
    public static async Task EnsureRolesAndAdminAsync(WebApplication app) {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await db.Database.MigrateAsync();

        foreach (var role in new[] { "Admin", "Faculty", "Student" })
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole<int>(role));

        if (await users.FindByEmailAsync("admin@university.edu") is null) {
            var admin = new ApplicationUser { UserName = "admin@university.edu", Email = "admin@university.edu", EmailConfirmed = true };
            await users.CreateAsync(admin, "Admin123!");
            await users.AddToRoleAsync(admin, "Admin");
        }

        if (!await db.Departments.AnyAsync()) await SeedDemoAsync(db, users);
    }

    private static async Task SeedDemoAsync(ApplicationDbContext db, UserManager<ApplicationUser> users) {
        var today = DateOnly.FromDateTime(DateTime.Today);

        var cs = new Department { Name = "Computer Science", Building = "B4", PhoneNumber = "0225550101" };
        var math = new Department { Name = "Mathematics", Building = "A1", PhoneNumber = "0225550102" };
        var eng = new Department { Name = "Electrical Engineering", Building = "C2", PhoneNumber = "0225550103" };
        db.Departments.AddRange(cs, math, eng);

        var courses = new[] {
            new Course { Code = "CS101", Name = "Introduction to Programming", CreditHours = 3, Department = cs },
            new Course { Code = "CS201", Name = "Data Structures", CreditHours = 3, Department = cs },
            new Course { Code = "CS305", Name = "Database Systems", CreditHours = 3, Department = cs },
            new Course { Code = "CS340", Name = "Operating Systems", CreditHours = 4, Department = cs },
            new Course { Code = "MA101", Name = "Calculus I", CreditHours = 3, Department = math },
            new Course { Code = "MA210", Name = "Linear Algebra", CreditHours = 3, Department = math },
            new Course { Code = "EE201", Name = "Circuit Analysis", CreditHours = 4, Department = eng },
        };
        db.Courses.AddRange(courses);

        var omar = new Professor { FirstName = "Omar", LastName = "Nasser", Email = "omar.nasser@university.edu", PhoneNumber = "01000000001", Title = "Professor", HireDate = new(2012, 9, 1), Department = cs };
        var hana = new Professor { FirstName = "Hana", LastName = "Saleh", Email = "hana.saleh@university.edu", PhoneNumber = "01000000002", Title = "Associate Professor", HireDate = new(2016, 2, 1), Department = cs };
        var karim = new Professor { FirstName = "Karim", LastName = "Fahmy", Email = "karim.fahmy@university.edu", PhoneNumber = "01000000003", Title = "Lecturer", HireDate = new(2020, 9, 1), Department = math };
        var mona = new Professor { FirstName = "Mona", LastName = "Adel", Email = "mona.adel@university.edu", PhoneNumber = "01000000004", Title = "Assistant Professor", HireDate = new(2019, 9, 1), Department = eng };
        var professors = new[] { omar, hana, karim, mona };
        db.Professors.AddRange(professors);

        var names = new[] {
            ("Layla", "Mansour", "F", cs, 3), ("Youssef", "Hamdi", "M", cs, 3), ("Nour", "Khalil", "F", cs, 2),
            ("Ahmed", "Zaki", "M", math, 2), ("Salma", "Fouad", "F", eng, 1), ("Ali", "Ramadan", "M", cs, 1),
        };
        var students = names.Select((n, i) => new Student {
            FirstName = n.Item1, LastName = n.Item2, Gender = n.Item3, Department = n.Item4, Level = n.Item5,
            Email = $"{n.Item1.ToLower()}.{n.Item2.ToLower()}@student.university.edu", PhoneNumber = $"0111000000{i}",
            DateOfBirth = new(2004 - n.Item5, 3 + i, 10), AdmissionDate = new(2026 - n.Item5, 9, 1)
        }).ToArray();
        db.Students.AddRange(students);

        var past = new Semester {
            Name = "Spring " + (today.Year), StartDate = today.AddMonths(-10), EndDate = today.AddMonths(-6),
            RegistrationStartDate = today.AddMonths(-11), RegistrationDeadline = today.AddMonths(-10).AddDays(7)
        };
        var current = new Semester {
            Name = "Fall " + (today.Year), StartDate = today.AddDays(-20), EndDate = today.AddMonths(3),
            RegistrationStartDate = today.AddDays(-30), RegistrationDeadline = today.AddDays(14)
        };
        db.Semesters.AddRange(past, current);
        await db.SaveChangesAsync();

        Section Sec(Course c, Professor p, Semester s, string room, string schedule, int cap)
            => new() { Course = c, Professor = p, Semester = s, Room = room, Schedule = schedule, Capacity = cap };
        var pastSections = new[] {
            Sec(courses[0], omar, past, "B4-101", "Sun,Tue 09:00-10:30", 40),
            Sec(courses[4], karim, past, "A1-201", "Mon,Wed 09:00-10:30", 40),
            Sec(courses[6], mona, past, "C2-110", "Sun,Tue 11:00-12:30", 30),
        };
        var currentSections = new[] {
            Sec(courses[2], omar, current, "B4-204", "Mon,Wed 12:00-13:30", 35),
            Sec(courses[2], hana, current, "B4-205", "Sun,Tue 14:00-15:30", 35),
            Sec(courses[1], hana, current, "B4-101", "Sun,Tue 09:00-10:30", 40),
            Sec(courses[3], omar, current, "B4-301", "Mon,Wed 09:00-10:30", 5),
            Sec(courses[5], karim, current, "A1-201", "Sun,Tue 11:00-12:30", 40),
            Sec(courses[4], karim, current, "A1-105", "Mon,Wed 14:00-15:30", 40),
            Sec(courses[6], mona, current, "C2-110", "Thu 09:00-12:00", 30),
        };
        db.Sections.AddRange(pastSections);
        db.Sections.AddRange(currentSections);
        await db.SaveChangesAsync();

        var marks = new (decimal C, decimal M, decimal F)[] { (36, 22, 31), (30, 18, 25), (25, 12, 18), (38, 23, 33), (20, 10, 14), (33, 20, 28) };
        for (var i = 0; i < students.Length; i++) {
            foreach (var section in pastSections.Take(i % 2 == 0 ? 3 : 2)) {
                var m = marks[(i + section.Id) % marks.Length];
                var total = m.C + m.M + m.F;
                var (letter, points) = GradingPolicy.ToLetter(total);
                db.Enrollments.Add(new Enrollment {
                    Student = students[i], Section = section, Status = "Completed", EnrollDate = past.RegistrationStartDate.AddDays(2),
                    Grades = [new Grade { CourseWork = m.C, Midterm = m.M, FinalExam = m.F, Total = total, LetterGrade = letter, GradePoints = points }]
                });
            }
        }
        for (var i = 0; i < 4; i++) {
            db.Enrollments.Add(new Enrollment { Student = students[i], Section = currentSections[0], Status = "Registered", EnrollDate = current.RegistrationStartDate.AddDays(1) });
            db.Enrollments.Add(new Enrollment { Student = students[i], Section = currentSections[2], Status = "Registered", EnrollDate = current.RegistrationStartDate.AddDays(1) });
            db.Enrollments.Add(new Enrollment { Student = students[i], Section = currentSections[3], Status = "Registered", EnrollDate = current.RegistrationStartDate.AddDays(1) });
        }
        db.Alerts.Add(new Alert { Student = students[0], AlertType = "Deadline", Message = $"Registration for {current.Name} closes on {current.RegistrationDeadline:dd MMM}.", CreateAt = DateTime.Now.AddDays(-1) });
        await db.SaveChangesAsync();

        foreach (var p in professors) {
            var u = new ApplicationUser { UserName = p.Email, Email = p.Email, EmailConfirmed = true, ProfessorId = p.Id };
            await users.CreateAsync(u, p.FirstName + "2026!");
            await users.AddToRoleAsync(u, "Faculty");
        }
        foreach (var s in students) {
            var u = new ApplicationUser { UserName = s.Email, Email = s.Email, EmailConfirmed = true, StudentId = s.Id };
            await users.CreateAsync(u, s.FirstName + "2026!");
            await users.AddToRoleAsync(u, "Student");
        }
    }
}
