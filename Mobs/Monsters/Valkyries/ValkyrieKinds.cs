using Arc.Api.Entity;
using ConsolesForever.Sounds;

namespace ArcAether.Mobs.Monsters.Valkyries;

internal static class ValkyrieKinds
{
    internal const float Width = 0.8f;
    internal const float Height = 1.95f;

    internal static MobKind Valkyrie { get; private set; }

    internal static SoundEvent ValkyrieInteract { get; private set; }

    internal static void Register()
    {
        ValkyrieInteract = MobVoice.Sound("valkyrie", "interact");
        Valkyrie = MobRegistry.Add("valkyrie",
            MobRegistry.Build<Valkyrie>(SpawnGroup.Monster, (type, level) => new Valkyrie(level), Width, Height),
            MobVoice.OfQuiet("valkyrie"), 0xF9F5E3, 0xF2D200);
        Valkyries.Valkyrie.DefineData();
    }
}
