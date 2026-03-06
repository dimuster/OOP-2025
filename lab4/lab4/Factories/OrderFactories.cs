using System;

namespace lab4.Delivery;

public abstract class OrderFactory
{
    public Order CreateOrder(Customer customer, params OrderItem[] items)
    {
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(items);
        if (items.Length == 0) throw new ArgumentException("Order must contain at least one item.", nameof(items));

        var order = new Order(customer, items);
        order.SetDeliveryOption(CreateDeliveryOption());
        order.SetPricingStrategy(CreatePricingStrategy());
        return order;
    }

    protected abstract IDeliveryOption CreateDeliveryOption();
    protected abstract IPricingStrategy CreatePricingStrategy();
}

public sealed class StandardOrderFactory : OrderFactory
{
    protected override IDeliveryOption CreateDeliveryOption() => new StandardDelivery();
    protected override IPricingStrategy CreatePricingStrategy() => new StandardPricingStrategy();
}

public sealed class FastDeliveryOrderFactory : OrderFactory
{
    protected override IDeliveryOption CreateDeliveryOption() =>
        new FastDeliveryDecorator(new StandardDelivery());

    protected override IPricingStrategy CreatePricingStrategy() => new StandardPricingStrategy();
}

public sealed class VipOrderFactory : OrderFactory
{
    protected override IDeliveryOption CreateDeliveryOption() => new StandardDelivery();
    protected override IPricingStrategy CreatePricingStrategy() => new VipPricingStrategy();
}

