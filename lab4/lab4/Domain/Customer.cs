namespace lab4.Delivery;

public sealed class Customer
{
    public string Name { get; }

    public Customer(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));
        Name = name;
    }
}

