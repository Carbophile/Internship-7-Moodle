using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.HasData(new
        {
            Id = SeedIds.Message1Id,
            Content = "Hello Professor, I have a question.",
            SenderId = SeedIds.Student1Id,
            ReceiverId = SeedIds.Professor1Id,
            CreatedOn = DateTime.UtcNow,
            LastModified = DateTime.UtcNow
        });
    }
}
