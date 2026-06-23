using Logistics.Domain.Common;

namespace Logistics.Domain.Entities;

public class Customer : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public Guid? UserId { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
