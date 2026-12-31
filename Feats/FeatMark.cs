using System.Collections.Generic;
using Arc.Api.Achievements;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;
using ConsolesForever.Stats;

namespace ArcAether.Feats;

internal sealed class FeatMark
{
    private static readonly List<FeatMark> s_all = new();

    private readonly Stat _stat;

    internal FeatMark(string name, Stat stat)
    {
        Name = name;
        _stat = stat;
        Index = s_all.Count;
        s_all.Add(this);
    }

    internal static IReadOnlyList<FeatMark> All => s_all;

    internal string Name { get; }

    internal int Index { get; }

    internal bool Give(Player player)
    {
        if (player is not ServerPlayer server || server.HasDisconnected() || !FeatLog.Of(server).Add(this))
            return false;
        ArcAchievements.Award(server, _stat);
        return true;
    }
}
