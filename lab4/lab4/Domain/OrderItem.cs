using System;

namespace lab4.Delivery;

public sealed class OrderItem
{
    public MenuItem Item { get; }
    public int Quantity { get; }
    public decimal TotalPrice => Item.Price * Quantity;

    public OrderItem(MenuItem item, int quantity)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
        Quantity = quantity;
    }
}

