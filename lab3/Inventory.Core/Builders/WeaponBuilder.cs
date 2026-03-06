using Inventory.Core.Items;

namespace Inventory.Core.Builders;

public sealed class WeaponBuilder
{
    private string _name = "Unnamed Weapon";
    private int _damage = 1;
    private IUpgradeState _state = new BasicUpgradeState();

    public WeaponBuilder WithName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        _name = name;
        return this;
    }

    public WeaponBuilder WithDamage(int damage)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(damage);

        _damage = damage;
        return this;
    }

    public WeaponBuilder WithState(IUpgradeState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        _state = state;
        return this;
    }

    public Weapon Build()
    {
        return new Weapon(_name, _damage, _state);
    }
}
