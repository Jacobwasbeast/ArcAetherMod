using Arc.Api.Event.Lifecycle;
using Arc.Api.ObjectBuilder;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcAether.Portals;

internal static class AetherPortals
{
    private const float Unbreakable = -1.0f;
    private const int Glow = 11;

    internal static AetherPortalBlock Portal { get; private set; }

    internal static Item Frame { get; private set; }

    internal static ParticleType Speck { get; private set; }

    internal static SoundEvent Whoosh { get; private set; }

    internal static SoundEvent Trigger { get; private set; }

    internal static SoundEvent Travel { get; private set; }

    internal static void Register()
    {
        Whoosh = AetherRegistry.AddSound("block.aether_portal.ambient");
        Trigger = AetherRegistry.AddSound("block.aether_portal.trigger");
        Travel = AetherRegistry.AddSound("block.aether_portal.travel");
        Speck = AetherRegistry.AddParticle("aether_portal");
        Portal = AetherRegistry.AddBlock("aether_portal", new AetherPortalBlock(),
            ArcBlockSettings.Of(Material.Portal, MaterialColor.ColorBlue).Strength(Unbreakable)
                .Sounds(SoundType.Glass).Luminance(Glow).NonOpaque());
        Frame = AetherRegistry.AddItem("aether_portal_frame", new PortalFrameItem(),
            AetherShelves.EquipmentAndUtilities);
        Frame.SetMaxStackSize(1);
        ServerTickEvents.EndWorldTick.Register(PortalWaits.Tick);
        ServerTickEvents.EndWorldTick.Register(SkyFall.Tick);
    }

    internal static bool IsTouching(Level level, AABB box)
    {
        for (int x = Mth.Floor(box.MinX); x <= Mth.Floor(box.MaxX); ++x)
        for (int y = Mth.Floor(box.MinY); y <= Mth.Floor(box.MaxY); ++y)
        for (int z = Mth.Floor(box.MinZ); z <= Mth.Floor(box.MaxZ); ++z)
        {
            if (level.GetBlock(new BlockPos(x, y, z)) == Portal)
                return true;
        }

        return false;
    }
}
