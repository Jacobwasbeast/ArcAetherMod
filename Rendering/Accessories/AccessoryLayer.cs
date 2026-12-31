using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcAether.Rendering.Accessories;

internal abstract class AccessoryLayer : RenderLayer
{
    private const float SneakingDrop = 0.2f;
    private const int GlidingTicks = 4;

    private protected AccessoryLayer(PlayerRenderer renderer) => Renderer = renderer;

    private protected PlayerRenderer Renderer { get; }

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        var player = (Player)entity;
        if (player.IsSpectator())
            return;
        GlStateManager.PushMatrix();
        if (player.IsSneaking() && player.GetFallFlyingTicks() <= GlidingTicks)
            GlStateManager.Translatef(0.0f, SneakingDrop, 0.0f);
        Draw(player, partialTicks, ageInTicks);
        GlStateManager.PopMatrix();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
    }

    public override bool ColorsOnDamage() => true;

    private protected abstract void Draw(Player player, float partialTicks, float ageInTicks);
}
