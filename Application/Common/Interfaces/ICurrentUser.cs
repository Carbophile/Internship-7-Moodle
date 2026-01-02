namespace Application.Common.Interfaces;

public interface ICurrentUser
{
    Guid Id { get; }
    string Role { get; }
    bool IsAuthenticated { get; }
}