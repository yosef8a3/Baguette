using Baguette.Domain.Enums;

namespace Baguette.Domain.Entities;

public class Order
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public string CustomerId { get; private set; }
    public List<Product> Products { get; private set; } = new();
    public int Number { get; set; } 
    public decimal TotalPrice => Products.Sum(p => p.Price * Number);
    public PaymentStatus PaymentStatus { get; private set; } = PaymentStatus.Pending;
    public OrderStatus OrderStatus { get; private set; } = OrderStatus.Created;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public Order(string customerId)
    {
        CustomerId = customerId;
    }

    public void MarkAsPaid() => PaymentStatus = PaymentStatus.Paid;
    public void Cancel() => OrderStatus = OrderStatus.Canceled;
}
