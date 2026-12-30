using ArcAether.Mobs.Goals;
using ArcAether.Mobs.Mounts;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcAether.Mobs.Animals;

public sealed class Phyg : WingedAnimal
{
    private const double Health = 10.0;
    private const double WalkSpeed = 0.25;
    private const float Sight = 6.0f;

    private static readonly Bait s_bait = new("phyg");

    public Phyg(Level level) : base(level)
    {
    }

    internal override MobKind Kind => AetherAnimals.Phyg;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new PanicGoal(this, 1.25), true);
        GoalSelector.AddGoal(3, new BreedGoal(this, 1.0), true);
        GoalSelector.AddGoal(4, new TemptGoal(this, 1.2, s_bait.Items, false), true);
        GoalSelector.AddGoal(5, new FollowParentGoal(this, 1.1), true);
        GoalSelector.AddGoal(6, new FallStrollGoal(this, 1.0), true);
        GoalSelector.AddGoal(7, new LookAtPlayerGoal(this, typeof(Player), Sight), true);
        GoalSelector.AddGoal(8, new RandomLookAroundGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(WalkSpeed);
    }

    public override bool IsFood(ItemInstance stack) => s_bait.Contains(stack);

    public override AgableMob GetBreedOffspring(AgableMob partner) => new Phyg(Level);
}
