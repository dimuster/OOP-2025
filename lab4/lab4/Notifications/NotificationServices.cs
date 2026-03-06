using System.Collections.Generic;

namespace lab4.Delivery;

public sealed class CustomerNotificationService : IOrderObserver
{
    public List<string> Messages { get; } = [];

    public void OnOrderStatusChanged(Order order)
    {
        Messages.Add($"Заказ {order.Id} теперь: {order.StatusName}");
    }
}

public sealed class CourierNotificationService : IOrderObserver
{
    public List<string> Messages { get; } = [];

    public void OnOrderStatusChanged(Order order)
    {
        Messages.Add($"Курьеру: заказ {order.Id} статус {order.StatusName}");
    }
}

