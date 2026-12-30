using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Items;

namespace ArcAether.Buckets;

internal sealed class FilledSkyrootBucketDispensing : FilledBucketDispenseBehavior
{
    public override ItemInstance Execute(BlockSource source, ItemInstance item,
        ref DefaultDispenseItemBehaviorOutcome outcome) =>
        SkyrootBuckets.Refit(base.Execute(source, item, ref outcome));
}
