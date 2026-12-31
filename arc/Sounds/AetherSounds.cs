using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Network.Packets.Clientbound.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;

namespace ArcAether.Sounds;

internal static class AetherSounds
{
    private const float Range = 16.0f;
    private const float Ambience = 0.25f;

    internal static SoundEvent KnifeThrow { get; private set; }

    internal static SoundEvent HammerThrow { get; private set; }

    internal static SoundEvent DartShoot { get; private set; }

    internal static SoundEvent DartHit { get; private set; }

    internal static SoundEvent SwetBallUse { get; private set; }

    internal static SoundEvent FeatChime { get; private set; }

    internal static SoundEvent BronzeChime { get; private set; }

    internal static SoundEvent SilverChime { get; private set; }

    internal static SoundEvent GoldChime { get; private set; }

    internal static void Register()
    {
        KnifeThrow = AetherRegistry.AddSound("item.lightning_knife.shoot");
        HammerThrow = AetherRegistry.AddSound("item.hammer_of_kingbdogz.shoot");
        DartShoot = AetherRegistry.AddSound("item.dart_shooter.shoot");
        SwetBallUse = AetherRegistry.AddSound("item.swet_ball.use");
        DartHit = AetherRegistry.AddSound("entity.dart.hit");
        FeatChime = AetherRegistry.AddSound("ui.toast.aether_general");
        BronzeChime = AetherRegistry.AddSound("ui.toast.aether_bronze");
        SilverChime = AetherRegistry.AddSound("ui.toast.aether_silver");
        GoldChime = AetherRegistry.AddSound("ui.toast.aether_gold");
    }

    internal static void PlayThrow(Level level, Player player, SoundEvent sound) => level.PlaySound(player, player.X,
        player.Y, player.Z, sound, SoundSource.Players, 1.0f, 1.0f / (level.Random.NextFloat() * 0.4f + 0.8f), Range);

    internal static void PlayTo(ServerPlayer player, SoundEvent sound) => player.Connection.Send(
        new ClientboundSoundPacket(sound, Ambience, player.Level.Random.NextFloat() * 0.4f + 0.8f));
}
