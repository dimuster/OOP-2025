namespace lab4.Delivery;

public interface IOrderObserver
{
    void OnOrderStatusChanged(Order order);
}

