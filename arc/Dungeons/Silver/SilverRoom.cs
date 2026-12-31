using System;

namespace ArcAether.Dungeons.Silver;

[Flags]
internal enum SilverRoom
{
    None = 0,
    Chest = 1,
    Stairs = 2,
    FinalStairs = 4,
    StairsMiddle = 8,
    StairsTop = 16,
    NorthDoor = 32,
    WestDoor = 64,
    Visited = 128,
    Used = Chest | Stairs | FinalStairs | StairsMiddle | StairsTop
}
