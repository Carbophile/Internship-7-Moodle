using Application.Common.Interfaces;
using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Entities.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IApplicationDbContext _context;

    public AuthService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<UserDto>> LoginAsync(string email, string password)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null || user.Password != password)
        {
            return Result<UserDto>.Failure("Invalid email or password.");
        }

        string role = user switch
        {
            Student => "Student",
            Professor => "Professor",
            Admin => "Admin",
            _ => "Unknown"
        };

        return Result<UserDto>.Success(new UserDto(user.Id, user.FirstName, user.LastName, user.Email, role));
    }

    public async Task<Result<UserDto>> RegisterAsync(string firstName, string lastName, string email, string password)
    {
        if (await _context.Users.AnyAsync(u => u.Email == email))
        {
            return Result<UserDto>.Failure("Email is already in use.");
        }

        try
        {
            var student = new Student(firstName, lastName, email, password);
            _context.Students.Add(student);
            await _context.SaveChangesAsync(CancellationToken.None);

            return Result<UserDto>.Success(new UserDto(student.Id, student.FirstName, student.LastName, student.Email, "Student"));
        }
        catch (Exception ex)
        {
             // Domain validation exceptions might occur here if not handled by Presentation
             return Result<UserDto>.Failure(ex.Message);
        }
    }
}