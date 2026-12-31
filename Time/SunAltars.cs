using Arc.Api.BlockEntities;
using Arc.Api.Networking;
using Arc.Api.ObjectBuilder;
using Arc.Api.Util;
using ArcAether.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcAether.Time;

internal static class SunAltars
{
    private const string Name = "sun_altar";
    private const float Hardness = 2.0f;
    private const string PowerlessKey = "aether.sun_altar.no_power";
    private const string RefusedKey = "aether.sun_altar.in_control";

    internal static BlockEntityType<SunAltarBlockEntity> EntityType { get; private set; }

    internal static Identifier OpenChannel { get; } = AetherRegistry.Id("open_sun_altar");

    internal static Identifier TurnChannel { get; } = AetherRegistry.Id("update_sun_altar");

    internal static void Register()
    {
        var block = new SunAltarBlock();
        BuildingBlocks.Add(Name, block, new BlockItem(block).FireResistant(),
            ArcBlockSettings.Of(Material.Metal, MaterialColor.Nether).Strength(Hardness).Sounds(SoundType.Metal),
            AetherShelves.FunctionalBlocks);
        EntityType = AetherRegistry.AddType(Name, () => new SunAltarBlockEntity(), block);
        ServerPlayNetworking.RegisterGlobalReceiver(TurnChannel, (_, player, _, buffer, _) =>
            Turn(player, buffer.ReadBlockPos(), buffer.ReadVarInt()));
    }

    internal static void Open(ServerPlayer player, SunAltarBlockEntity altar)
    {
        AetherClock clock = AetherClocks.Find(player.Level);
        if (clock == null || clock.IsEternalDay)
        {
            player.DisplayClientMessage(L10N.GetJavaString(clock == null ? PowerlessKey : RefusedKey), true);
            return;
        }

        ServerPlayNetworking.Send(player, OpenChannel,
            PacketByteBufs.Create().WriteBlockPos(altar.Pos).WriteString(altar.GetName()));
    }

    private static void Turn(ServerPlayer player, BlockPos pos, int time)
    {
        if (player.Level is not ServerLevel level || AetherClocks.Find(level) is not { IsEternalDay: false } clock ||
            !player.ReachesMenu(pos) || level.GetBlockEntity(pos) is not SunAltarBlockEntity)
            return;
        clock.SetTimeOfDay(time);
        AetherClocks.Share(level, clock);
    }
}
