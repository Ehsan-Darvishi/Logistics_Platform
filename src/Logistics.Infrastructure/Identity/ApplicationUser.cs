using Microsoft.AspNetCore.Identity;

namespace Logistics.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid? CustomerId { get; set; }
    public Guid? CourierId { get; set; }
}
