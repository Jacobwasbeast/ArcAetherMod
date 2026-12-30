using ArcAether.Buckets;
using ArcAether.Mobs.Goals;
using ArcAether.Mobs.Mounts;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcAether.Mobs.Animals;

public sealed class FlyingCow : WingedAnimal
{
    private const double Health = 10.0;
    private const double WalkSpeed = 0.2;
    private const float Sight = 6.0f;
    private const float RiddenPace = 0.75f;
    private const float GrownEyes = 1.3f;

    private static readonly Bait s_bait = new("flying_cow");

    public FlyingCow(Level level) : base(level)
    {
    }

    internal override MobKind Kind => AetherAnimals.FlyingCow;

    protected override float RiddenSpeed => Pace * RiddenPace;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new PanicGoal(this, 2.0), true);
        GoalSelector.AddGoal(2, new BreedGoal(this, 1.0), true);
        GoalSelector.AddGoal(3, new TemptGoal(this, 1.25, s_bait.Items, false), true);
        GoalSelector.AddGoal(4, new FollowParentGoal(this, 1.25), true);
        GoalSelector.AddGoal(5, new FallStrollGoal(this, 1.0), true);
        GoalSelector.AddGoal(6, new LookAtPlayerGoal(this, typeof(Player), Sight), true);
        GoalSelector.AddGoal(7, new RandomLookAroundGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(WalkSpeed);
    }

    public override bool IsFood(ItemInstance stack) => s_bait.Contains(stack);

    public override AgableMob GetBreedOffspring(AgableMob partner) => new FlyingCow(Level);

    public override float GetEyeHeight() => IsBaby() ? BbHeight : GrownEyes;

    public override float GetSoundVolume() => 0.4f;

    public override bool MobInteract(Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() != Items.Bucket || IsBaby())
            return base.MobInteract(player, hand);
        PlaySound(AetherAnimals.Milk, 1.0f, 1.0f);
        held.Shrink(1);
        var milk = new ItemInstance(Items.MilkBucket);
        if (held.IsEmpty())
            player.SetItemInHand(hand, milk);
        else if (!player.Inventory.Add(milk))
            player.Drop(milk, false);
        return true;
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder holder) =>
        (holder.ItemInstance.GetItem() == Items.Bucket && !IsBaby()) || AnimalBuckets.CanMilk(this, holder.ItemInstance)
            ? StringId.TooltipsMilk
            : base.GetInteractTooltip(holder);
}
