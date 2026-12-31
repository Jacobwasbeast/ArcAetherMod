using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Entities.Players;

namespace ArcAether.Rendering.Accessories;

internal sealed class RepulsionLayer : AccessoryLayer
{
    internal RepulsionLayer(PlayerRenderer renderer) : base(renderer)
    {
    }

    public override bool ColorsOnDamage() => false;

    private protected override void Draw(Player player, float partialTicks, float ageInTicks) =>
        RepulsionField.Find(Renderer, player)?.DrawBody(Renderer, player);
}
