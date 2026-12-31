using Arc.Api.Entity;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcAether.Mobs;

internal sealed class MobKind
{
    internal MobKind(string name, EntityTypeBase type, MobVoice voice)
    {
        Type = type;
        Voice = voice;
        GameType = type.GetGameType();
        Width = type.GetWidth();
        Height = type.GetHeight();
        Id = new ResourceLocation(AetherMod.Id, name);
        Loot = new ResourceLocation(AetherMod.Id, "entities/" + name);
        NameKey = "entity." + AetherMod.Id + "." + name;
    }

    internal EntityTypeBase Type { get; }
    internal ulong GameType { get; }
    internal float Width { get; }
    internal float Height { get; }
    internal ResourceLocation Id { get; }
    internal ResourceLocation Loot { get; }
    internal string NameKey { get; }

    internal MobVoice Voice { get; }
    internal Item Egg { get; set; }
    internal bool IsFallProof { get; private set; }

    internal MobKind MakeFallProof()
    {
        IsFallProof = true;
        return this;
    }
}
