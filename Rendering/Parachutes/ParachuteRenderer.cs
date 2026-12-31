using ArcAether.Parachutes;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcAether.Rendering.Parachutes;

internal sealed class ParachuteRenderer : EntityRenderer
{
    private const float Half = 0.5f;

    private readonly ParachuteKind _kind;

    internal ParachuteRenderer(EntityRenderDispatcher dispatcher, ParachuteKind kind) : base(dispatcher) =>
        _kind = kind;

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        float turn = entity.YRot;
        if (((Parachute)entity).GetControllingPassenger() is LivingEntity rider)
            turn = rider.YHeadRotO + (rider.YHeadRot - rider.YHeadRotO) * partialTick;
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        GlStateManager.Rotatef(-turn, 0.0f, 1.0f, 0.0f);
        GlStateManager.DisableLighting();
        GlStateManager.EnableBlend();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        DrawCloud(entity, _kind.Cloud.DefaultBlockState);
        GlStateManager.DisableBlend();
        GlStateManager.EnableLighting();
        GlStateManager.PopMatrix();
    }

    private static void DrawCloud(Entity entity, BlockState cloud)
    {
        BlockRenderer blocks = Minecraft.GetInstance().BlockRenderer.BlockRenderer;
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        int floor = Mth.Floor(entity.Y);
        blocks.LevelSource = new ShiftedLevelSource(entity.Level, Mth.Floor(entity.X), Mth.Floor(entity.Z));
        builder.Begin();
        builder.Offset(-Half, -floor, -Half);
        blocks.TesselateInWorldNoCulling(cloud, new BlockPos(0, floor, 0), null, null);
        builder.Offset(0.0f, 0.0f, 0.0f);
        builder.End();
        blocks.LevelSource = entity.Level;
    }
}
