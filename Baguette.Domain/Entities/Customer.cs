using Baguette.Domain.SeedWork;
using Baguette.Domain.ValueObjects;
using Sequor.Libs.Domain.SeedWork;

namespace Baguette.Domain.Entities;

public interface ICustomer : IEntity<Guid>
{
    public string Name { get; }
    public string PhoneNumber { get; }
    public PaymentTerms PaymentTerms { get;  }
    public CustomerCredit Credit { get; }
}
public class Customer : Entity<Guid>, IAggregateRoot , ICustomer
{
    public string Name { get; private set; }
    public string PhoneNumber { get; private set; }
    public PaymentTerms PaymentTerms { get; private set; }
    public CustomerCredit Credit { get; private set; }
    public List<Order> Orders { get; private set; } = new();
    protected Customer() { }
    public Customer(string name, string phoneNumber, PaymentTerms paymentTerms, CustomerCredit credit)
    {
        Id = Guid.NewGuid();
        Name = name;
        PhoneNumber = phoneNumber;
        PaymentTerms = paymentTerms;
        Credit = credit;
    }
}
