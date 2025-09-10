namespace Baguette.Application.DTOs;

public record OrderDto(string Id, string CustomerId, decimal TotalPrice, string PaymentStatus, string OrderStatus, DateTime CreatedAt, int Number = 0);
