using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebDevProj.Api.Models;

namespace WebDevProj.Api.Data;

public static class DbInitializer
{
    public static async Task SeedAdminAsync(
        AppDbContext context,
        IPasswordHasher<User> hasher)
    {
        const string adminEmail = "admin@example.com";

        if (await context.Users.AnyAsync(u => u.Email == adminEmail))
        {
            return;
        }

        var admin = new User
        {
            Username = "admin",
            Email = adminEmail,
            Role = "Admin"
        };

        admin.PasswordHash = hasher.HashPassword(admin, "Admin12345!");

        context.Users.Add(admin);
        await context.SaveChangesAsync();
    }
}