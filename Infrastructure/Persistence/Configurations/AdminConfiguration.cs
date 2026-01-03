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
            Password = "password",
            CreatedOn = DateTime.UtcNow,
            LastModified = DateTime.UtcNow
        });
    }
}
