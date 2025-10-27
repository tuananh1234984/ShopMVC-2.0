using Microsoft.AspNetCore.Identity;

namespace Web_Store.Data.Models;

public class AppUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}
