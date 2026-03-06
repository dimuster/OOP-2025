using System.Text;
using Inventory.Core.Inventory;
using Inventory.Core.Items;

namespace Inventory.Core.Services;

public interface IInventoryFormatter
{
    string Format(IReadOnlyCollection<IItem> items);
}

public sealed class PlainTextInventoryFormatter : IInventoryFormatter
{
    public string Format(IReadOnlyCollection<IItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        var builder = new StringBuilder();
        builder.AppendLine($"Items: {items.Count}");

        foreach (var item in items)
        {
            builder.AppendLine($"- [{item.Type}] {item.Name} ({item.Id})");
        }

        return builder.ToString().TrimEnd();
    }
}

public sealed class InventoryViewService(IInventoryFormatter formatter)
{
    private readonly IInventoryFormatter _formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));

    public string Describe(IInventory inventory)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        return _formatter.Format(inventory.Items);
    }
}
