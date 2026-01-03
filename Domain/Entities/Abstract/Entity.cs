namespace Domain.Entities.Abstract;

public abstract class Entity
{
    protected Entity()
    {
        Id = Guid.NewGuid();
        CreatedOn = DateTime.UtcNow;
        LastModified = CreatedOn;
    }

    public Guid Id { get; private init; }
    public DateTime CreatedOn { get; private set; }
    public DateTime LastModified { get; private set; }

    protected void UpdateLastModified()
    {
        LastModified = DateTime.UtcNow;
    }
}