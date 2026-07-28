using Microsoft.AspNetCore.Identity;
using Stokvel.Infrastructure.Identity;

namespace Stokvel.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        if (!await roleManager.RoleExistsAsync("Owner")) await roleManager.CreateAsync(new IdentityRole("Owner"));

        await CreateOwner(userManager, "owner1@stokvel.local", "Owner One");
        await CreateOwner(userManager, "owner2@stokvel.local", "Owner Two");
    }

    private static async Task CreateOwner(UserManager<ApplicationUser> userManager, string email, string fullName)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser { UserName = email, Email = email, FullName = fullName, EmailConfirmed = true };
            await userManager.CreateAsync(user, "Pass123!");
            await userManager.AddToRoleAsync(user, "Owner");
        }
    }
}
