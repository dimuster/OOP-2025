namespace Inventory.Core.Items;

public enum ItemType
{
    Weapon,
    Armor,
    Potion,
    Quest
}

public interface IItem
{
    Guid Id { get; }
    string Name { get; }
    ItemType Type { get; }
}
