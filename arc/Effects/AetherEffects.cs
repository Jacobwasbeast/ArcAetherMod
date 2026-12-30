using Arc.Api.Registries;
using ConsolesForever.Core;
using ConsolesForever.Entities.Effects;

namespace ArcAether.Effects;

internal static class AetherEffects
{
    internal static MobEffect Inebriation { get; private set; }

    internal static MobEffect Remedy { get; private set; }

    internal static void Register()
    {
        InebriationEffect.RegisterStagger();
        Inebriation = Add("inebriation", new InebriationEffect());
        Remedy = Add("remedy", new RemedyEffect());
    }

    private static MobEffect Add(string name, MobEffect effect) =>
        Registry.Register(Registry.StatusEffects, AetherMod.Id + ":" + name, effect);
}
