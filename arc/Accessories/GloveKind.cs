using ArcAether.Armour;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;

namespace ArcAether.Accessories;

internal sealed class GloveKind
{
    private const double SlightWear = 0.25;
    private const double HeavyWear = 1.0 / 1.5;
    private const double WornGain = 0.25;

    private readonly double _damage;

    private GloveKind(string name, ArmorMaterial material, double damage, int durability)
    {
        Name = name;
        Material = material;
        _damage = damage;
        Durability = durability;
    }

    private GloveKind(ArmourMetal metal, double damage, int durability) : this(metal.Name, metal.Material, damage,
        durability) => Metal = metal;

    internal static GloveKind[] All { get; } =
    {
        new("leather", ArmorMaterial.Leather, 0.25, 59),
        new("chainmail", ArmorMaterial.Chain, 0.35, 131),
        new("iron", ArmorMaterial.Iron, 0.5, 250),
        new("golden", ArmorMaterial.Gold, 0.25, 32),
        new("diamond", ArmorMaterial.Diamond, 0.75, 1561),
        new("netherite", ArmorMaterial.Netherite, 1.0, 2031),
        new(ArmourMetal.Zanite, 0.5, 250),
        new(ArmourMetal.Gravitite, 0.75, 1561),
        new(ArmourMetal.Valkyrie, 1.0, 1561),
        new(ArmourMetal.Neptune, 0.5, 250),
        new(ArmourMetal.Phoenix, 1.0, 1561),
        new(ArmourMetal.Obsidian, 1.0, 2031)
    };

    internal string Name { get; }

    internal ArmorMaterial Material { get; }

    internal ArmourMetal Metal { get; }

    internal int Durability { get; }

    internal bool IsLoot => Metal is { IsLoot: true };

    internal bool ResistsFire => Material == ArmorMaterial.Netherite || Metal == ArmourMetal.Phoenix;

    internal bool Repairs(ItemInstance stack) =>
        Metal?.Repairs(stack) ?? Material.GetTierItem() == stack.GetItem();

    internal double GetPunchDamage(ItemInstance stack)
    {
        if (Metal != ArmourMetal.Zanite)
            return _damage;
        double wear = (double)stack.AuxValue / stack.GetMaxDamage();
        if (wear <= SlightWear)
            return _damage - WornGain;
        return wear <= HeavyWear ? _damage : _damage + WornGain;
    }
}
