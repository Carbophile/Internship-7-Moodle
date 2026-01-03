using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class AdminConfiguration : IEntityTypeConfiguration<Admin>
{
    public void Configure(EntityTypeBuilder<Admin> builder)
    {
        builder.HasData(new
        {
            Id = SeedIds.AdminId,
            FirstName = "Admin",
            LastName = "System",
            Email = "admin@moodle.com",
            Password = "Password123",
            CreatedOn = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc),
            LastModified = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}
