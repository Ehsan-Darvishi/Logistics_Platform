using Logistics.Domain.Common;
using Logistics.Domain.Enums;

namespace Logistics.Domain.Entities;

public class Courier : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public CourierStatus Status { get; set; } = CourierStatus.Offline;
    public Guid? UserId { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
