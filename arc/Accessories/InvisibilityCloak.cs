using Arc.Api.Attachments;
using Arc.Api.Networking;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcAether.Mobs;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Players;

namespace ArcAether.Accessories;

internal static class InvisibilityCloak
{
    private const int RevealedTicks = 50;
    private const string OffTag = "Off";

    private static AttachmentType<bool> s_isOff;
    private static AttachmentType<bool> s_isHidden;
    private static AttachmentType<long> s_revealedUntil;

    internal static Identifier ToggleChannel { get; } = AetherRegistry.Id("toggle_cloak");

    internal static void Register()
    {
        s_isOff = AttachmentRegistry.Create<bool>(AetherRegistry.Id("cloak_off"))
            .Persistent((tag, isOff) => tag.PutBoolean(OffTag, isOff), tag => tag.GetBoolean(OffTag)).CopyOnDeath()
            .Synced((buffer, isOff) => buffer.WriteBoolean(isOff), buffer => buffer.ReadBoolean()).Register();
        s_isHidden = AttachmentRegistry.Create<bool>(AetherRegistry.Id("cloak_hidden")).Register();
        s_revealedUntil = AttachmentRegistry.Create<long>(AetherRegistry.Id("cloak_revealed")).Register();
        ServerPlayNetworking.RegisterGlobalReceiver(ToggleChannel, (server, player, handler, buffer, sender) =>
            player.Attachments().Set(s_isOff, !IsOff(player)));
    }

    internal static bool IsWorn(Player player) =>
        !WornAccessories.Find(player, AetherAccessories.InvisibilityCloak).IsEmpty();

    internal static bool Hides(Player player) => IsWorn(player) && !IsOff(player);

    internal static bool HidesFrom(Player player, Entity looker) =>
        Hides(player) && !IsRevealed(player) && (looker == null ||
            !MobTag.IgnoresInvisibility.Contains(looker));

    internal static bool IsRevealed(Player player) => player.Attachments().Has(s_revealedUntil) &&
        player.Attachments().Get(s_revealedUntil) > player.Level.GetGameTime();

    internal static void Reveal(LivingEntity victim, DamageSource source)
    {
        if (source.GetEntity() is Player attacker && IsWorn(attacker))
            attacker.Attachments().Set(s_revealedUntil, attacker.Level.GetGameTime() + RevealedTicks);
    }

    internal static void Tick(Player player)
    {
        bool wasHidden = player.Attachments().Has(s_isHidden);
        if (Hides(player))
        {
            if (!player.IsInvisible())
                player.SetInvisible(true);
            if (!wasHidden)
                player.Attachments().Set(s_isHidden, true);
        }
        else if (wasHidden)
        {
            player.Attachments().Remove(s_isHidden);
            player.SetInvisible(false);
            player.UpdateEffectVisibility();
        }
    }

    private static bool IsOff(Player player) => player.Attachments().Has(s_isOff) && player.Attachments().Get(s_isOff);
}
