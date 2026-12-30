using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcAether.Accessories;

internal static class GloveWashing
{
    internal static bool Dip(CauldronBlock block, Level level, BlockPos pos, BlockState state, ItemInstance gloves)
    {
        int water = state.GetValue(CauldronBlock.Level);
        if (water == 0 || gloves.GetItem() is not GlovesItem { IsDyeable: true } ||
            level.GetBlockEntity(pos) is not CauldronBlockEntity cauldron || cauldron.PotionId.Length > 0)
            return false;
        if (!cauldron.HasCustomColor && !GlovesItem.IsDyed(gloves))
            return false;
        if (cauldron.HasCustomColor)
            GlovesItem.SetColour(gloves, cauldron.CustomColor);
        else
            GlovesItem.ClearColour(gloves);
        block.SpawnCauldronEvent(level, state, pos,
            cauldron.HasCustomColor ? LevelEvent.CauldronDyeArmor : LevelEvent.CauldronCleanArmor);
        block.SetWaterLevel(level, pos, state, water - 1);
        if (water > 1)
            return true;
        cauldron.SetPotionId("");
        cauldron.SetCustomColor(0);
        return true;
    }
}
