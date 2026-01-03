using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.HasData(new
        {
            Id = SeedIds.Notification1Id,
            Title = "Welcome!",
            Text = "Welcome to the course.",
            CourseId = SeedIds.Course1Id,
            CreatedOn = DateTime.UtcNow,
            LastModified = DateTime.UtcNow
        });
    }
}
