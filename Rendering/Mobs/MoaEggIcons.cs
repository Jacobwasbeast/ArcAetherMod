using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Items;

namespace ArcAether.Rendering.Mobs;

internal sealed class MoaEggIcons : ItemIcons
{
    private const string Shell = AetherMod.Id + ":item/miscellaneous/moa_egg";
    private const string Spots = Shell + "_spot";

    private TextureAtlasSprite _spots;

    internal MoaEggIcons() : base(Shell)
    {
    }

    public override bool HasMultipleSpriteLayers() => true;

    public override TextureAtlasSprite GetLayerIcon(int auxValue, int layer, ItemInstance itemInstance) =>
        layer > 0 ? _spots : Icon;

    public override void RegisterIcons(IIconRegister iconRegister)
    {
        base.RegisterIcons(iconRegister);
        _spots = iconRegister.RegisterIcon(Spots);
    }
}
