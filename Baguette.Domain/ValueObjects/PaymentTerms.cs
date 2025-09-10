namespace Baguette.Domain.ValueObjects;

public record PaymentTerms(DateTime DueDate, int GraceDays = 0);
