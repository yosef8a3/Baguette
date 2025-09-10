using Baguette.Domain.Enums;
using Baguette.Domain.SeedWork;
using Sequor.Libs.Domain.SeedWork;

namespace Baguette.Domain.Entities;
public class User : Entity<Guid>, IAggregateRoot
{
    public Guid Id { get; set; }
    public string UserName { get; set; } 
    public string Password { get; set; } 
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public UserRole Role { get; set; }      
}
