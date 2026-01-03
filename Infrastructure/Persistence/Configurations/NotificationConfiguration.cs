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
            CreatedOn = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc),
            LastModified = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}
