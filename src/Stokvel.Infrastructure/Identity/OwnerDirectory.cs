using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Stokvel.Application.Abstractions;

namespace Stokvel.Infrastructure.Identity;

public class OwnerDirectory : IOwnerDirectory
{
    private readonly UserManager<ApplicationUser> _userManager;

    public OwnerDirectory(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IReadOnlyList<OwnerUser>> GetAllOwnersAsync(CancellationToken cancellationToken = default)
    {
        var users = await _userManager.GetUsersInRoleAsync("Owner");
        return users.Select(u => new OwnerUser(u.Id, string.IsNullOrWhiteSpace(u.FullName) ? u.UserName ?? u.Email ?? u.Id : u.FullName)).ToList();
    }
}
