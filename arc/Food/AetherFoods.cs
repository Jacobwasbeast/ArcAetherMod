using ArcAether.Effects;
using ArcAether.Materials;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Items;

namespace ArcAether.Food;

internal static class AetherFoods
{
    private const int RemedyTicks = 300;
    private const int HealingTicks = 610;

    internal static Item BlueBerry { get; private set; }

    internal static Item CandyCane { get; private set; }

    internal static void Register()
    {
        BlueBerry = AddQuick("blue_berry", new SnackItem(2, 0.3f));
        AddQuick("enchanted_berry", new SnackItem(6, 0.8f, Rarity.Rare, false));
        SnackItem apple = AddQuick("white_apple", new SnackItem(0, 0.0f));
        apple.SetCanAlwaysEat();
        apple.SetEatEffect(new MobEffectInstance(AetherEffects.Remedy, RemedyTicks, 0, false, false), 1.0f);
        AddQuick("blue_gummy_swet", new SnackItem(20, 0.9f, AetherRarity.Loot, false));
        AddQuick("golden_gummy_swet", new SnackItem(20, 0.9f, AetherRarity.Loot, false));
        SnackItem stone = Add("healing_stone", new SnackItem(0, 0.0f, Rarity.Rare, true));
        stone.SetCanAlwaysEat();
        stone.SetEatEffect(new MobEffectInstance(MobEffects.Regeneration, HealingTicks, 0), 1.0f);
        CandyCane = AddQuick("candy_cane", new SnackItem(2, 0.2f));
        AddQuick("gingerbread_man", new SnackItem(2, 0.2f));
    }

    private static SnackItem AddQuick(string name, SnackItem snack)
    {
        snack.SetIsFastFood();
        return Add(name, snack);
    }

    private static SnackItem Add(string name, SnackItem snack) =>
        AetherRegistry.AddItem(name, snack, AetherShelves.FoodAndDrinks);
}
