using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ProfessorConfiguration : IEntityTypeConfiguration<Professor>
{
    public void Configure(EntityTypeBuilder<Professor> builder)
    {
        builder.HasData(new
            {
                Id = SeedIds.Professor1Id,
                FirstName = "Ivan",
                LastName = "Horvat",
                Email = "ivan.horvat@moodle.com",
                Password = "Password123",
                CreatedOn = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc),
                LastModified = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = SeedIds.Professor2Id,
                FirstName = "Marija",
                LastName = "Kovač",
                Email = "marija.kovac@moodle.com",
                Password = "Password123",
                CreatedOn = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc),
                LastModified = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
            });
    }
}