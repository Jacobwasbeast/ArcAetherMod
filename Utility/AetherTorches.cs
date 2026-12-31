using Arc.Api.ObjectBuilder;
using ArcAether.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcAether.Utility;

internal static class AetherTorches
{
    private const int Glow = 14;

    internal static TorchBlock Ambrosium { get; private set; }
    internal static TorchBlock AmbrosiumWall { get; private set; }

    internal static void Register()
    {
        ArcBlockSettings settings = ArcBlockSettings.Of(Material.Decoration).BreakInstantly().Luminance(Glow)
            .Sounds(SoundType.Wood).NonOpaque();
        Ambrosium = BuildingBlocks.Add("ambrosium_torch",
            new TorchBlock().SetFlame(ParticleType.ParticleSmoke), settings, AetherShelves.FunctionalBlocks);
        AmbrosiumWall = AetherRegistry.AddBlock("ambrosium_wall_torch",
            new TorchBlock(Ambrosium).SetFlame(ParticleType.ParticleSmoke), settings);
        Item.MapBlockItem(AmbrosiumWall, AetherRegistry.Id("ambrosium_torch").ToString());
    }
}
