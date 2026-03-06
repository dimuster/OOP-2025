namespace lab4.Delivery;

public interface IOrderState
{
    string Name { get; }
    void Proceed(Order order);
    void Cancel(Order order);
}

