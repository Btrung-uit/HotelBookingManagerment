using HotelBookingManagement.Business;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Models;

namespace HotelBookingManagement.Tests;

[CollectionDefinition("Authorization session", DisableParallelization = true)]
public sealed class AuthorizationSessionCollection { }

internal sealed class FakeUserRepository : IUserRepository
{
    private readonly Dictionary<int, User> _users = new();
    private int _getByIdCalls;
    public Action<int, User>? BeforeGetById { get; set; }

    public User Add(int id, string role = "Manager", bool active = true)
    {
        var user = new User
        {
            UserId = id,
            Username = $"staff{id}",
            PasswordHash = new AuthService(this).HashPassword("test-password"),
            FullName = $"Staff {id}",
            Role = role,
            IsActive = active
        };
        _users[id] = user;
        return user;
    }

    public User? GetByUsername(string username)
    {
        var user = _users.Values.FirstOrDefault(candidate => string.Equals(candidate.Username, username, StringComparison.OrdinalIgnoreCase));
        return user is null ? null : Copy(user);
    }

    public User? GetById(int userId)
    {
        int call = ++_getByIdCalls;
        if (!_users.TryGetValue(userId, out var user)) return null;
        BeforeGetById?.Invoke(call, user);
        return Copy(user);
    }

    public void Remove(int userId) => _users.Remove(userId);
    public void SetRole(int userId, string role) => _users[userId].Role = role;
    public void SetActive(int userId, bool active) => _users[userId].IsActive = active;
    private static User Copy(User user) => new()
    {
        UserId = user.UserId,
        Username = user.Username,
        PasswordHash = user.PasswordHash,
        FullName = user.FullName,
        Role = user.Role,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt
    };
}

internal static class AuthorizationTestSession
{
    public static FakeUserRepository Login(string role = "Manager", bool active = true, int userId = 1)
    {
        UserSession.Logout();
        var users = new FakeUserRepository();
        users.Add(userId, role, active);
        Assert.True(new AuthService(users).Login($"staff{userId}", "test-password", out var error), error);
        return users;
    }
}
