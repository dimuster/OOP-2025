using Inventory.Core.Items;

namespace Inventory.Core.Factories;

public interface IItemFactory
{
    Weapon CreateWeapon(string name);
    Armor CreateArmor(string name);
    Potion CreatePotion(string name);
    QuestItem CreateQuestItem(string name, string questId);
}

public sealed class PhysicalItemFactory : IItemFactory
{
    public Weapon CreateWeapon(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return new Weapon(name, baseDamage: 10);
    }

    public Armor CreateArmor(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return new Armor(name, baseDefense: 5);
    }

    public Potion CreatePotion(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return new Potion(name, healAmount: 25);
    }

    public QuestItem CreateQuestItem(string name, string questId)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(questId);
        return new QuestItem(name, questId);
    }
}

public sealed class MagicItemFactory : IItemFactory
{
    public Weapon CreateWeapon(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return new Weapon(name, baseDamage: 15, initialState: new EnhancedUpgradeState());
    }

    public Armor CreateArmor(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return new Armor(name, baseDefense: 8, initialState: new EnhancedUpgradeState());
    }

    public Potion CreatePotion(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return new Potion(name, healAmount: 50);
    }

    public QuestItem CreateQuestItem(string name, string questId)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(questId);
        return new QuestItem(name, questId);
    }
}
