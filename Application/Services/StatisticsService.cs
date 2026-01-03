using Application.Common.Interfaces;
using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class StatisticsService : IStatisticsService
{
    private readonly IApplicationDbContext _context;

    public StatisticsService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<StatisticsDto>> GetDailyStatisticsAsync()
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);
        return await GetStatisticsInternal(today, tomorrow);
    }

    public async Task<Result<StatisticsDto>> GetMonthlyStatisticsAsync()
    {
        var today = DateTime.UtcNow.Date;
        var startOfMonth = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var startOfNextMonth = startOfMonth.AddMonths(1);
        return await GetStatisticsInternal(startOfMonth, startOfNextMonth);
    }

    public async Task<Result<StatisticsDto>> GetTotalStatisticsAsync()
    {
        return await GetStatisticsInternal(DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc), DateTime.SpecifyKind(DateTime.MaxValue, DateTimeKind.Utc));
    }

    private async Task<Result<StatisticsDto>> GetStatisticsInternal(DateTime from, DateTime to)
    {
        
        var users = await _context.Users
            .Where(u => u.CreatedOn >= from && u.CreatedOn < to)
            .ToListAsync();

        var usersByRole = new Dictionary<string, int>
        {
            { "Student", users.Count(u => u is Student) },
            { "Professor", users.Count(u => u is Professor) },
            { "Admin", users.Count(u => u is Admin) }
        };

        
        var totalCourses = await _context.Courses
            .CountAsync(c => c.CreatedOn >= from && c.CreatedOn < to);

        
        
        
        
        
        var topCourses = await _context.Courses
            .Include(c => c.Students)
            .OrderByDescending(c => c.Students.Count)
            .Take(3)
            .Select(c => new CourseStatDto(c.Title, c.Students.Count))
            .ToListAsync();

        
        var topUsers = await _context.Messages
            .Where(m => m.CreatedOn >= from && m.CreatedOn < to)
            .GroupBy(m => m.Sender)
            .Select(g => new { User = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(3)
            .Select(x => new UserStatDto($"{x.User.FirstName} {x.User.LastName}", x.Count))
            .ToListAsync();

        return Result<StatisticsDto>.Success(new StatisticsDto(
            usersByRole,
            totalCourses,
            topCourses,
            topUsers
        ));
    }
}