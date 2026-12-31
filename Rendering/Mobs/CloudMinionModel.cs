using ArcAether.Rendering.Shapes;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class CloudMinionModel : ShapeModel
{
    internal CloudMinionModel() : base("cloud_minion", null)
    {
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        Young = false;
        base.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
    }
}
