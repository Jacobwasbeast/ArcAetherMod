using System.Collections.Generic;
using ArcAether.Mobs.Moas;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class MoaSaddleLayer : SaddleLayer
{
    private readonly Dictionary<MoaBreed, ResourceLocation> _textures = new();

    internal MoaSaddleLayer(CreatureRenderer renderer) : base(renderer, new MoaModel("moa_saddle"), null)
    {
        foreach (MoaBreed breed in MoaBreeds.All)
            _textures[breed] = MobTextures.Find(breed.Saddle);
    }

    protected override ResourceLocation GetTexture(LivingEntity entity) => _textures[((Moa)entity).Breed];
}
