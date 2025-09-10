using MediatR;
using Baguette.Application.DTOs;
using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using Baguette.Domain.Enums;
using Baguette.Domain.Exceptions;

namespace Baguette.Application.Commands.Orders;

public record CreateOrderCommand(string CustomerId, List<string> ProductIds, int Number) : IRequest<OrderDto>;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;
    private readonly IInventoryService _inventoryService;

    public CreateOrderCommandHandler(
        IOrderRepository orderRepository,
        ICustomerRepository customerRepository,
        IProductRepository productRepository,
        IInventoryService inventoryService)
    {
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _productRepository = productRepository;
        _inventoryService = inventoryService;
    }

    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // گرفتن مشتری
        var customer = await _customerRepository.GetByIdAsync(request.CustomerId);
        if (customer is null)
            throw new DomainException("Customer not found");

        // گرفتن محصولات
        var products = new List<Product>();
        foreach (var pid in request.ProductIds)
        {
            var product = await _productRepository.GetByIdAsync(pid);
            if (product is null)
                throw new DomainException($"Product {pid} not found");
            products.Add(product);
        }

        // کم کردن مواد اولیه بر اساس فرمول
        // foreach (var product in products)
        // {
        //     await _inventoryService.ConsumeForProductAsync(product);
        // }

        // ساخت سفارش
        var order = new Order(customer.Id);
        foreach (var product in products)
            order.Products.Add(product);
        order.Number = request.Number;
        await _orderRepository.CreateAsync(order);

        return new OrderDto(order.Id, order.CustomerId, order.TotalPrice,
            order.PaymentStatus.ToString(), order.OrderStatus.ToString(), order.CreatedAt, request.Number);
    }
}
