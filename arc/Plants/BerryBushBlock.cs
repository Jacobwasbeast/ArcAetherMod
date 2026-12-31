using ArcAether.Food;
using ArcAether.Ground;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Plants;

public sealed class BerryBushBlock : BerryPlantBlock
{
    private const int ExtraBerryOdds = 2;

    private static readonly AABB s_bush = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 1.0, 1.0);

    internal BerryBushBlock() : base(s_bush)
    {
    }

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) => s_bush;

    public override void PlayerDestroy(Level level, Player player, BlockPos pos, BlockState state,
        BlockEntity blockEntity, ItemInstance tool)
    {
        base.PlayerDestroy(level, player, pos, state, blockEntity, tool);
        if (EnchantmentHelper.GetItemEnchantmentLevel(Enchantments.SilkTouch, tool) != 0)
            return;
        if (level.GetBlock(pos.Below()) == AetherGround.EnchantedGrass && level.Random.NextInt(ExtraBerryOdds) == 0)
            PopResource(level, pos, new ItemInstance(AetherFoods.BlueBerry));
        LeaveStem(level, pos, state);
    }

    public override void CheckAlive(Level level, BlockPos pos, BlockState state)
    {
        base.CheckAlive(level, pos, state);
        if (level.GetBlock(pos) != this)
            PopResource(level, pos, new ItemInstance(AetherPlants.BerryBushStem));
    }

    public override void WasExploded(Level level, BlockPos pos, Explosion explosion) =>
        LeaveStem(level, pos, DefaultBlockState);

    private static void LeaveStem(Level level, BlockPos pos, BlockState state)
    {
        BlockState stem = AetherPlants.BerryBushStem.Matching(state);
        if (AetherPlants.BerryBushStem.CanSurvive(level, pos, stem))
            level.SetBlockAndUpdate(pos, stem);
    }
}
