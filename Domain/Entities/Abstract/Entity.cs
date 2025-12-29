namespace Domain.Entities.Abstract;

public abstract class Entity
{
    public Guid Id { get; private init; }
    public DateTime CreatedOn { get; private init; }
    public DateTime LastModified { get; private set; }

    protected Entity()
    {
        Id = Guid.NewGuid();
        CreatedOn = DateTime.UtcNow;
        LastModified = CreatedOn;
    }

    protected void UpdateLastModified() => LastModified = DateTime.UtcNow;
}