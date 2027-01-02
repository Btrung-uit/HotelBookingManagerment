using HotelBookingManagement.Business;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Business.Services;
using HotelBookingManagement.Models;
using System.Security.Cryptography;

namespace HotelBookingManagement.Tests;

[CollectionDefinition("Authorization session", DisableParallelization = true)]
public sealed class AuthorizationSessionCollection { }

internal sealed class FakeUserRepository : IUserRepository
{
    private readonly Dictionary<int, User> _users = new();
    // Test fixture only: avoid expensive production hash generation for every pre-existing CRUD test.
    private static readonly string FixtureHash = CreateFixtureHash();
    private int _getByIdCalls;
    public Action<int, User>? BeforeGetById { get; set; }

    public User Add(int id, string role = "Manager", bool active = true)
    {
        var user = new User
        {
            UserId = id,
            Username = $"staff{id}",
            PasswordHash = FixtureHash,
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
    public void Replace(User user) => _users[user.UserId] = user;
    public IReadOnlyList<User> All() => _users.Values.Select(Copy).ToArray();
    private static User Copy(User user) => new()
    {
        UserId = user.UserId,
        Username = user.Username,
        PasswordHash = user.PasswordHash,
        FullName = user.FullName,
        Role = user.Role,
        IsActive = user.IsActive,
        AuthVersion = user.AuthVersion,
        UpdatedAt = user.UpdatedAt,
        CreatedAt = user.CreatedAt
    };

    public bool TryUpgradePassword(int userId, string oldHash, string newHash)
    {
        if (!_users.TryGetValue(userId, out var user) || !user.IsActive || !string.Equals(user.PasswordHash, oldHash, StringComparison.Ordinal)) return false;
        user.PasswordHash = newHash;
        user.UpdatedAt = DateTime.Now;
        return true;
    }

    private static string CreateFixtureHash()
    {
        byte[] salt = new byte[16];
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2("test-password", salt, 10000, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2-sha256$10000${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public void SetHash(int userId, string hash) => _users[userId].PasswordHash = hash;
    public string GetHash(int userId) => _users[userId].PasswordHash;
    public void ResetReadCount() => _getByIdCalls = 0;
}

internal static class AuthorizationTestSession
{
    public static FakeUserRepository Login(string role = "Manager", bool active = true, int userId = 1)
    {
        UserSession.Logout();
        var users = new FakeUserRepository();
        users.Add(userId, role, active);
        Assert.True(new AuthService(users).Login($"staff{userId}", "test-password", out var error), error);
        users.ResetReadCount();
        return users;
    }
}
