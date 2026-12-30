using Arc;
using ArcAether.Furniture;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes.Menus;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Core;

namespace ArcAether.Hooks;

[Mixin(typeof(SignEntryMenuScene))]
public static class SignEditorHooks
{
    [Inject("DrawSign", At.Head)]
    public static void FindArt(SignEntryMenuScene self, ref CallbackInfo ci)
    {
        if (self.SignTexture < 0 && self.Sign.GetBlock() is SignBlock { Wood: SkyrootFurniture.SignWood } sign)
            self.SignTexture = Minecraft.GetInstance().Textures.LoadTexture(TextureName.Unindexed,
                SignRendererLocal.SignTexture(sign).ShortName);
    }
}
