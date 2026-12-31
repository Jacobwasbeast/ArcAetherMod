using Arc.Api.Event.Lifecycle;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Server.Levels;

namespace ArcAether.Plants;

internal static class BerryForagers
{
    private const int BeePriority = 7;
    private const int FoxPriority = 10;

    internal static void Register() => ServerEntityEvents.EntityLoad.Register(Teach);

    private static void Teach(Entity entity, ServerLevel level)
    {
        if (entity is Bee bee)
            bee.GoalSelector.AddGoal(BeePriority, new BeeGrowBerriesGoal(bee), true);
        else if (entity is Fox fox)
            fox.GoalSelector.AddGoal(FoxPriority, new FoxPickBerriesGoal(fox), true);
    }
}
