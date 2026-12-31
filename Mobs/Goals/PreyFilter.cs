using System;
using ConsolesForever.Entities;

namespace ArcAether.Mobs.Goals;

internal sealed class PreyFilter : ConsolesForever.Util.Predicate<Entity>
{
    private readonly Func<Entity, bool> _isPrey;

    internal PreyFilter(Func<Entity, bool> isPrey) => _isPrey = isPrey;

    public override bool Apply(Entity input) => _isPrey(input);
}
