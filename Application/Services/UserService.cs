using Application.Common.Interfaces;
using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Entities.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class UserService : IUserService
{
    private readonly IApplicationDbContext _context;

    public UserService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<UserDto>>> GetAllUsersAsync()
    {
        var users = await _context.Users.ToListAsync();
        var dtos = users.Select(u =>
        {
            string role = u switch
            {
                Student => "Student",
                Professor => "Professor",
                Admin => "Admin",
                _ => "Unknown"
            };
            return new UserDto(u.Id, u.FirstName, u.LastName, u.Email, role);
        }).ToList();

        return Result<List<UserDto>>.Success(dtos);
    }

    public async Task<Result> DeleteUserAsync(Guid userId)
    {
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return Result.Failure("User not found.");

            var messages = await _context.Messages
                .Where(m => m.Sender.Id == userId || m.Receiver.Id == userId)
                .ToListAsync();
            
            _context.Messages.RemoveRange(messages);

            _context.Users.Remove(user);
            await _context.SaveChangesAsync(CancellationToken.None);

            return Result.Success();
        }
        catch (DbUpdateException)
        {
            return Result.Failure("Cannot delete user because they are still assigned to courses or have other active dependencies.");
        }
    }

    public async Task<Result> UpdateUserEmailAsync(Guid userId, string newEmail)
    {
        if (await _context.Users.AnyAsync(u => u.Email == newEmail && u.Id != userId))
        {
            return Result.Failure("Email already in use.");
        }

        var user = await _context.Users.FindAsync(userId);
        if (user == null) return Result.Failure("User not found.");

        try
        {
            user.Email = newEmail;
            await _context.SaveChangesAsync(CancellationToken.None);
            return Result.Success();
        }
        catch (Exception)
        {
            return Result.Failure("An error occurred while updating the email address.");
        }
    }

    public async Task<Result> ChangeUserRoleAsync(Guid userId)
    {
        try
        {
            var user = await _context.Users
                .Include(u => u.SentMessages)
                .Include(u => u.ReceivedMessages)
                .FirstOrDefaultAsync(u => u.Id == userId);
                
            if (user == null) return Result.Failure("User not found.");
            if (user is Admin) return Result.Failure("Cannot change role of Admin.");

            User newUser;
            if (user is Student)
            {
                newUser = new Professor(user.FirstName, user.LastName, user.Email, user.Password);
            }
            else if (user is Professor)
            {
                newUser = new Student(user.FirstName, user.LastName, user.Email, user.Password);
            }
            else
            {
                return Result.Failure("Unknown role.");
            }
            
            _context.Users.Add(newUser);

            foreach (var msg in user.SentMessages.ToList()) msg.Sender = newUser;
            foreach (var msg in user.ReceivedMessages.ToList()) msg.Receiver = newUser;
            
            _context.Users.Remove(user);

            await _context.SaveChangesAsync(CancellationToken.None);
            
            return Result.Success();
        }
        catch (DbUpdateException)
        {
            return Result.Failure("Cannot change user role because they are currently assigned to courses as a professor. Please reassign the courses first.");
        }
        catch (Exception)
        {
            return Result.Failure("An unexpected error occurred while changing the user role.");
        }
    }
}