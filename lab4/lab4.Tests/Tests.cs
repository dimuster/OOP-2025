using lab4.Delivery;

namespace lab4.Tests;

[TestClass]
public sealed class OrderTests
{
    private readonly MenuItem _pizza = new("Пицца", 10m);
    private readonly MenuItem _soup = new("Суп", 5m);

    private static Order CreateStandardOrder(params OrderItem[] items)
    {
        var customer = new Customer("Иван");
        var factory = new StandardOrderFactory();
        return factory.CreateOrder(customer, items);
    }

    [TestMethod]
    public void CalculateTotal_StandardOrder_UsesStandardPricing()
    {
        var order = CreateStandardOrder(new OrderItem(_pizza, 2)); // 20

        var total = order.CalculateTotal();

        // items = 20, tax (10%) = 2, delivery = 5 => 27
        Assert.AreEqual(27m, total);
    }

    [TestMethod]
    public void CalculateTotal_FastDelivery_IsMoreExpensive_ThanStandard()
    {
        var customer = new Customer("Иван");
        var standardOrder = new StandardOrderFactory()
            .CreateOrder(customer, new OrderItem(_pizza, 1)); // 10
        var fastOrder = new FastDeliveryOrderFactory()
            .CreateOrder(customer, new OrderItem(_pizza, 1));

        var standardTotal = standardOrder.CalculateTotal();
        var fastTotal = fastOrder.CalculateTotal();

        Assert.IsGreaterThan(standardTotal, fastTotal);
    }

    [TestMethod]
    public void CalculateTotal_VipOrder_IsCheaper_ThanStandard()
    {
        var customer = new Customer("Иван");
        var items = new[] { new OrderItem(_pizza, 2), new OrderItem(_soup, 1) };

        var standardOrder = new StandardOrderFactory().CreateOrder(customer, items);
        var vipOrder = new VipOrderFactory().CreateOrder(customer, items);

        var standardTotal = standardOrder.CalculateTotal();
        var vipTotal = vipOrder.CalculateTotal();

        Assert.IsLessThan(standardTotal, vipTotal);
    }

    [TestMethod]
    public void OrderState_Transitions_FromCreated_ToCompleted()
    {
        var order = CreateStandardOrder(new OrderItem(_pizza, 1));

        Assert.AreEqual("Создан", order.StatusName);

        order.Proceed();
        Assert.AreEqual("Готовится", order.StatusName);

        order.Proceed();
        Assert.AreEqual("Доставляется", order.StatusName);

        order.Proceed();
        Assert.AreEqual("Завершен", order.StatusName);
    }

    [TestMethod]
    public void OrderState_CannotProceed_AfterCompleted()
    {
        var order = CreateStandardOrder(new OrderItem(_pizza, 1));

        order.Proceed();
        order.Proceed();
        order.Proceed(); // Completed

        try
        {
            order.Proceed();
            Assert.Fail("Expected InvalidOperationException was not thrown.");
        }
        catch (InvalidOperationException)
        {
            // expected
        }
    }

    [TestMethod]
    public void Observer_Notified_OnStatusChange()
    {
        var order = CreateStandardOrder(new OrderItem(_pizza, 1));
        var observer = new TestObserver();
        order.Attach(observer);

        order.Proceed(); // Created -> Preparing

        Assert.HasCount(1, observer.Notifications);
        Assert.AreEqual("Готовится", observer.Notifications[0]);
    }

    private sealed class TestObserver : IOrderObserver
    {
        public List<string> Notifications { get; } = [];

        public void OnOrderStatusChanged(Order order)
        {
            Notifications.Add(order.StatusName);
        }
    }
}
