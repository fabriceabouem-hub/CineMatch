using CineMatch.Core.Models;
using CineMatch.Data;
using Microsoft.EntityFrameworkCore;
namespace CineMatch.Api.Services;

public class AuthService
{
    private readonly AppDbContext _context;

    public AuthService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User> RegisterAsync(
        string username,
        string email,
        string passwordHash)
    {
        var existingUser = await _context.Users
    .FirstOrDefaultAsync(u => u.Email == email);

        if (existingUser != null)
        {
            throw new Exception("Email already exists");
        }

        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(passwordHash)
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return user;

    }
    public async Task<bool> LoginAsync( string email, string password)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return false;
        }

        if (string.IsNullOrEmpty(user.PasswordHash))
        {
            return false;
        }

        if (!user.PasswordHash.StartsWith("$2"))
        {
            return false;
        }

        return BCrypt.Net.BCrypt.Verify(
            password,
            user.PasswordHash);
    }
    public async Task<User?> GetUserAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync( u => u.Email == email);
    }
    public async Task<User?> UpdateProfileAsync(
    int userId,
    string username)
    {
        var user =
            await _context.Users
                .FindAsync(userId);

        if (user == null)
            return null;

        user.Username = username;

        await _context.SaveChangesAsync();

        return user;
    }
    public async Task<bool> DeleteAccountAsync(
    int userId)
    {
        var user =
            await _context.Users
                .FindAsync(userId);

        if (user == null)
            return false;

        _context.Users.Remove(user);

        await _context.SaveChangesAsync();

        return true;
    }
}
    

