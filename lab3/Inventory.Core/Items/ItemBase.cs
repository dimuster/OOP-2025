namespace Inventory.Core.Items;

public abstract class ItemBase(string name, ItemType type) : IItem
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; } = name ?? throw new ArgumentNullException(nameof(name));
    public ItemType Type { get; } = type;
}

public sealed class Weapon : ItemBase, IEquippable, IUpgradeable
{
    private int BaseDamage { get; }
    public IUpgradeState State { get; private set; }

    public Weapon(string name, int baseDamage, IUpgradeState? initialState = null)
        : base(name, ItemType.Weapon)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(baseDamage);

        BaseDamage = baseDamage;
        State = initialState ?? new BasicUpgradeState();
    }

    public int EffectiveDamage
    {
        get { return (int)(BaseDamage * State.DamageMultiplier); }
    }

    public bool IsEquipped { get; private set; }

    public void Equip()
    {
        IsEquipped = true;
    }

    public void Unequip()
    {
        IsEquipped = false;
    }

    public void Upgrade(IUpgradeStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);

        if (!State.CanUpgrade)
        {
            return;
        }

        State = strategy.GetNextState(State);
    }
}

public sealed class Armor : ItemBase, IEquippable, IUpgradeable
{
    private int BaseDefense { get; }
    public IUpgradeState State { get; private set; }

    public Armor(string name, int baseDefense, IUpgradeState? initialState = null)
        : base(name, ItemType.Armor)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(baseDefense);

        BaseDefense = baseDefense;
        State = initialState ?? new BasicUpgradeState();
    }

    public int EffectiveDefense
    {
        get { return (int)(BaseDefense * State.DefenseMultiplier); }
    }

    public bool IsEquipped { get; private set; }

    public void Equip()
    {
        IsEquipped = true;
    }

    public void Unequip()
    {
        IsEquipped = false;
    }

    public void Upgrade(IUpgradeStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);

        if (!State.CanUpgrade)
        {
            return;
        }

        State = strategy.GetNextState(State);
    }
}

public sealed class Potion : ItemBase, IUsable, ICombinable
{
    public int HealAmount { get; }

    public Potion(string name, int healAmount)
        : base(name, ItemType.Potion)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(healAmount);

        HealAmount = healAmount;
    }

    public void Use(ItemUseContext context, IItemUseStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(strategy);

        strategy.ApplyEffect(context, this);
    }

    public bool CanCombineWith(IItem other)
    {
        return other is Potion;
    }

    public IItem CombineWith(IItem other)
    {
        if (other is not Potion potion)
        {
            throw new ArgumentException("Item must be Potion", nameof(other));
        }

        var combinedName = $"{Name} + {potion.Name}";
        return new Potion(combinedName, HealAmount + potion.HealAmount);
    }
}

public sealed class QuestItem : ItemBase
{
    public string QuestId { get; }

    public QuestItem(string name, string questId)
        : base(name, ItemType.Quest)
    {
        ArgumentNullException.ThrowIfNull(questId);

        QuestId = questId;
    }
}
