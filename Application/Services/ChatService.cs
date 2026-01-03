using Application.Common.Interfaces;
using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Entities.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class ChatService : IChatService
{
    private readonly IApplicationDbContext _context;

    public ChatService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<ConversationDto>>> GetConversationsAsync(Guid userId)
    {
        
        var messages = await _context.Messages
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .Where(m => m.Sender.Id == userId || m.Receiver.Id == userId)
            .ToListAsync();

        
        var conversations = messages
            .GroupBy(m => m.Sender.Id == userId ? m.Receiver : m.Sender)
            .Select(g => new ConversationDto(
                g.Key.Id,
                $"{g.Key.FirstName} {g.Key.LastName}",
                g.Max(m => m.CreatedOn)
            ))
            .OrderByDescending(c => c.LastMessageAt)
            .ToList();

        return Result<List<ConversationDto>>.Success(conversations);
    }

    public async Task<Result<List<MessageDto>>> GetMessagesAsync(Guid userId, Guid otherUserId)
    {
        var messages = await _context.Messages
            .Include(m => m.Sender)
            .Where(m => (m.Sender.Id == userId && m.Receiver.Id == otherUserId) ||
                        (m.Sender.Id == otherUserId && m.Receiver.Id == userId))
            .OrderBy(m => m.CreatedOn)
            .Select(m => new MessageDto(
                m.Id,
                m.Content,
                $"{m.Sender.FirstName} {m.Sender.LastName}",
                m.Sender.Id,
                m.CreatedOn
            ))
            .ToListAsync();

        return Result<List<MessageDto>>.Success(messages);
    }

    public async Task<Result> SendMessageAsync(Guid senderId, Guid receiverId, string content)
    {
        var sender = await _context.Users.FindAsync(senderId);
        var receiver = await _context.Users.FindAsync(receiverId);

        if (sender == null || receiver == null)
            return Result.Failure("User not found.");

        try
        {
            var message = new Message(content, sender, receiver);
            _context.Messages.Add(message);
            await _context.SaveChangesAsync(CancellationToken.None);
            return Result.Success();
        }
        catch (Exception)
        {
            return Result.Failure("An error occurred while sending the message.");
        }
    }

    public async Task<Result<List<UserDto>>> GetAvailableUsersForChatAsync(Guid userId)
    {
        
        var chattedUserIds = await _context.Messages
            .Where(m => m.Sender.Id == userId || m.Receiver.Id == userId)
            .Select(m => m.Sender.Id == userId ? m.Receiver.Id : m.Sender.Id)
            .Distinct()
            .ToListAsync();

        
        var users = await _context.Users
            .Where(u => u.Id != userId && !chattedUserIds.Contains(u.Id))
            .Select(u => new UserDto(u.Id, u.FirstName, u.LastName, u.Email, "User")) 
            
            
            
            .ToListAsync();
            
        
        
        
        
        var availableUsers = await _context.Users
            .Where(u => u.Id != userId && !chattedUserIds.Contains(u.Id))
            .ToListAsync();

        var dtos = availableUsers.Select(u =>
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
}