using Arc.Api.Client.Rendering;
using ArcAether.Mobs;
using ArcAether.Mobs.Animals;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Models.Animals;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Core;

namespace ArcAether.Rendering.Mobs;

internal static class MobRendering
{
    private const float LargeShadow = 0.7f;
    private const float SaddleGrowth = 0.5f;

    private delegate EntityRenderer RendererMaker(EntityRenderDispatcher dispatcher);

    internal static void Register()
    {
        Add(AetherAnimals.Phyg, MakePhyg);
        Add(AetherAnimals.FlyingCow, dispatcher => MakeWinged(dispatcher, "flying_cow", new CowModel(),
            new CowModel(), MobTextures.Find("flying_cow/flying_cow_saddle")));
        Add(AetherAnimals.Sheepuff, MakeSheepuff);
        Add(AetherAnimals.Aerbunny, dispatcher => new AerbunnyRenderer(dispatcher));
        Add(AetherAnimals.Aerwhale, dispatcher => new AerwhaleRenderer(dispatcher));
    }

    private static EntityRenderer MakePhyg(EntityRenderDispatcher dispatcher)
    {
        CreatureRenderer renderer = MakeWinged(dispatcher, "phyg", new PigModel(), new PigModel(SaddleGrowth),
            new ResourceLocation(TextureName.MobSaddle));
        renderer.AddLayer(new HaloLayer(renderer));
        return renderer;
    }

    private static CreatureRenderer MakeWinged(EntityRenderDispatcher dispatcher, string name, Model model,
        Model saddle, ResourceLocation saddleTexture)
    {
        string texture = name + "/" + name;
        var renderer = new CreatureRenderer(dispatcher, model, LargeShadow, texture);
        renderer.AddLayer(new WingsLayer(renderer, name + "_wings", texture + "_wings"));
        renderer.AddLayer(new SaddleLayer(renderer, saddle, saddleTexture));
        return renderer;
    }

    private static EntityRenderer MakeSheepuff(EntityRenderDispatcher dispatcher)
    {
        var renderer = new CreatureRenderer(dispatcher, new GrazingModel("sheepuff"), LargeShadow,
            "sheepuff/sheepuff");
        renderer.AddLayer(new FleeceLayer(renderer));
        return renderer;
    }

    private static void Add(MobKind kind, RendererMaker make) =>
        EntityRendererRegistry.Instance.Register(kind.Type, (dispatcher, context) => make(dispatcher));
}
