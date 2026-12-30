using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal class CreatureRenderer : MobRenderer
{
    private readonly ResourceLocation _texture;

    internal CreatureRenderer(EntityRenderDispatcher dispatcher, Model model, float shadow, string texture) :
        base(dispatcher, model, shadow)
    {
        _texture = MobTextures.Find(texture);
    }

    public override ResourceLocation GetTextureLocation(Entity entity) => _texture;
}
