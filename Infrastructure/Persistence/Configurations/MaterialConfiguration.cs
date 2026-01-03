using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class MaterialConfiguration : IEntityTypeConfiguration<Material>
{
    public void Configure(EntityTypeBuilder<Material> builder)
    {
        builder.HasData(new
            {
                Id = SeedIds.Material1Id,
                Name = "Intro Slides",
                Url = "https://moodle.com/intro.pdf",
                CourseId = SeedIds.Course1Id,
                CreatedOn = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc),
                LastModified = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = SeedIds.Material2Id,
                Name = "Setup Guide",
                Url = "https://moodle.com/setup.pdf",
                CourseId = SeedIds.Course1Id,
                CreatedOn = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc),
                LastModified = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
            });
    }
}