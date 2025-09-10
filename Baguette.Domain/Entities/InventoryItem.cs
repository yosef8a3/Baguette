using Baguette.Domain.SeedWork;
using MongoDB.Bson.Serialization.Attributes;
using Sequor.Libs.Domain.SeedWork;

namespace Baguette.Domain.Entities;

public interface IInventoryItem : IEntity<Guid>
{
    string MaterialName { get; }
    double Quantity { get; }
    string Unit { get; }
    double MinThreshold { get; }
}

[BsonIgnoreExtraElements]
public class InventoryItem : Entity<Guid>, IAggregateRoot, IInventoryItem
{
    public string MaterialName { get; private set; }
    public double Quantity { get; private set; }
    public string Unit { get; private set; }
    public double MinThreshold { get; private set; }

    protected InventoryItem() { } // برای MongoDB لازم میشه

    public InventoryItem(string materialName, double quantity, string unit, double minThreshold)
    {
        Id = Guid.NewGuid();   // مثل Personnel
        MaterialName = materialName;
        Quantity = quantity;
        Unit = unit;
        MinThreshold = minThreshold;
    }

    public void Add(double amount) => Quantity += amount;
    public void Subtract(double amount) => Quantity -= amount;
    public bool IsBelowThreshold() => Quantity < MinThreshold;
}
