using ArcAether.Ground;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;
using ArcAether.Feats;

namespace ArcAether.Materials;

public class GroundChangingItem : Item
{
    private const float PitchSpread = 0.4f;
    private const float Range = 16.0f;

    private readonly GroundChanges _changes;
    private readonly SoundEvent _sound;
    private readonly float _volume;
    private readonly float _pitch;

    internal GroundChangingItem(GroundChanges changes, SoundEvent sound, float volume, float pitch)
    {
        _changes = changes;
        _sound = sound;
        _volume = volume;
        _pitch = pitch;
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) =>
        tooltipData.EInteractionResult == InteractionResult.Success ? StringId.TooltipsUse : null;

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!player.MayUseItemAt(pos, direction, held))
            return InteractionResult.Pass;
        GroundChange change = _changes.Find(level, pos);
        if (change == null)
            return InteractionResult.Pass;
        if (simulate)
            return InteractionResult.Success;
        level.PlaySound(player, pos, _sound, SoundSource.Blocks, _volume,
            _pitch + (level.Random.NextFloat() - level.Random.NextFloat()) * PitchSpread, Range);
        if (level.IsClientSide)
            return InteractionResult.Success;
        change.Make(level, pos);
        GardenFeats.Note(level, player, pos);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        return InteractionResult.Success;
    }

    internal bool Change(Level level, BlockPos pos)
    {
        GroundChange change = _changes.Find(level, pos);
        change?.Make(level, pos);
        return change != null;
    }
}
