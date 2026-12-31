namespace ArcAether.Parachutes;

internal static class AetherParachutes
{
    internal static void Register()
    {
        ParachuteKind.Cold.Register();
        ParachuteKind.Golden.Register();
    }
}
