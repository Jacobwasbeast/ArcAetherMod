using Arc.Api.Tags;
using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Dungeons.Templates;

internal sealed class SoilSeep : BlockChange
{
    private static readonly Tag<Block> s_holystone = TagRegistry.Block(AetherRegistry.Id("holystone"));

    private SoilSeep()
    {
    }

    internal static SoilSeep Rule { get; } = new();

    internal override BlockState Change(Level level, TemplateSpot spot, BlockPos pos, BlockState state)
    {
        if (state.GetBlock() != AetherGround.Dirt)
            return state;
        BlockPos below = pos.Below();
        if (s_holystone.Contains(level.GetBlockState(below).GetBlock()) &&
            new Random(Mth.GetSeed(below.X, below.Y, below.Z)).NextBoolean())
            level.SetBlock(below, AetherGround.Dirt.DefaultBlockState, Block.UpdateClients, false);
        return state;
    }
}
