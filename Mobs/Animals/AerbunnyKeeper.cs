using System;
using Arc.Api.Attachments;
using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Nbt;

namespace ArcAether.Mobs.Animals;

internal static class AerbunnyKeeper
{
    private const string Saved = "Aerbunny";

    private static AttachmentType<CarriedAerbunny> s_kept;

    internal static Identifier PuffChannel { get; } = AetherRegistry.Id("aerbunny_puff");

    internal static void Register()
    {
        s_kept = AttachmentRegistry.Create<CarriedAerbunny>(AetherRegistry.Id("mounted_aerbunny"))
            .Persistent((tag, kept) => tag.Put(Saved, kept.Save()),
                tag => new CarriedAerbunny(tag.GetCompound(Saved))).Register();
        ServerPlayNetworking.RegisterGlobalReceiver(PuffChannel, (_, player, _, _, _) => Find(player)?.Puff());
        ServerPlayConnectionEvents.Disconnect.Register((handler, _) => PutAway(handler.Player));
        ServerPlayConnectionEvents.Join.Register((handler, _, _) => TakeOut(handler.Player));
    }

    internal static Aerbunny Find(Player wearer)
    {
        foreach (WeakReference<Entity> passenger in wearer.GetPassengers())
        {
            if (passenger.TryGetTarget(out Entity entity) && entity is Aerbunny aerbunny)
                return aerbunny;
        }

        return null;
    }

    internal static void Keep(Player wearer, Aerbunny aerbunny) =>
        wearer.Attachments().Set(s_kept, new CarriedAerbunny(aerbunny));

    internal static void Release(Player wearer) => wearer.Attachments().Remove(s_kept);

    private static void PutAway(Player player)
    {
        if (Find(player) is not { } aerbunny)
            return;
        var saved = new CarriedAerbunny(new CarriedAerbunny(aerbunny).Save());
        aerbunny.StopRiding();
        aerbunny.Remove();
        player.Attachments().Set(s_kept, saved);
    }

    private static void TakeOut(Player player)
    {
        if (!player.Attachments().Has(s_kept))
            return;
        CompoundTag tag = player.Attachments().Get(s_kept).Save();
        Release(player);
        if (EntityIO.NewEntity(tag, player.Level) is not Aerbunny aerbunny)
            return;
        aerbunny.SetPos(player.X, player.Y, player.Z);
        aerbunny.StartRiding(player, true);
        if (!player.Level.AddEntity(aerbunny))
            aerbunny.StopRiding();
    }
}
