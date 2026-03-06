using System;
using System.Linq;
using Inventory.Core.Builders;
using Inventory.Core.Factories;
using Inventory.Core.Inventory;
using Inventory.Core.Items;
using Inventory.Core.Patterns;
using Inventory.Core.Services;
using Xunit;

namespace Inventory.Tests;

public class InventoryTests
{
    [Fact]
    public void CanAddAndRemoveItems()
    {
        var inventory = new PlayerInventory();
        var factory = new PhysicalItemFactory();
        var sword = factory.CreateWeapon("Sword");

        inventory.AddItem(sword);
        Assert.Single(inventory.Items);

        var removed = inventory.RemoveItem(sword.Id);
        Assert.True(removed);
        Assert.Empty(inventory.Items);
    }

    [Fact]
    public void CanFilterItemsByType()
    {
        var inventory = new PlayerInventory();
        var factory = new PhysicalItemFactory();

        inventory.AddItem(factory.CreateWeapon("Sword"));
        inventory.AddItem(factory.CreateArmor("Shield"));
        inventory.AddItem(factory.CreatePotion("Potion"));

        var weapons = inventory.GetItemsOfType<Weapon>().ToList();
        Assert.Single(weapons);
        Assert.Equal("Sword", weapons[0].Name);
    }

    [Fact]
    public void WeaponUpgradeStopsAtLegendary()
    {
        var weapon = new WeaponBuilder()
            .WithName("Sword")
            .WithDamage(10)
            .Build();

        var strategy = new LinearUpgradeStrategy();

        weapon.Upgrade(strategy); // Basic -> Enhanced
        weapon.Upgrade(strategy); // Enhanced -> Legendary
        var legendaryDamage = weapon.EffectiveDamage;

        weapon.Upgrade(strategy);

        Assert.Equal("Legendary", weapon.State.Name);
        Assert.Equal(legendaryDamage, weapon.EffectiveDamage);
    }

    [Fact]
    public void PotionUseAppliesEffectToProvidedContext()
    {
        var potion = new Potion("Small potion", 30);
        var context = new ItemUseContext(currentHealth: 50, maxHealth: 70);

        var strategy = new HealPotionUseStrategy();
        potion.Use(context, strategy);

        Assert.Equal(70, context.CurrentHealth);
    }

    [Fact]
    public void CombinerCanMergeTwoPotions()
    {
        var combiner = new DefaultItemCombiner();
        var left = new Potion("Small", 20);
        var right = new Potion("Big", 35);

        var combined = combiner.TryCombine(left, right, out var result);

        Assert.True(combined);
        var potion = Assert.IsType<Potion>(result);
        Assert.Equal(55, potion.HealAmount);
    }

    [Fact]
    public void CombinerDoesNotMergeIncompatibleItems()
    {
        var combiner = new DefaultItemCombiner();
        var weapon = new Weapon("Sword", 10);
        var quest = new QuestItem("Relic", "q-1");

        var combined = combiner.TryCombine(weapon, quest, out var result);

        Assert.False(combined);
        Assert.Null(result);
    }

    [Fact]
    public void InventoryViewServiceReturnsTextRepresentation()
    {
        var inventory = new PlayerInventory();
        inventory.AddItem(new Weapon("Sword", 10));
        inventory.AddItem(new Potion("Potion", 25));

        var viewService = new InventoryViewService(new PlainTextInventoryFormatter());
        var text = viewService.Describe(inventory);

        Assert.Contains("Items: 2", text);
        Assert.Contains("[Weapon] Sword", text);
        Assert.Contains("[Potion] Potion", text);
    }

    [Fact]
    public void ItemUseContextRejectsInvalidInitialHealth()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ItemUseContext(currentHealth: 150, maxHealth: 100));
    }
}
