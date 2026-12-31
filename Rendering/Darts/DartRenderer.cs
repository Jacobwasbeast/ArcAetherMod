using ArcAether.Darts;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Projectiles;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Darts;

internal sealed class DartRenderer : ArrowRenderer
{
    private readonly ResourceLocation _texture;

    internal DartRenderer(EntityRenderDispatcher dispatcher, DartKind kind) : base(dispatcher) =>
        _texture = new ResourceLocation(AetherMod.Id, "entity/projectile/dart/" + kind.Name);

    public override ResourceLocation GetTextureLocation(Entity entity) => _texture;
}
