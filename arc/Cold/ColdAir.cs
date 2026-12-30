using System;
using Arc.Api.Event.Player;
using ArcAether.Terrain;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcAether.Cold;

internal static class ColdAir
{
    private const int Puffs = 10;
    private const float Range = 16.0f;
    private const string BannedKey = "aether.banned_item";

    internal static void Register()
    {
        ColdRules.Register();
        UseBlockCallback.Event.Register(Use);
    }

    internal static void Settle(ServerLevel level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (ColdRules.IsBanned(state.GetBlock(), level.GetBlockState(pos.Below())))
        {
            level.RemoveBlock(pos);
            state.GetBlock().SpawnResources(level, pos, state, 0);
            Hiss(level, pos);
            return;
        }

        BlockState changed = ColdRules.Change(state);
        if (changed == state)
            return;
        level.SetBlockAndUpdate(pos, changed);
        Hiss(level, pos);
    }

    private static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        if (!AetherWorld.IsAether(level))
            return InteractionResult.Pass;
        ItemInstance held = player.GetItemInHand(hand);
        if (held.IsEmpty() || !ColdRules.IsBanned(held.GetItem(), level.GetBlockState(hit.AsBlockPos)))
            return InteractionResult.Pass;
        if (level is ServerLevel server)
        {
            Hiss(server, hit.AsBlockPos);
            player.DisplayClientMessage(L10N.GetJavaString(BannedKey).Replace("%s", held.GetHoverName()), true);
        }

        return InteractionResult.Success;
    }

    private static void Hiss(ServerLevel level, BlockPos pos)
    {
        level.SendParticles(ParticleType.ParticleLargeSmoke, false, pos.X + 0.5, pos.Y + 1.0, pos.Z + 0.5, Puffs,
            0.0, 0.0, 0.0, 0.0, Array.Empty<int>());
        level.PlaySound(null, pos, SoundEvents.FireExtinguish, SoundSource.Players, 1.0f, 1.0f, Range);
    }
}
