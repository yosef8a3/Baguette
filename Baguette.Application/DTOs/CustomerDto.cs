namespace Baguette.Application.DTOs;

public record CustomerDto(
    string Name,
    string PhoneNumber,
    DateTime DueDate,
    decimal Limit,   // ✅ تغییر نام
    decimal Used     // ✅ تغییر نام
);
