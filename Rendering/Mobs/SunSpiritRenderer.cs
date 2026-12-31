using System;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class SunSpiritRenderer : MobRenderer
{
    private const float Shadow = 0.8f;

    private static readonly ResourceLocation s_burning = MobTextures.Find("sun_spirit/sun_spirit");
    private static readonly ResourceLocation s_frozen = MobTextures.Find("sun_spirit/frozen_sun_spirit");

    private readonly float _size;
    private readonly float _drop;
    private readonly Func<Entity, bool> _isFrozen;

    internal SunSpiritRenderer(EntityRenderDispatcher dispatcher, float size, float drop,
        Func<Entity, bool> isFrozen) : base(dispatcher, new SunSpiritModel(), Shadow)
    {
        _size = size;
        _drop = drop;
        _isFrozen = isFrozen;
    }

    public override ResourceLocation GetTextureLocation(Entity entity) => _isFrozen(entity) ? s_frozen : s_burning;

    public override void Scale(LivingEntity entity, float partialTicks)
    {
        GlStateManager.Scalef(_size, _size, _size);
        GlStateManager.Translatef(0.0f, _drop, 0.0f);
    }
}
