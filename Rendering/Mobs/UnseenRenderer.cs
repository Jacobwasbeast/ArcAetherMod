using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class UnseenRenderer : EntityRenderer
{
    internal UnseenRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
    }
}
