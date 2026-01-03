using Application.DTOs;

namespace Presentation.Core;

public class Session
{
    public UserDto? CurrentUser { get; private set; }

    public void Login(UserDto user)
    {
        CurrentUser = user;
    }

    public void Logout()
    {
        CurrentUser = null;
    }

    public bool IsLoggedIn => CurrentUser != null;
}
