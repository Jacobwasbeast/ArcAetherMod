namespace ArcAether.Boats;

internal sealed class BoatHull
{
    internal static readonly BoatHull Plain = new(false);
    internal static readonly BoatHull WithChest = new(true);

    private BoatHull(bool hasChest) => HasChest = hasChest;

    internal bool HasChest { get; }

    internal static BoatHull Of(bool hasChest) => hasChest ? WithChest : Plain;
}
