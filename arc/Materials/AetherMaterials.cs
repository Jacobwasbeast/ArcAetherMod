using Arc.Api.Content;
using ArcAether.Ores;
using ConsolesForever.Items;
using ConsolesForever.Items.Food;

namespace ArcAether.Materials;

internal static class AetherMaterials
{
    private const int StickFuel = 100;
    private const int ShardFuel = 1600;
    private const int AmbrosiumBlockFuel = 16000;
    private const int SnackFood = 2;
    private const float BerrySaturation = 0.3f;
    private const float SweetSaturation = 0.2f;
    private const int QuickBite = 16;

    internal static Item SkyrootStick { get; private set; }
    internal static Item GoldenAmber { get; private set; }
    internal static Item AmbrosiumShard { get; private set; }
    internal static Item ZaniteGemstone { get; private set; }
    internal static Item BlueBerry { get; private set; }

    internal static Item CandyCane { get; private set; }

    internal static void Register()
    {
        SkyrootStick = Add("skyroot_stick");
        GoldenAmber = Add("golden_amber");
        AmbrosiumShard = Add("ambrosium_shard");
        ZaniteGemstone = Add("zanite_gemstone");
        BlueBerry = AddSnack("blue_berry", BerrySaturation);
        CandyCane = AddSnack("candy_cane", SweetSaturation);
        AddSnack("gingerbread_man", SweetSaturation);
        FuelRegistry.Instance.Add(SkyrootStick, StickFuel);
        FuelRegistry.Instance.Add(AmbrosiumShard, ShardFuel);
        FuelRegistry.Instance.Add(Item.ByBlock(AetherOres.AmbrosiumBlock), AmbrosiumBlockFuel);
    }

    private static Item AddSnack(string name, float saturation) => AetherRegistry.AddItem(name,
        new SnackItem(SnackFood, saturation, QuickBite), AetherShelves.FoodAndDrinks);

    private static Item Add(string name) => AetherRegistry.AddItem(name, new Item(), AetherShelves.Ingredients);
}
