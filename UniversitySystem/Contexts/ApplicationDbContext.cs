using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Data;
using UniversitySystem.Migrations;

namespace UniversitySystem.Contexts;

public partial class ApplicationDbContext 
    : IdentityDbContext<ApplicationUser, IdentityRole<int>, int> {
    public virtual DbSet<Alert> Alerts { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Enrollment> Enrollments { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<Professor> Professors { get; set; }

    public virtual DbSet<Section> Sections { get; set; }

    public virtual DbSet<Semester> Semesters { get; set; }

    public virtual DbSet<Student> Students { get; set; }
    
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) {
    }
    
    protected override void OnModelCreating(ModelBuilder builder) {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(u => {
            u.HasOne(x => x.Student).WithOne().HasForeignKey<ApplicationUser>(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
            u.HasOne(x => x.Professor).WithOne().HasForeignKey<ApplicationUser>(x => x.ProfessorId)
                .OnDelete(DeleteBehavior.Cascade);
            u.ToTable(t => t.HasCheckConstraint("CK_User_OneLink", "NOT (StudentId IS NOT NULL AND ProfessorId IS NOT NULL)"));
        });

        builder.Entity<Alert>(entity => {
            entity.HasKey(e => e.Id).HasName("PK__Alerts__3214EC078B54D76B");

            entity.Property(e => e.AlertType).HasMaxLength(100);
            entity.Property(e => e.CreateAt).HasColumnType("datetime");
            entity.Property(e => e.Message).HasMaxLength(255);

            entity.HasOne(d => d.Student).WithMany(p => p.Alerts)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Alerts__StudentI__2A164134");
        });

        builder.Entity<Course>(entity => {
            entity.HasKey(e => e.Id).HasName("PK__Courses__3214EC078F845D10");

            entity.Property(e => e.Code).HasMaxLength(10);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.Department).WithMany(p => p.Courses)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Courses__Departm__2CF2ADDF");
        });

        builder.Entity<Department>(entity => {
            entity.HasKey(e => e.Id).HasName("PK__Departme__3214EC07089839B6");

            entity.Property(e => e.Building).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(11)
                .IsUnicode(false);
        });

        builder.Entity<Enrollment>(entity => {
            entity.HasKey(e => e.Id).HasName("PK__Enrollme__3214EC077AE313B0");
            entity.ToTable(tb => tb.HasTrigger("trg_Enrollments_Count"));

            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Section).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.SectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Enrollmen__Secti__3864608B");

            entity.HasOne(d => d.Student).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Enrollmen__Stude__37703C52");
        });

        builder.Entity<Grade>(entity => {
            entity.HasKey(e => e.Id).HasName("PK__Grades__3214EC07447C2162");

            entity.Property(e => e.CourseWork).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.FinalExam).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.GradePoints).HasColumnType("decimal(3, 2)");
            entity.Property(e => e.LetterGrade)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.Midterm).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Total).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Enrollment).WithMany(p => p.Grades)
                .HasForeignKey(d => d.EnrollmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Grades__Enrollme__3B40CD36");
        });

        builder.Entity<Professor>(entity => {
            entity.HasKey(e => e.Id).HasName("PK__Professo__3214EC07FE84062A");

            entity.HasIndex(e => e.PhoneNumber, "UQ__Professo__85FB4E38523CB2F9").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Professo__A9D10534AC4C8C6B").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.PhoneNumber).HasMaxLength(11);
            entity.Property(e => e.Title).HasMaxLength(30);

            entity.HasOne(d => d.Department).WithMany(p => p.Professors)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Professor__Depar__2180FB33");
        });

        builder.Entity<Section>(entity => {
            entity.HasKey(e => e.Id).HasName("PK__Sections__3214EC0749AD65AA");

            entity.Property(e => e.EnrolledCount).HasDefaultValue(0);
            entity.Property(e => e.Room)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Schedule)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Course).WithMany(p => p.Sections)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Sections__Course__31B762FC");

            entity.HasOne(d => d.Professor).WithMany(p => p.Sections)
                .HasForeignKey(d => d.ProfessorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Sections__Profes__32AB8735");

            entity.HasOne(d => d.Semester).WithMany(p => p.Sections)
                .HasForeignKey(d => d.SemesterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Sections__Semest__339FAB6E");
        });

        builder.Entity<Semester>(entity => {
            entity.HasKey(e => e.Id).HasName("PK__Semester__3214EC07B09A45F8");

            entity.Property(e => e.Name).HasMaxLength(20);
        });

        builder.Entity<Student>(entity => {
            entity.HasKey(e => e.Id).HasName("PK__Students__3214EC07D0C875BE");

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(11)
                .IsUnicode(false);

            entity.HasOne(d => d.Department).WithMany(p => p.Students)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Students__Depart__245D67DE");
        });

        OnModelCreatingPartial(builder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
