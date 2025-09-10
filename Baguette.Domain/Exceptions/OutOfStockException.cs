namespace Baguette.Domain.Exceptions;

public class OutOfStockException : DomainException
{
    public OutOfStockException(string materialName, double requested, double available)
        : base($"Not enough stock for {materialName}. Requested {requested}, available {available}.")
    { }
}
