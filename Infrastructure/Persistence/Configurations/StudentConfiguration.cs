using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasData(new
            {
                Id = SeedIds.Student1Id,
                FirstName = "Ana",
                LastName = "Anić",
                Email = "ana.anic@student.moodle.com",
                Password = "Password123",
                CreatedOn = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc),
                LastModified = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = SeedIds.Student2Id,
                FirstName = "Pero",
                LastName = "Perić",
                Email = "pero.peric@student.moodle.com",
                Password = "Password123",
                CreatedOn = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc),
                LastModified = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = SeedIds.Student3Id,
                FirstName = "Marko",
                LastName = "Markić",
                Email = "marko.markic@student.moodle.com",
                Password = "Password123",
                CreatedOn = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc),
                LastModified = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
            });
    }
}