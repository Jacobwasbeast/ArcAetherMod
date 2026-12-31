using Arc;
using ArcAether.Controls;
using ArcAether.Rendering;
using ArcAether.Rendering.Accessories;
using ArcAether.Rendering.Bosses;
using ArcAether.Rendering.Darts;
using ArcAether.Rendering.Dungeons;
using ArcAether.Rendering.Effects;
using ArcAether.Rendering.Furniture;
using ArcAether.Rendering.Mobs;
using ArcAether.Rendering.Parachutes;
using ArcAether.Rendering.Portals;
using ArcAether.Rendering.Presents;
using ArcAether.Rendering.Projectiles;
using ArcAether.Screens;

namespace ArcAether;

public sealed class AetherClient : IClientModInitializer
{
    public void OnInitializeClient()
    {
        BlockLayers.Register();
        WallIcons.Register();
        FurnitureRendering.Register();
        DungeonRendering.Register();
        LootOrigins.Register();
        MobRendering.Register();
        BossBars.Register();
        ProjectileRendering.Register();
        PulledItems.Register();
        DartRendering.Register();
        ParachuteRendering.Register();
        PresentRendering.Register();
        PortalVeil.Register();
        EffectVignettes.Register();
        AetherScreens.Register();
        AccessoryRendering.Register();
        CloakToggle.Register();
        DoorwaySight.Register();
        AerbunnyHop.Register();
        CloudStaffSwing.Register();
        AetherClockHands.Register();
    }
}
