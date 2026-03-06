namespace lab4.Delivery;

public sealed class Order
{
    private List<OrderItem> _items = [];
    private List<IOrderObserver> _observers = [];

    public Guid Id { get; } = Guid.NewGuid();
    public Customer Customer { get; }
    public List<OrderItem> Items { get; }

    public IDeliveryOption DeliveryOption { get; private set; } = null!;
    public IPricingStrategy PricingStrategy { get; private set; } = null!;

    public IOrderState State { get; private set; }
    public string StatusName => State.Name;

    public Order(Customer customer, IEnumerable<OrderItem> items)
    {
        Customer = customer ?? throw new ArgumentNullException(nameof(customer));
        ArgumentNullException.ThrowIfNull(items);

        _items.AddRange(items);
        if (_items.Count == 0)
            throw new ArgumentException("Order must contain at least one item.", nameof(items));

        Items = _items;
        State = new CreatedState();
    }

    public void Proceed() => State.Proceed(this);
    public void Cancel() => State.Cancel(this);

    public void Attach(IOrderObserver observer)
    {
        if (observer is null) throw new ArgumentNullException(nameof(observer));
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Detach(IOrderObserver observer)
    {
        if (observer is null) return;
        _observers.Remove(observer);
    }

    public void ChangeState(IOrderState newState)
    {
        State = newState ?? throw new ArgumentNullException(nameof(newState));
        NotifyStatusChanged();
    }

    private void NotifyStatusChanged()
    {
        foreach (var observer in _observers)
            observer.OnOrderStatusChanged(this);
    }

    public void SetDeliveryOption(IDeliveryOption option)
    {
        DeliveryOption = option ?? throw new ArgumentNullException(nameof(option));
    }

    public void SetPricingStrategy(IPricingStrategy strategy)
    {
        PricingStrategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public decimal CalculateTotal()
    {
        if (DeliveryOption is null) throw new InvalidOperationException("Delivery option is not set.");
        if (PricingStrategy is null) throw new InvalidOperationException("Pricing strategy is not set.");
        return PricingStrategy.CalculateTotal(this);
    }
}

