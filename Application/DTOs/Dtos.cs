namespace Application.DTOs;

public record UserDto(Guid Id, string FirstName, string LastName, string Email, string Role);

public record CourseDto(Guid Id, string Title, string Description, string ProfessorName);

public record NotificationDto(Guid Id, string Title, string Text, DateTime CreatedAt, string ProfessorName);

public record MaterialDto(Guid Id, string Name, string Url, DateTime CreatedAt);

public record MessageDto(Guid Id, string Content, string SenderName, Guid SenderId, DateTime CreatedAt);

public record ConversationDto(Guid UserId, string UserName, DateTime LastMessageAt);

public record CourseDetailsDto(
    Guid Id, 
    string Title, 
    string Description, 
    List<NotificationDto> Notifications, 
    List<MaterialDto> Materials,
    List<UserDto> Students
);

public record StatisticsDto(
    Dictionary<string, int> UsersByRole,
    int TotalCourses,
    List<CourseStatDto> TopCourses,
    List<UserStatDto> TopUsers
);

public record CourseStatDto(string Title, int StudentCount);
public record UserStatDto(string Name, int MessageCount);