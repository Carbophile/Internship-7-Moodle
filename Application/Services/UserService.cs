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
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return Result.Failure("User not found.");

        
        var messages = await _context.Messages
            .Where(m => m.Sender.Id == userId || m.Receiver.Id == userId)
            .ToListAsync();
        
        _context.Messages.RemoveRange(messages);

        
        
        
        if (user is Student student)
        {
            
        }
        
        _context.Users.Remove(user);
        await _context.SaveChangesAsync(CancellationToken.None);

        return Result.Success();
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
        catch (Exception ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> ChangeUserRoleAsync(Guid userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return Result.Failure("User not found.");
        
        if (user is Admin) return Result.Failure("Cannot change role of Admin.");

        
        
        
        
        User newUser;
        if (user is Student)
        {
            newUser = new Professor(user.FirstName, user.LastName, "temp_" + Guid.NewGuid() + user.Email, user.Password);
        }
        else if (user is Professor)
        {
            newUser = new Student(user.FirstName, user.LastName, "temp_" + Guid.NewGuid() + user.Email, user.Password);
        }
        else
        {
            return Result.Failure("Unknown role.");
        }
        
        
        _context.Users.Add(newUser);
        await _context.SaveChangesAsync(CancellationToken.None);

        
        var sentMessages = await _context.Messages.Where(m => m.Sender.Id == user.Id).ToListAsync();
        foreach (var msg in sentMessages) msg.Sender = newUser;
        
        var receivedMessages = await _context.Messages.Where(m => m.Receiver.Id == user.Id).ToListAsync();
        foreach (var msg in receivedMessages) msg.Receiver = newUser;
        
        
        _context.Users.Remove(user);
        
        
        newUser.Email = user.Email;

        await _context.SaveChangesAsync(CancellationToken.None);
        
        return Result.Success();
    }
}