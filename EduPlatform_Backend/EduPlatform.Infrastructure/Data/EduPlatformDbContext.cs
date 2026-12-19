using System;
using System.Collections.Generic;
using EduPlatform.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EduPlatform.Infrastructure.Data;

public partial class EduPlatformDbContext : DbContext
{
    public EduPlatformDbContext()
    {
    }

    public EduPlatformDbContext(DbContextOptions<EduPlatformDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Enrollment> Enrollments { get; set; }

    public virtual DbSet<Instructor> Instructors { get; set; }

    public virtual DbSet<InstructorSite> InstructorSites { get; set; }

    public virtual DbSet<InstructorSiteMember> InstructorSiteMembers { get; set; }

    public virtual DbSet<Lesson> Lessons { get; set; }

    public virtual DbSet<LessonContent> LessonContents { get; set; }

    public virtual DbSet<LessonProgress> LessonProgresses { get; set; }

    public virtual DbSet<PlatformPurchase> PlatformPurchases { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Section> Sections { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentProfile> StudentProfiles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserLoginCode> UserLoginCodes { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=EduPlatformDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasIndex(e => new { e.InstructorSiteId, e.Code }, "UQ_Courses_Site_Code").IsUnique();

            entity.Property(e => e.Code).HasMaxLength(30);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.DurationHours).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PublishedAt).HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.Title).HasMaxLength(150);

            entity.HasOne(d => d.InstructorSite).WithMany(p => p.Courses)
                .HasForeignKey(d => d.InstructorSiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Courses_InstructorSites");

            entity.HasOne(d => d.InstructorSiteMember).WithMany(p => p.Courses)
                .HasPrincipalKey(p => new { p.InstructorSiteMemberId, p.InstructorSiteId })
                .HasForeignKey(d => new { d.InstructorSiteMemberId, d.InstructorSiteId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Courses_InstructorSiteMembers");
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasIndex(e => new { e.StudentId, e.CourseId }, "UQ_Enrollments_StudentId_CourseId").IsUnique();

            entity.Property(e => e.CompletionDate).HasColumnType("datetime");
            entity.Property(e => e.EnrollmentDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FinalGrade).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.Course).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.CourseId)
                .HasConstraintName("FK_Enrollments_Courses");

            entity.HasOne(d => d.Student).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_Enrollments_Students");
        });

        modelBuilder.Entity<Instructor>(entity =>
        {
            entity.HasIndex(e => e.UserId, "UQ_Instructors_UserId").IsUnique();
        });

        modelBuilder.Entity<InstructorSite>(entity =>
        {
            entity.HasIndex(e => e.CustomDomain, "UQ_CustomDomain").IsUnique();

            entity.Property(e => e.CustomDomain).HasMaxLength(50);
            entity.Property(e => e.LogoUrl).HasMaxLength(2048);
            entity.Property(e => e.SiteName).HasMaxLength(50);
            entity.Property(e => e.SiteStatus).HasMaxLength(10);
            entity.Property(e => e.TrialEndDate)
                .HasDefaultValueSql("(dateadd(day,(14),getdate()))")
                .HasColumnType("datetime");
            entity.Property(e => e.TrialStartDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.OwnerUser).WithMany(p => p.InstructorSites)
                .HasForeignKey(d => d.OwnerUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InstructorSites_Users");
        });

        modelBuilder.Entity<InstructorSiteMember>(entity =>
        {
            entity.HasIndex(e => new { e.InstructorSiteMemberId, e.InstructorSiteId }, "UQ_InstructorSiteMembers_Member_Site").IsUnique();

            entity.HasIndex(e => new { e.InstructorSiteId, e.UserId, e.RoleId }, "UQ_InstructorSiteMembers_Site_User_Role").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.InstructorSite).WithMany(p => p.InstructorSiteMembers)
                .HasForeignKey(d => d.InstructorSiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InstructorSiteMembers_InstructorSites");

            entity.HasOne(d => d.Role).WithMany(p => p.InstructorSiteMembers)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InstructorSiteMembers_Roles");

            entity.HasOne(d => d.User).WithMany(p => p.InstructorSiteMembers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InstructorSiteMembers_Users");
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasIndex(e => new { e.SectionId, e.SortOrder }, "CK_Lessons_SortOrder_SectionId").IsUnique();

            entity.Property(e => e.Title).HasMaxLength(150);

            entity.HasOne(d => d.Section).WithMany(p => p.Lessons)
                .HasForeignKey(d => d.SectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Lessons_Sections");
        });

        modelBuilder.Entity<LessonContent>(entity =>
        {
            entity.HasIndex(e => new { e.LessonId, e.SortOrder }, "UQ_LessonContents_LessonId_SortOrder").IsUnique();

            entity.Property(e => e.ContentType).HasMaxLength(20);
            entity.Property(e => e.FileUrl).HasMaxLength(2048);

            entity.HasOne(d => d.Lesson).WithMany(p => p.LessonContents)
                .HasForeignKey(d => d.LessonId)
                .HasConstraintName("FK_LessonContents_Lessons");
        });

        modelBuilder.Entity<LessonProgress>(entity =>
        {
            entity.HasKey(e => new { e.StudentId, e.LessonId });

            entity.ToTable("LessonProgress");

            entity.Property(e => e.CompletedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Lesson).WithMany(p => p.LessonProgresses)
                .HasForeignKey(d => d.LessonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LessonProgress");

            entity.HasOne(d => d.Student).WithMany(p => p.LessonProgresses)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LessonProgress_Students");
        });

        modelBuilder.Entity<PlatformPurchase>(entity =>
        {
            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PurchaseDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.InstructorSite).WithMany(p => p.PlatformPurchases)
                .HasForeignKey(d => d.InstructorSiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlatformPurchases_InstructorSites");

            entity.HasOne(d => d.User).WithMany(p => p.PlatformPurchases)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlatformPurchases_Users");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_Roles_Name").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.RoleScope)
                .HasMaxLength(10)
                .HasDefaultValue("Global");
        });

        modelBuilder.Entity<Section>(entity =>
        {
            entity.HasIndex(e => new { e.CourseId, e.SortOrder }, "CK_Sections_SortOrder_CourseId").IsUnique();

            entity.Property(e => e.Title).HasMaxLength(150);

            entity.HasOne(d => d.Course).WithMany(p => p.Sections)
                .HasForeignKey(d => d.CourseId)
                .HasConstraintName("FK_Sections_Courses");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasIndex(e => e.UserId, "UQ_Students_UserId").IsUnique();
        });

        modelBuilder.Entity<StudentProfile>(entity =>
        {
            entity.HasKey(e => e.StudentId);

            entity.Property(e => e.StudentId).ValueGeneratedNever();
            entity.Property(e => e.Country).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(30);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<UserLoginCode>(entity =>
        {
            entity.HasKey(e => e.LoginCodeId);

            entity.Property(e => e.CodeHash).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Purpose).HasDefaultValue(2);

            entity.HasOne(d => d.User).WithMany(p => p.UserLoginCodes)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserLoginCodes_Users");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.RoleId });

            entity.Property(e => e.AssignedAt).HasDefaultValueSql("(sysdatetime())");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
