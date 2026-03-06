namespace Inventory.Core.Items;

public interface IUsable
{
    void Use(ItemUseContext context, IItemUseStrategy strategy);
}

public interface IEquippable
{
    void Equip();
    void Unequip();
    bool IsEquipped { get; }
}

public interface IUpgradeable
{
    IUpgradeState State { get; }
    void Upgrade(IUpgradeStrategy strategy);
}

public interface ICombinable
{
    bool CanCombineWith(IItem other);
    IItem CombineWith(IItem other);
}

public sealed class ItemUseContext
{
    public int CurrentHealth { get; private set; }
    public int MaxHealth { get; }

    public ItemUseContext(int currentHealth, int maxHealth)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxHealth);

        if (currentHealth < 0 || currentHealth > maxHealth)
        {
            throw new ArgumentOutOfRangeException(nameof(currentHealth));
        }

        CurrentHealth = currentHealth;
        MaxHealth = maxHealth;
    }

    public void Heal(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        CurrentHealth = Math.Min(CurrentHealth + amount, MaxHealth);
    }
}

public interface IItemUseStrategy
{
    void ApplyEffect(ItemUseContext context, IItem item);
}

public interface IUpgradeStrategy
{
    IUpgradeState GetNextState(IUpgradeState currentState);
}

public interface IUpgradeState
{
    string Name { get; }
    int Level { get; }
    double DamageMultiplier { get; }
    double DefenseMultiplier { get; }
    bool CanUpgrade { get; }
}
