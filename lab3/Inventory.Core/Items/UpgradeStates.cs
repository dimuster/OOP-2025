namespace Inventory.Core.Items;

public sealed class BasicUpgradeState : IUpgradeState
{
    public string Name => "Basic";
    public int Level => 0;
    public double DamageMultiplier => 1.0;
    public double DefenseMultiplier => 1.0;
    public bool CanUpgrade => true;
}

public sealed class EnhancedUpgradeState : IUpgradeState
{
    public string Name => "Enhanced";
    public int Level => 1;
    public double DamageMultiplier => 1.5;
    public double DefenseMultiplier => 1.3;
    public bool CanUpgrade => true;
}

public sealed class LegendaryUpgradeState : IUpgradeState
{
    public string Name => "Legendary";
    public int Level => 2;
    public double DamageMultiplier => 2.0;
    public double DefenseMultiplier => 1.7;
    public bool CanUpgrade => false;
}
