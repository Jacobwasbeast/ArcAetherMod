using System;
using System.Collections.Generic;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcAether.Mobs;

internal sealed class Crowd
{
    private readonly int _mostPerPlayer;
    private readonly HashSet<ulong> _types = new();

    internal Crowd(int mostPerPlayer) => _mostPerPlayer = mostPerPlayer;

    internal void Add(MobKind kind) => _types.Add(kind.GameType);

    internal bool HasRoom(Level level)
    {
        int room = _mostPerPlayer * Math.Max(level.Players.Count, 1);
        foreach (Entity entity in level.Entities)
        {
            if (_types.Contains(entity.GetType()) && --room <= 0)
                return false;
        }

        return true;
    }
}
