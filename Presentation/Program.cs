using Application;
using Infrastructure;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Presentation.Core;
using Presentation.Views;

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.ClearProviders();

builder.Configuration
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddSingleton<Session>();
builder.Services.AddTransient<AuthView>();
builder.Services.AddTransient<StudentView>();
builder.Services.AddTransient<ProfessorView>();
builder.Services.AddTransient<AdminView>();
builder.Services.AddTransient<ChatView>();

using IHost host = builder.Build();

using (var scope = host.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try 
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred seeding the DB: {ex.Message}");
    }
}

var session = host.Services.GetRequiredService<Session>();
var authView = host.Services.GetRequiredService<AuthView>();

while (true)
{
    if (!session.IsLoggedIn)
    {
        await authView.ShowAsync();
    }

    if (session.IsLoggedIn)
    {
        switch (session.CurrentUser!.Role)
        {
            case "Student":
                await host.Services.GetRequiredService<StudentView>().ShowDashboardAsync();
                break;
            case "Professor":
                await host.Services.GetRequiredService<ProfessorView>().ShowDashboardAsync();
                break;
            case "Admin":
                await host.Services.GetRequiredService<AdminView>().ShowDashboardAsync();
                break;
            default:
                Console.WriteLine("Unknown role.");
                session.Logout();
                break;
        }
    }
}