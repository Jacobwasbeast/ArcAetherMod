using ArcAether.Mobs.Animals;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Items;

namespace ArcAether.Rendering.Mobs;

internal sealed class FleeceLayer : RenderLayer
{
    private const string RainbowName = "jeb_";
    private const int TicksPerColour = 25;

    private readonly CreatureRenderer _renderer;
    private readonly GrazingModel _wool = new("sheepuff_wool");
    private readonly GrazingModel _puff = new("sheepuff_puff");
    private readonly ResourceLocation _texture = MobTextures.Find("sheepuff/sheepuff_wool");

    internal FleeceLayer(CreatureRenderer renderer) => _renderer = renderer;

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        var sheepuff = (Sheepuff)entity;
        if (sheepuff.IsShorn || sheepuff.IsInvisible())
            return;
        GrazingModel fleece = sheepuff.IsPuffed ? _puff : _wool;
        _renderer.BindTexture(_texture);
        Tint(sheepuff, partialTicks);
        fleece.CopyPropertiesFrom(_renderer.GetModel());
        fleece.PrepareMobModel(entity, limbSwing, limbSwingAmount, partialTicks);
        fleece.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
    }

    public override bool ColorsOnDamage() => true;

    private static void Tint(Sheepuff sheepuff, float partialTicks)
    {
        float[] colour = Sheep.GetColorArray(sheepuff.Colour);
        float[] next = colour;
        float blend = 0.0f;
        if (sheepuff.HasCustomName() && sheepuff.GetCustomName() == RainbowName)
        {
            int count = DyeColor.Colors.Count;
            int index = sheepuff.TickCount / TicksPerColour + sheepuff.Id;
            colour = Sheep.GetColorArray(DyeColor.FromBlockData(index % count));
            next = Sheep.GetColorArray(DyeColor.FromBlockData((index + 1) % count));
            blend = (sheepuff.TickCount % TicksPerColour + partialTicks) / TicksPerColour;
        }

        GlStateManager.Color3f(Mix(colour[0], next[0], blend), Mix(colour[1], next[1], blend),
            Mix(colour[2], next[2], blend));
    }

    private static float Mix(float from, float to, float share) => from + (to - from) * share;
}
