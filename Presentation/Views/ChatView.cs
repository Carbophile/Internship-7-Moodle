using Application.DTOs;
using Application.Interfaces;
using Presentation.Core;

namespace Presentation.Views;

public class ChatView
{
    private readonly IChatService _chatService;
    private readonly Session _session;

    public ChatView(IChatService chatService, Session session)
    {
        _chatService = chatService;
        _session = session;
    }

    public async Task ShowMenuAsync()
    {
        while (true)
        {
            var options = new List<string> { "New Message", "My Conversations", "Back" };
            int choice = MenuHandler.ShowMenu("Private Chat", options);

            switch (choice)
            {
                case 0:
                    await NewMessageAsync();
                    break;
                case 1:
                    await ShowConversationsAsync();
                    break;
                case 2:
                case -1:
                    return;
            }
        }
    }

    private async Task NewMessageAsync()
    {
        var usersResult = await _chatService.GetAvailableUsersForChatAsync(_session.CurrentUser!.Id);
        if (!usersResult.Succeeded)
        {
            Console.WriteLine($"Error: {string.Join(", ", usersResult.Errors)}");
            Console.ReadKey();
            return;
        }

        var users = usersResult.Data!;
        if (!users.Any())
        {
            Console.WriteLine("No users available.");
            Console.ReadKey();
            return;
        }

        var userOptions = users.Select(u => $"{u.FirstName} {u.LastName} ({u.Role})").ToList();
        userOptions.Add("Back");

        int choice = MenuHandler.ShowMenu("Select User", userOptions);
        if (choice == -1 || choice == userOptions.Count - 1) return;

        await ShowChatScreenAsync(users[choice]);
    }

    private async Task ShowConversationsAsync()
    {
        var conversationsResult = await _chatService.GetConversationsAsync(_session.CurrentUser!.Id);
        if (!conversationsResult.Succeeded)
        {
            Console.WriteLine($"Error: {string.Join(", ", conversationsResult.Errors)}");
            Console.ReadKey();
            return;
        }

        var conversations = conversationsResult.Data!;
        if (!conversations.Any())
        {
            Console.WriteLine("No conversations started.");
            Console.ReadKey();
            return;
        }

        var options = conversations.Select(c => $"{c.UserName} (Last: {c.LastMessageAt})").ToList();
        options.Add("Back");

        int choice = MenuHandler.ShowMenu("My Conversations", options);
        if (choice == -1 || choice == options.Count - 1) return;

        var selectedConv = conversations[choice];
        
        var targetUser = new UserDto(selectedConv.UserId, selectedConv.UserName, "", "", ""); 
        await ShowChatScreenAsync(targetUser);
    }

    private async Task ShowChatScreenAsync(UserDto targetUser)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Chat with {targetUser.FirstName} {targetUser.LastName}");
            Console.WriteLine(new string('-', 30));

            var messagesResult = await _chatService.GetMessagesAsync(_session.CurrentUser!.Id, targetUser.Id);
            if (messagesResult.Succeeded)
            {
                foreach (var msg in messagesResult.Data!)
                {
                    Console.WriteLine($"[{msg.CreatedAt:HH:mm}] {msg.SenderName}: {msg.Content}");
                }
            }

            Console.WriteLine(new string('-', 30));
            Console.WriteLine("Type message (or /exit to return):");
            Console.Write("> ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input)) continue;
            if (input == "/exit") return;

            await _chatService.SendMessageAsync(_session.CurrentUser!.Id, targetUser.Id, input);
        }
    }
}