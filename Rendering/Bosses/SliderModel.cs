using ArcAether.Rendering.Shapes;
using ConsolesForever.Entities;
using ConsolesForever.Packs;

namespace ArcAether.Rendering.Bosses;

internal sealed class SliderModel : ShapeModel
{
    internal SliderModel() : base("slider", null)
    {
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        Young = false;
        base.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
    }
}
