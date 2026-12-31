using Arc.Api.Entity;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcAether.Mobs;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Sounds;

namespace ArcAether.Weapons.CloudStaff;

internal static class CloudStaffs
{
    private const string Minion = "cloud_minion";
    private const float MinionWidth = 0.75f;
    private const int ShotCooldown = 40;

    internal static MobKind MinionKind { get; private set; }

    internal static SoundEvent MinionShoot { get; private set; }

    internal static Identifier ShootChannel { get; } = AetherRegistry.Id("cloud_staff_shoot");

    internal static void Register()
    {
        MinionShoot = MobVoice.Sound(Minion, "shoot");
        MinionKind = MobRegistry.Add(Minion,
            MobRegistry.Build<CloudMinion>(SpawnGroup.Misc, (type, level) => new CloudMinion(level), MinionWidth,
                MinionWidth).DisableSaving(), new MobVoice());
        CloudMinion.DefineData();
        AetherRegistry.AddItem("cloud_staff", new CloudStaffItem(), AetherShelves.EquipmentAndUtilities);
        ServerPlayNetworking.RegisterGlobalReceiver(ShootChannel, (_, player, _, _, _) => Shoot(player));
    }

    internal static bool HasMinions(Player player)
    {
        foreach (Entity entity in player.Level.Entities)
        {
            if (entity is CloudMinion minion && minion.IsServing(player))
                return true;
        }

        return false;
    }

    internal static void Dismiss(Player player)
    {
        foreach (Entity entity in player.Level.Entities)
        {
            if (entity is CloudMinion minion && minion.IsServing(player))
                minion.Dismiss();
        }
    }

    private static void Shoot(Player player)
    {
        Item staff = player.GetMainHandItem().GetItem();
        if (staff is not CloudStaffItem || player.Field0x738.IsOnCooldown(staff) || !HasMinions(player))
            return;
        foreach (Entity entity in player.Level.Entities)
        {
            if (entity is CloudMinion minion && minion.IsServing(player))
                minion.IsAiming = true;
        }

        if (!player.Abilities.Instabuild)
            player.Field0x738.AddCooldown(staff, ShotCooldown);
    }
}
