using Microsoft.AspNetCore.Identity;

namespace ESM.Data.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}