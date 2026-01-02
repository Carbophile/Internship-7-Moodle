using Application.Common.Models;
using Application.DTOs;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<Result<UserDto>> LoginAsync(string email, string password);
    Task<Result<UserDto>> RegisterAsync(string firstName, string lastName, string email, string password);
}

public interface ICourseService
{
    Task<Result<List<CourseDto>>> GetEnrolledCoursesAsync(Guid studentId);
    Task<Result<List<CourseDto>>> GetTeachingCoursesAsync(Guid professorId);
    Task<Result<CourseDetailsDto>> GetCourseDetailsAsync(Guid courseId);
    Task<Result> AddStudentToCourseAsync(Guid courseId, Guid studentId);
    Task<Result> CreateNotificationAsync(Guid courseId, string title, string text, Guid professorId);
    Task<Result> CreateMaterialAsync(Guid courseId, string name, string url, Guid professorId);
}

public interface IChatService
{
    Task<Result<List<ConversationDto>>> GetConversationsAsync(Guid userId);
    Task<Result<List<MessageDto>>> GetMessagesAsync(Guid userId, Guid otherUserId);
    Task<Result> SendMessageAsync(Guid senderId, Guid receiverId, string content);
    Task<Result<List<UserDto>>> GetAvailableUsersForChatAsync(Guid userId);
}

public interface IUserService
{
    Task<Result<List<UserDto>>> GetAllUsersAsync();
    Task<Result> DeleteUserAsync(Guid userId);
    Task<Result> UpdateUserEmailAsync(Guid userId, string newEmail);
    Task<Result> ChangeUserRoleAsync(Guid userId);
}

public interface IStatisticsService
{
    Task<Result<StatisticsDto>> GetDailyStatisticsAsync();
    Task<Result<StatisticsDto>> GetMonthlyStatisticsAsync();
    Task<Result<StatisticsDto>> GetTotalStatisticsAsync();
}