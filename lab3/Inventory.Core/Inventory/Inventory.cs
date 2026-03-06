using Inventory.Core.Items;

namespace Inventory.Core.Inventory;


public interface IInventory
{
    IReadOnlyCollection<IItem> Items { get; }

    void AddItem(IItem item);
    bool RemoveItem(Guid itemId);
    IEnumerable<TItem> GetItemsOfType<TItem>() where TItem : class, IItem;
    TItem? GetItemById<TItem>(Guid id) where TItem : class, IItem;
}


public sealed class PlayerInventory : IInventory
{
    private readonly List<IItem> _items = [];

    public IReadOnlyCollection<IItem> Items
    {
        get { return _items.AsReadOnly(); }
    }

    public void AddItem(IItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        _items.Add(item);
    }

    public bool RemoveItem(Guid itemId)
    {
        var item = _items.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
        {
            return false;
        }

        _items.Remove(item);
        return true;
    }

    public IEnumerable<TItem> GetItemsOfType<TItem>() where TItem : class, IItem
    {
        return _items.OfType<TItem>();
    }

    public TItem? GetItemById<TItem>(Guid id) where TItem : class, IItem
    {
        return _items.OfType<TItem>().FirstOrDefault(i => i.Id == id);
    }
}
