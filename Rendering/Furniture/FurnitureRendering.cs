using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcAether.Furniture;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Items;

namespace ArcAether.Rendering.Furniture;

internal static class FurnitureRendering
{
    internal static void Register()
    {
        SignRendererLocal.Textures[SkyrootFurniture.SignWood] = new(AetherMod.Id, "entity/signs/skyroot");
        var bed = new SkyrootBedRenderer();
        BlockEntityRendererRegistry.Instance.Register(SkyrootFurniture.BedType, dispatcher => bed);
        Item bedItem = Item.ByBlock(SkyrootFurniture.Bed);
        ItemModelRegistry.RegisterModel(bedItem, new Identifier(AetherMod.Id, "item/skyroot_bed"));
        BuiltinItemRendererRegistry.Register(bedItem,
            (renderer, stack, holder, transform, alpha, leftHand) => bed.DrawItem());
    }
}
