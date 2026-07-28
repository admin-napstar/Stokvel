using Microsoft.AspNetCore.Identity;

namespace Stokvel.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}
