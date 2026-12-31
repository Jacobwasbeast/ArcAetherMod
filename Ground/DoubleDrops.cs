using ConsolesForever.Blocks.States;

namespace ArcAether.Ground;

internal static class DoubleDrops
{
    internal static AbstractProperty<bool> Property { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("double_drops");

    internal static int ToBit(BlockState state) => state.GetValue(Property) ? 1 : 0;

    internal static bool FromBit(int data) => (data & 1) != 0;
}
