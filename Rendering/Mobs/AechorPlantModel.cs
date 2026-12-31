using System;
using ArcAether.Mobs.Monsters;
using ArcAether.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcAether.Rendering.Mobs;

internal sealed class AechorPlantModel : ShapeModel
{
    private const int Stamens = 3;
    private const int Leaves = 10;
    private const int PetalPairs = 5;
    private const float LeafStep = MathF.Tau / Leaves;
    private const float Bloom = 1.75f;
    private const float ExcitedBloom = 1.5f;

    private readonly ModelPart _head;
    private readonly ModelPart _stem;
    private readonly ModelPart[] _stamens = new ModelPart[Stamens];
    private readonly ModelPart[] _leaves = new ModelPart[Leaves];
    private readonly ModelPart[] _petals = new ModelPart[PetalPairs * 2];

    internal AechorPlantModel() : base("aechor_plant", null)
    {
        _head = Part("head");
        _stem = Part("stem");
        for (int i = 0; i < Stamens; ++i)
            _stamens[i] = Child(_stem, "stamen_stem_" + (i + 1));
        for (int i = 0; i < Leaves; ++i)
            _leaves[i] = Child(_stem, "leaf_" + (i + 1));
        for (int i = 0; i < PetalPairs; ++i)
        {
            _petals[i * 2] = Child(_stem, "upper_petal_" + (i + 1));
            _petals[i * 2 + 1] = Child(_stem, "lower_petal_" + (i + 1));
        }
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        var plant = (AechorPlant)entity;
        bool isHurt = plant.HurtTime > 0;
        float sway = Mth.Sin(ageInTicks) * (isHurt ? 0.45f : plant.IsAlert ? 0.25f : 0.125f) - (isHurt ? 0.125f : 0.0f);
        float bloom = isHurt || plant.IsAlert ? Bloom + Mth.Sin(ageInTicks + 2.0f) * ExcitedBloom : Bloom;
        float turn = headPitch * Mth.DegToRad;
        _head.YRot = turn;
        _head.Y = bloom + sway * 2.0f;
        _stem.YRot = turn;
        _stem.Y = bloom * 0.5f;
        for (int i = 0; i < Stamens; ++i)
            Pose(_stamens[i], 0.2f + i / 15.0f + sway * 0.4f, turn + 0.1f + MathF.Tau / Stamens * i, _head.Y);
        for (int i = 0; i < Leaves; ++i)
        {
            bool isUpper = i % 2 == 0;
            Pose(_leaves[i], (isUpper ? 0.1f : 0.2f) + sway * 0.75f, turn + LeafStep * (i + 0.5f), bloom);
            Pose(_petals[i], (isUpper ? -0.25f : -0.4125f) + sway, turn + LeafStep * i, bloom);
        }
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        Young = false;
        base.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
    }

    private static void Pose(ModelPart part, float pitch, float turn, float y)
    {
        part.XRot = pitch;
        part.YRot = turn;
        part.Y = y;
    }
}
