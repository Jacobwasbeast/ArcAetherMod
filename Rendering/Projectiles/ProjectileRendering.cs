using Arc.Api.Client.Rendering;
using ArcAether.Crystals;
using ArcAether.Floating;
using ArcAether.Mobs.Monsters;
using ArcAether.Weapons;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Projectiles;
using ConsolesForever.Items;

namespace ArcAether.Rendering.Projectiles;

internal static class ProjectileRendering
{
    internal static void Register()
    {
        EntityRendererRegistry renderers = EntityRendererRegistry.Instance;
        renderers.Register(FloatingBlocks.Type, (dispatcher, context) => new FallingBlockRenderer(dispatcher));
        renderers.Register(AetherWeapons.KnifeType,
            (dispatcher, context) => new KnifeRenderer(dispatcher, context.GetItemRenderer()));
        renderers.Register(AetherMonsters.ZephyrSnowball,
            (dispatcher, context) => new ThrownItemRenderer(dispatcher, Items.Snowball));
        renderers.Register(AetherCrystals.Cloud,
            (dispatcher, context) => new CrystalRenderer(dispatcher, "ice_ball"));
        renderers.Register(AetherCrystals.Thunder,
            (dispatcher, context) => new CrystalRenderer(dispatcher, "electric_ball"));
        renderers.Register(AetherCrystals.Fire,
            (dispatcher, context) => new CrystalRenderer(dispatcher, "fire_ball"));
        renderers.Register(AetherCrystals.Ice,
            (dispatcher, context) => new CrystalRenderer(dispatcher, "ice_ball"));
        renderers.Register(AetherWeapons.HammerType, (dispatcher, context) => new WaveRenderer(dispatcher));
    }
}
