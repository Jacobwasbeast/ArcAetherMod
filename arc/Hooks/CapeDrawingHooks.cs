using Arc;
using ArcAether.Rendering.Accessories;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Entities.Players;

namespace ArcAether.Hooks;

[Mixin(typeof(CapeLayer))]
public static class CapeDrawingHooks
{
    [WrapCall("Render", "Player::get_CapeLocation")]
    public static bool Choosing(Player receiver, ref string result)
    {
        if (WornCape.Find(receiver) is not { } cape)
            return true;
        result = cape.Name;
        return false;
    }

    [WrapCall("Render", "EntityRenderer::BindTexture")]
    public static bool Binding(EntityRenderer receiver, ref string path, ref string alternate, ref bool result)
    {
        if (WornCape.FindTexture(path) is not { } texture)
            return true;
        receiver.BindTexture(texture);
        result = true;
        return false;
    }
}
