using System;
using Arc.Api.Attachments;
using ArcCurios;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcAether.Armour;

internal static class PhoenixCooling
{
    private const int TicksPerStep = 15;
    private const int Steps = 20;
    private const float HissVolume = 0.5f;
    private const float HissPitch = 2.6f;
    private const float HissRange = 16.0f;
    private const int SmokeCount = 8;
    private const double SmokeSpread = 0.3;

    private static AttachmentType<int> s_steps;

    internal static void Register() =>
        s_steps = AttachmentRegistry.Create<int>(AetherRegistry.Id("phoenix_cooling")).Register();

    internal static void Tick(Player player)
    {
        if (!player.IsInWaterRainOrBubble() || !WornArmour.HasAny(player, ArmourMetal.Phoenix))
        {
            if (player.Attachments().Has(s_steps))
                player.Attachments().Set(s_steps, 0);
            return;
        }

        if (player.Level.GetGameTime() % TicksPerStep != 0)
            return;
        int steps = player.Attachments().Has(s_steps) ? player.Attachments().Get(s_steps) + 1 : 1;
        player.Attachments().Set(s_steps, steps);
        Hiss(player);
        if (steps >= Steps)
            Harden(player);
    }

    private static void Hiss(Player player)
    {
        player.Level.PlaySound(null, new BlockPos(player), SoundEvents.LavaExtinguish, SoundSource.Blocks, HissVolume,
            HissPitch, HissRange);
        player.Level.SendParticles(ParticleType.ParticleLargeSmoke, player.X, player.Y + 1.0, player.Z, SmokeCount,
            SmokeSpread, 0.0, SmokeSpread, 0.0, Array.Empty<int>());
    }

    private static void Harden(Player player)
    {
        foreach (EquipmentSlot slot in ArmourMetal.Phoenix.Slots)
        {
            ItemInstance worn = player.GetItemSlot(slot);
            if (!WornArmour.Is(worn, ArmourMetal.Phoenix))
                continue;
            player.SetItemSlot(slot, Copy(worn, AetherArmour.Get(ArmourMetal.Obsidian, slot)));
        }

        HardenGloves(player);
    }

    private static void HardenGloves(Player player)
    {
        CurioInventory worn = Curios.Of(player);
        for (int slot = 0; slot < worn.Size; ++slot)
            if (worn.GetItem((uint)slot).GetItem() == ArmourMetal.Phoenix.Gloves)
                worn.SetItem((uint)slot, Copy(worn.GetItem((uint)slot), ArmourMetal.Obsidian.Gloves));
    }

    private static ItemInstance Copy(ItemInstance worn, Item hardened)
    {
        var copy = new ItemInstance(hardened, 1, worn.AuxValue);
        if (worn.HasTag())
            copy.SetTag((CompoundTag)worn.Tag.Copy());
        return copy;
    }
}
