using Baguette.Domain.SeedWork;
using Sequor.Libs.Domain.SeedWork;

namespace Baguette.Domain.Entities;
public class AuditLog : Entity<Guid>, IAggregateRoot
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Action { get; set; } = string.Empty;     // مثال: "CreateOrder"
    public string UserId { get; set; } = string.Empty;     // از JWT
    public string Role { get; set; } = string.Empty;       // Admin یا Customer
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string Details { get; set; } = string.Empty;    // اطلاعات اضافی
}
