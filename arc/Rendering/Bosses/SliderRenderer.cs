using ArcAether.Mobs.Monsters.Bosses;
using ArcAether.Rendering.Mobs;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Bosses;

internal sealed class SliderRenderer : MobRenderer
{
    private const float Shadow = 0.7f;
    private const float TiltDegrees = -15.0f;

    private static readonly ResourceLocation s_asleep = MobTextures.Find("slider/slider_asleep");
    private static readonly ResourceLocation s_asleepCritical = MobTextures.Find("slider/slider_asleep_critical");
    private static readonly ResourceLocation s_awake = MobTextures.Find("slider/slider_awake");
    private static readonly ResourceLocation s_awakeCritical = MobTextures.Find("slider/slider_awake_critical");

    internal SliderRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new SliderModel(), Shadow)
    {
        AddLayer(new GlowLayer(this, "slider/slider_awake_glow", entity => entity is Slider
        {
            IsAwake: true, IsCritical: false,
        }));
        AddLayer(new GlowLayer(this, "slider/slider_awake_critical_glow", entity => entity is Slider
        {
            IsAwake: true, IsCritical: true,
        }));
    }

    public override ResourceLocation GetTextureLocation(Entity entity)
    {
        var slider = (Slider)entity;
        if (slider.IsAwake)
            return slider.IsCritical ? s_awakeCritical : s_awake;
        return slider.IsCritical ? s_asleepCritical : s_asleep;
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        if (!((Slider)entity).IsDeadOrDying())
            base.Render(entity, x, y, z, yaw, partialTick);
    }

    public override void SetupRotations(LivingEntity entity, float ageInTicks, float rotationYaw, float partialTicks)
    {
        var slider = (Slider)entity;
        float tilt = slider.GetTilt(partialTicks);
        Direction side = slider.HitSide;
        if (tilt > 0.0f)
            GlStateManager.Rotatef(tilt * TiltDegrees, side.StepZ, 0.0f, -side.StepX);
    }
}
