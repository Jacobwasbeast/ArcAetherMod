using System.Collections.Generic;
using ArcAether.Mobs.Moas;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class MoaRenderer : CreatureRenderer
{
    private const float Shadow = 0.7f;
    private const float GrownScale = 1.8f;
    private const float SittingDrop = 0.5f;
    private const string MosName = "Mos";
    private const string RaptorName = "Raptor__";

    private readonly Dictionary<MoaBreed, ResourceLocation> _coats = new();
    private readonly ResourceLocation _mos = MobTextures.Find("moa/mos");
    private readonly ResourceLocation _raptor = MobTextures.Find("moa/raptor");

    internal MoaRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new MoaModel("moa"), Shadow,
        MoaBreeds.All[0].Coat)
    {
        foreach (MoaBreed breed in MoaBreeds.All)
            _coats[breed] = MobTextures.Find(breed.Coat);
        AddLayer(new MoaSaddleLayer(this));
    }

    public override ResourceLocation GetTextureLocation(Entity entity)
    {
        var moa = (Moa)entity;
        string name = moa.HasCustomName() ? moa.GetCustomName() : null;
        if (name == MosName)
            return _mos;
        return name == RaptorName && moa.Breed == MoaBreeds.All[0] ? _raptor : _coats[moa.Breed];
    }

    public override void Scale(LivingEntity entity, float partialTicks)
    {
        if (!entity.IsBaby())
            GlStateManager.Scalef(GrownScale, GrownScale, GrownScale);
        if (((Moa)entity).IsSitting)
            GlStateManager.Translatef(0.0f, SittingDrop, 0.0f);
    }

    public override float GetBob(LivingEntity entity, float partialTicks) => ((Moa)entity).Wings.GetAngle(partialTicks);
}
