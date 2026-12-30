using ArcAether.Weapons;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcAether.Rendering.Projectiles;

internal sealed class KnifeRenderer : EntityRenderer
{
    private const float QuarterTurn = 90.0f;
    private const float BladeTurn = 135.0f;

    private readonly ItemRenderer _items;
    private readonly ItemInstance _knife = new(AetherWeapons.Knife);

    internal KnifeRenderer(EntityRenderDispatcher dispatcher, ItemRenderer items) : base(dispatcher) =>
        _items = items;

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        float pitch = entity.XRotO + (entity.XRot - entity.XRotO) * partialTick;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        GlStateManager.Rotatef(entity.YRot, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(-pitch - QuarterTurn, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(-BladeTurn, 0.0f, 0.0f, 1.0f);
        BindTexture(Textures.BlocksLocation);
        _items.RenderStatic(_knife, null, TransformType.GUI, 1.0f, false, null);
        GlStateManager.PopMatrix();
    }
}
