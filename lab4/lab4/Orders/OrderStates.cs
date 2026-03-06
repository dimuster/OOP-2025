using System;

namespace lab4.Delivery;

public sealed class CreatedState : IOrderState
{
    public string Name => "Создан";

    public void Proceed(Order order) => order.ChangeState(new PreparingState());
    public void Cancel(Order order) => order.ChangeState(new CancelledState());
}

public sealed class PreparingState : IOrderState
{
    public string Name => "Готовится";

    public void Proceed(Order order) => order.ChangeState(new DeliveringState());
    public void Cancel(Order order) => order.ChangeState(new CancelledState());
}

public sealed class DeliveringState : IOrderState
{
    public string Name => "Доставляется";

    public void Proceed(Order order) => order.ChangeState(new CompletedState());
    public void Cancel(Order order) => order.ChangeState(new CancelledState());
}

public sealed class CompletedState : IOrderState
{
    public string Name => "Завершен";

    public void Proceed(Order order) =>
        throw new InvalidOperationException("Нельзя продолжить уже завершённый заказ.");

    public void Cancel(Order order) =>
        throw new InvalidOperationException("Нельзя отменить уже завершённый заказ.");
}

public sealed class CancelledState : IOrderState
{
    public string Name => "Отменен";

    public void Proceed(Order order) =>
        throw new InvalidOperationException("Нельзя продолжить отменённый заказ.");

    public void Cancel(Order order) =>
        throw new InvalidOperationException("Заказ уже отменён.");
}

