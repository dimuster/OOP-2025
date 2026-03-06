namespace lab4.Delivery;

public interface IPricingStrategy
{
    decimal CalculateTotal(Order order);
}

public sealed class StandardPricingStrategy : IPricingStrategy
{
    private decimal _taxRate;

    public StandardPricingStrategy(decimal taxRate = 0.10m)
    {
        if (taxRate < 0) throw new ArgumentOutOfRangeException(nameof(taxRate));
        _taxRate = taxRate;
    }

    public decimal CalculateTotal(Order order)
    {
        var itemsTotal = order.Items.Sum(i => i.TotalPrice);
        var deliveryFee = order.DeliveryOption.GetDeliveryFee(order);
        var tax = itemsTotal * _taxRate;
        return itemsTotal + tax + deliveryFee;
    }
}

public sealed class VipPricingStrategy : IPricingStrategy
{
    private decimal _taxRate;
    private decimal _discountRate;

    public VipPricingStrategy(decimal taxRate = 0.10m, decimal discountRate = 0.05m)
    {
        if (taxRate < 0) throw new ArgumentOutOfRangeException(nameof(taxRate));
        if (discountRate < 0) throw new ArgumentOutOfRangeException(nameof(discountRate));
        _taxRate = taxRate;
        _discountRate = discountRate;
    }

    public decimal CalculateTotal(Order order)
    {
        var itemsTotal = order.Items.Sum(i => i.TotalPrice);
        var deliveryFee = order.DeliveryOption.GetDeliveryFee(order);
        var tax = itemsTotal * _taxRate;
        var discount = itemsTotal * _discountRate;
        return (itemsTotal + tax + deliveryFee) - discount;
    }
}

