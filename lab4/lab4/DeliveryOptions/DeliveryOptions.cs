namespace lab4.Delivery;

public interface IDeliveryOption
{
    string Name { get; }
    decimal GetDeliveryFee(Order order);
}

public sealed class StandardDelivery : IDeliveryOption
{
    private decimal _fee;
    public string Name => "Стандартная доставка";

    public StandardDelivery(decimal fee = 5m)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(fee);
        _fee = fee;
    }

    public decimal GetDeliveryFee(Order order) => _fee;
}

public abstract class DeliveryOptionDecorator : IDeliveryOption
{
    private IDeliveryOption _inner;

    protected DeliveryOptionDecorator(IDeliveryOption inner)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    public virtual string Name => _inner.Name;

    public virtual decimal GetDeliveryFee(Order order) => _inner.GetDeliveryFee(order);
}

public sealed class FastDeliveryDecorator : DeliveryOptionDecorator
{
    private decimal _extraFee;

    public FastDeliveryDecorator(IDeliveryOption inner, decimal extraFee = 3m)
        : base(inner)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(extraFee);
        _extraFee = extraFee;
    }

    public override string Name => base.Name + " + Быстрая доставка";

    public override decimal GetDeliveryFee(Order order) => base.GetDeliveryFee(order) + _extraFee;
}

