using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Entities;

namespace ArcAether.Mobs;

internal sealed class MobTag
{
    private readonly Tag<Identifier> _tag;

    private MobTag(string name) => _tag = TagRegistry.EntityType(AetherRegistry.Id(name));

    internal static MobTag Pigs { get; } = new("pigs");

    internal static MobTag NoSkyrootDoubles { get; } = new("no_skyroot_double_drops");

    internal static MobTag Unlaunchable { get; } = new("unlaunchable");

    internal static MobTag Unhookable { get; } = new("unhookable");

    internal static MobTag Deflectable { get; } = new("deflectable_projectiles");

    internal static MobTag Fiery { get; } = new("fire_mob");

    internal static MobTag IgnoresWhirlwinds { get; } = new("whirlwind_unaffected");

    internal static MobTag IgnoresInvisibility { get; } = new("ignore_invisibility");

    internal bool Contains(Entity entity) => _tag.Contains(new Identifier(entity.GetEncodeId()));
}
