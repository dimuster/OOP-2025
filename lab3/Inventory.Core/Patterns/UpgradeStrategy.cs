using Inventory.Core.Items;

namespace Inventory.Core.Patterns;

public sealed class LinearUpgradeStrategy : IUpgradeStrategy
{
    public IUpgradeState GetNextState(IUpgradeState currentState)
    {
        ArgumentNullException.ThrowIfNull(currentState);

        return currentState.Level switch
        {
            0 => new EnhancedUpgradeState(),
            1 => new LegendaryUpgradeState(),
            _ => currentState
        };
    }
}

public sealed class HealPotionUseStrategy : IItemUseStrategy
{
    public void ApplyEffect(ItemUseContext context, IItem item)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(item);

        if (item is not Potion potion)
        {
            throw new ArgumentException("Item must be Potion", nameof(item));
        }

        context.Heal(potion.HealAmount);
    }
}
