using Arc.Api.Attachments;
using ConsolesForever.Entities.Players;

namespace ArcAether.Accessories;

internal static class LongStride
{
    private const float ExtraStep = 0.5f;

    private static AttachmentType<float> s_usualStep;

    internal static void Register() =>
        s_usualStep = AttachmentRegistry.Create<float>(AetherRegistry.Id("usual_step")).Register();

    internal static void Shorten(Player player)
    {
        if (!player.Attachments().Has(s_usualStep))
            return;
        player.MaxUpStep = player.Attachments().Get(s_usualStep);
        player.Attachments().Remove(s_usualStep);
    }

    internal static void Lengthen(Player player)
    {
        player.Attachments().Set(s_usualStep, player.MaxUpStep);
        player.MaxUpStep += ExtraStep;
    }
}
