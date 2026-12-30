using ArcAether.Accessories;
using ArcCurios;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Models.Players;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcAether.Rendering.Accessories;

internal sealed class RepulsionField
{
    private const float WideInflation = 1.1f;
    private const float SlimInflation = 1.15f;
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;

    private readonly PlayerModel _model;
    private readonly ResourceLocation _active;
    private readonly ResourceLocation _inactive;

    private RepulsionField(bool isSlim)
    {
        string name = isSlim ? "shield_of_repulsion_slim" : "shield_of_repulsion";
        _model = new PlayerModel(isSlim ? SlimInflation : WideInflation, isSlim, true);
        _active = AccessoryTexture.Of("shield_of_repulsion", name);
        _inactive = AccessoryTexture.Of("shield_of_repulsion", name + "_inactive");
    }

    private static RepulsionField Wide { get; } = new(false);

    private static RepulsionField Slim { get; } = new(true);

    internal static RepulsionField Find(PlayerRenderer renderer, Player player)
    {
        CurioInventory worn = Curios.Of(player);
        if (worn.Get(AccessorySlots.Shield).GetItem() != AetherAccessories.ShieldOfRepulsion ||
            !worn.IsShown(AccessorySlots.Shield))
            return null;
        return ((PlayerModel)renderer.GetModel()).SlimArms ? Slim : Wide;
    }

    internal void DrawBody(PlayerRenderer renderer, Player player)
    {
        var wearer = (PlayerModel)renderer.GetModel();
        Begin(renderer, player);
        DrawLimb(wearer.Head, _model.Head);
        DrawLimb(wearer.Body, _model.Body);
        DrawLimb(wearer.RightArm, _model.RightArm);
        DrawLimb(wearer.LeftArm, _model.LeftArm);
        DrawLimb(wearer.RightLeg, _model.RightLeg);
        DrawLimb(wearer.LeftLeg, _model.LeftLeg);
        GlStateManager.DisableBlend();
    }

    internal void DrawHand(PlayerRenderer renderer, Player player, bool isRight)
    {
        var wearer = (PlayerModel)renderer.GetModel();
        Begin(renderer, player);
        if (isRight)
            DrawLimb(wearer.RightArm, _model.RightArm);
        else
            DrawLimb(wearer.LeftArm, _model.LeftArm);
        GlStateManager.DisableBlend();
    }

    private void Begin(PlayerRenderer renderer, Player player)
    {
        renderer.BindTexture(Repulsion.IsReady(player) ? _active : _inactive);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
    }

    private static void DrawLimb(ModelPart limb, ModelPart field)
    {
        field.SetPos(limb.X, limb.Y, limb.Z);
        field.XRot = limb.XRot;
        field.YRot = limb.YRot;
        field.ZRot = limb.ZRot;
        field.Render(WornBox.Pixel, true, false);
    }
}
