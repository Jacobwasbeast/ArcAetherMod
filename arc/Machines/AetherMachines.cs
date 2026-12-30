namespace ArcAether.Machines;

internal static class AetherMachines
{
    internal static void Register()
    {
        BlockNameFunction.Register();
        FuelTable.Register();
        RefiningKind.Altar.Register();
        RefiningKind.Freezer.Register();
        Incubator.Register();
    }
}
