using ConsolesForever.Sounds;

namespace ArcAether.Mobs;

internal sealed class MobVoice
{
    private const string Root = "entity.";

    internal SoundEvent Ambient { get; init; }
    internal SoundEvent Hurt { get; init; }
    internal SoundEvent Death { get; init; }
    internal SoundEvent Step { get; init; }
    internal SoundEvent Saddle { get; init; }

    internal static MobVoice Of(string mob) => new()
    {
        Ambient = Sound(mob, "ambient"), Hurt = Sound(mob, "hurt"), Death = Sound(mob, "death")
    };

    internal static MobVoice OfQuiet(string mob) => new() { Hurt = Sound(mob, "hurt"), Death = Sound(mob, "death") };

    internal static MobVoice OfWalker(string mob) => new()
    {
        Ambient = Sound(mob, "ambient"), Hurt = Sound(mob, "hurt"), Death = Sound(mob, "death"),
        Step = Sound(mob, "step")
    };

    internal static MobVoice OfMount(string mob) => new()
    {
        Ambient = Sound(mob, "ambient"), Hurt = Sound(mob, "hurt"), Death = Sound(mob, "death"),
        Step = Sound(mob, "step"), Saddle = Sound(mob, "saddle")
    };

    internal static SoundEvent Sound(string mob, string name) => AetherRegistry.AddSound(Root + mob + "." + name);
}
