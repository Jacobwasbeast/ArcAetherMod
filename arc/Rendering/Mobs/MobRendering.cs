using Arc.Api.Client.Item;
using Arc.Api.Client.Particles;
using Arc.Api.Client.Rendering;
using ArcAether.Building;
using ArcAether.Mobs;
using ArcAether.Mobs.Animals;
using ArcAether.Mobs.Moas;
using ArcAether.Mobs.Monsters;
using ArcAether.Mobs.Monsters.Bosses;
using ArcAether.Mobs.Monsters.Dungeons;
using ArcAether.Mobs.Monsters.Valkyries;
using ArcAether.Rendering.Bosses;
using ArcAether.Rendering.Particles;
using ArcAether.Weapons.CloudStaff;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Models.Animals;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcAether.Rendering.Mobs;

internal static class MobRendering
{
    private const float LargeShadow = 0.7f;
    private const float ValkyrieShadow = 0.3f;
    private const float MimicShadow = 1.0f;
    private const float MinionShadow = 0.25f;
    private const float SpiritSize = 2.25f;
    private const float SpiritDrop = 0.85f;
    private const float FireMinionDrop = 0.35f;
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
        Add(AetherAnimals.Moa, dispatcher => new MoaRenderer(dispatcher));
        Add(AetherMonsters.AechorPlant, dispatcher => new AechorPlantRenderer(dispatcher));
        Add(AetherMonsters.Cockatrice, dispatcher => new CockatriceRenderer(dispatcher));
        Add(AetherMonsters.BlueSwet, dispatcher => new SwetRenderer(dispatcher, "swet/swet_blue"));
        Add(AetherMonsters.GoldenSwet, dispatcher => new SwetRenderer(dispatcher, "swet/swet_golden"));
        Add(AetherMonsters.Whirlwind, dispatcher => new UnseenRenderer(dispatcher));
        Add(AetherMonsters.EvilWhirlwind, dispatcher => new UnseenRenderer(dispatcher));
        Add(CloudStaffs.MinionKind, dispatcher => new CreatureRenderer(dispatcher, new CloudMinionModel(), MinionShadow,
            new ResourceLocation(AetherMod.Id, "entity/miscellaneous/cloud_minion/cloud_minion")));
        Add(AetherMonsters.Zephyr, dispatcher => new ZephyrRenderer(dispatcher));
        RegisterDungeonMobs();
        ParticleFactoryRegistry.Instance.Register(AetherMonsters.ZephyrSnowflake, new ZephyrSnowflakeProvider());
        ParticleFactoryRegistry.Instance.Register(AetherMonsters.WhirlwindSpeck, new WhirlwindSpeckProvider());
        ParticleFactoryRegistry.Instance.Register(AetherMonsters.EvilWhirlwindSpeck, new WhirlwindSpeckProvider());
        RegisterMoaDetails();
    }

    private static void AddValkyrie(MobKind kind, string texture) => Add(kind, dispatcher =>
    {
        var renderer = new CreatureRenderer(dispatcher, new ValkyrieModel(), ValkyrieShadow, texture);
        renderer.AddLayer(new WingsLayer(renderer, new ValkyrieWingsModel(), texture));
        return renderer;
    });

    private static void RegisterDungeonMobs()
    {
        Add(DungeonMonsters.Mimic, dispatcher => new CreatureRenderer(dispatcher, new MimicModel(), MimicShadow,
            "mimic/normal"));
        Add(DungeonMonsters.Sentry, dispatcher => new SentryRenderer(dispatcher));
        Add(DungeonBosses.Slider, dispatcher => new SliderRenderer(dispatcher));
        AddValkyrie(ValkyrieKinds.Valkyrie, "valkyrie/valkyrie");
        AddValkyrie(DungeonBosses.ValkyrieQueen, "valkyrie_queen/valkyrie_queen");
        Add(DungeonBosses.SunSpirit, dispatcher => new SunSpiritRenderer(dispatcher, SpiritSize, SpiritDrop,
            entity => ((SunSpirit)entity).IsFrozen));
        Add(DungeonMonsters.FireMinion, dispatcher => new SunSpiritRenderer(dispatcher, 1.0f, FireMinionDrop,
            entity => ((FireMinion)entity).IsFrozen));
        ParticleFactoryRegistry.Instance.Register(DungeonMonsters.SentryChips,
            new BlockChipsProvider(AetherMasonry.SentryStone));
    }

    private static void RegisterMoaDetails()
    {
        foreach (MoaBreed breed in MoaBreeds.All)
        {
            ItemIcons.Register(breed.Egg, new MoaEggIcons());
            ColorProviderRegistry.Item.Register((stack, tint) => breed.Shell, breed.Egg);
        }
        PickItemRegistry.RegisterForEntities((player, hit) => new ItemInstance(((Moa)hit.Entity).Breed.Egg),
            AetherRegistry.Id("moa"));
        HudLayerRegistry.AttachAfter(VanillaHudLayers.Hotbar, AetherRegistry.Id("moa_jumps"), MoaJumps.Draw);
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
        renderer.AddLayer(new WingsLayer(renderer, new WingsModel(name + "_wings"), texture + "_wings"));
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
