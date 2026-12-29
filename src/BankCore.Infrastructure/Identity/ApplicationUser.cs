using Microsoft.AspNetCore.Identity;

namespace BankCore.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public Guid? CustomerId { get; set; }
}