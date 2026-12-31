using Arc.Api.Content;
using ArcAether.Ground;
using ArcAether.Ores;
using ArcAether.Sounds;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Items;
using ConsolesForever.Sounds;

namespace ArcAether.Materials;

internal static class AetherMaterials
{
    private const int StickFuel = 100;
    private const int ShardFuel = 1600;
    private const int AmbrosiumBlockFuel = 16000;
    private const float SwetBallVolume = 0.8f;

    internal static Item SkyrootStick { get; private set; }
    internal static Item GoldenAmber { get; private set; }
    internal static Item AmbrosiumShard { get; private set; }
    internal static Item ZaniteGemstone { get; private set; }
    internal static void Register()
    {
        SkyrootStick = Add("skyroot_stick");
        GoldenAmber = Add("golden_amber");
        AmbrosiumShard = AddChanger("ambrosium_shard", AetherShelves.Ingredients, new AmbrosiumShardItem());
        ZaniteGemstone = Add("zanite_gemstone");
        Add("aechor_petal");
        AddChanger("swet_ball", AetherShelves.EquipmentAndUtilities, new GroundChangingItem(
            GroundChanges.ForSwetBalls(), AetherSounds.SwetBallUse, SwetBallVolume, 1.0f));
        FuelRegistry.Instance.Add(SkyrootStick, StickFuel);
        FuelRegistry.Instance.Add(AmbrosiumShard, ShardFuel);
        FuelRegistry.Instance.Add(Item.ByBlock(AetherOres.AmbrosiumBlock), AmbrosiumBlockFuel);
    }

    private static Item AddChanger(string name, AetherShelf shelf, GroundChangingItem item)
    {
        DispenserBlock.DispenserRegistry.Add(item, new GroundChangeDispensing());
        return AetherRegistry.AddItem(name, item, shelf);
    }

    private static Item Add(string name) => AetherRegistry.AddItem(name, new Item(), AetherShelves.Ingredients);
}
