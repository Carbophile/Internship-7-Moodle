using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.HasOne(c => c.Professor)
            .WithMany(p => p.TeachingCourses)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Students)
            .WithMany(s => s.EnrolledCourses)
            .UsingEntity(j => j.ToTable("CourseStudents").HasData(
                new { StudentsId = SeedIds.Student1Id, EnrolledCoursesId = SeedIds.Course1Id },
                new { StudentsId = SeedIds.Student2Id, EnrolledCoursesId = SeedIds.Course1Id },
                new { StudentsId = SeedIds.Student3Id, EnrolledCoursesId = SeedIds.Course2Id }
            ));

        builder.HasData(new
            {
                Id = SeedIds.Course1Id,
                Title = "Introduction to Programming",
                Description = "Basic concepts of C#",
                ProfessorId = SeedIds.Professor1Id,
                CreatedOn = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc),
                LastModified = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = SeedIds.Course2Id,
                Title = "Database Systems",
                Description = "PostgreSQL and EF Core",
                ProfessorId = SeedIds.Professor2Id,
                CreatedOn = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc),
                LastModified = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
            });
    }
}