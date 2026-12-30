using Arc.Api.Client.Screen;
using ArcAether.Machines;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Screens;

internal sealed class IncubatorScreen : HandledScreen<IncubatorMenu>
{
    private const int HotbarStart = IncubatorMenu.InventoryStart + 27;
    private const float PanelX0 = 425.0f;
    private const float PanelX1 = 854.0f;
    private const float PanelY0 = 144.0f;
    private const float PanelY1 = 575.0f;
    private const float SlideRoom = 50.0f;
    private const float ListX = 451.0f;
    private const float ListY = 365.0f;
    private const float HotbarY = 504.0f;
    private const float LabelRight = 829.0f;
    private const float TitleY = 164.0f;
    private const float InventoryLabelY = 335.0f;
    private const float SlotX = 603.0f;
    private const float EggY = 193.0f;
    private const float FuelY = 287.0f;
    private const float FlameSize = 42.0f;
    private const float FlameX = SlotX + (StageSlot - FlameSize) * 0.5f;
    private const float FlameY = (EggY + StageSlot + FuelY - FlameSize) * 0.5f;
    private const float GaugeX = 670.0f;
    private const float GaugeWidth = 25.0f;
    private const float GaugeHeight = 135.0f;
    private const float GaugeY = (EggY + FuelY + StageSlot - GaugeHeight) * 0.5f;
    private const uint White = 0xFFFFFFFF;

    private static readonly ResourceLocation s_flame = Sprite("lit_progress");
    private static readonly ResourceLocation s_noFlame = Sprite("lit_progress_background");
    private static readonly ResourceLocation s_gauge = Sprite("incubation_progress");
    private static readonly ResourceLocation s_emptyGauge = Sprite("incubation_progress_background");

    internal IncubatorScreen(IncubatorMenu handler, Inventory inventory, string title) : base(handler, inventory,
        title)
    {
        Initialize(false, PlayerId, handler, true, IncubatorMenu.InventoryStart, IncubatorSections.Hotbar,
            IncubatorSections.End, false);
    }

    public override int GetSectionStartOffset(SceneSection section) => section switch
    {
        IncubatorSections.Hotbar => HotbarStart,
        IncubatorSections.Inventory => IncubatorMenu.InventoryStart,
        IncubatorSections.Fuel => BurningBlockEntity.FuelSlot,
        _ => BurningBlockEntity.InputSlot
    };

    public override void Layout()
    {
        ArrangeInventory(PanelX0, PanelY0, PanelX1, PanelY1, ListY, HotbarY, SlideRoom);
        StageSlots(IncubatorSections.Egg, SlotX, EggY, 1, 1, StageSlot);
        StageSlots(IncubatorSections.Fuel, SlotX, FuelY, 1, 1, StageSlot);
        StageInventory(IncubatorSections.Inventory, IncubatorSections.Hotbar, ListX, ListY, HotbarY);
    }

    public override void DrawScene(MenuPainter painter)
    {
        DrawInventoryPanel(painter);
        StageLabel(painter, title, ListX, TitleY, LabelRight, false);
        DrawFilled(painter, s_noFlame, s_flame, FlameX, FlameY, FlameSize, FlameSize, handler.FuelShare);
        DrawFilled(painter, s_emptyGauge, s_gauge, GaugeX, GaugeY, GaugeWidth, GaugeHeight, handler.WorkShare);
        DrawSection(painter, IncubatorSections.Egg);
        DrawSection(painter, IncubatorSections.Fuel);
        StageInventoryLabel(painter, ListX, InventoryLabelY, LabelRight);
        DrawSection(painter, IncubatorSections.Inventory);
        DrawSection(painter, IncubatorSections.Hotbar);
    }

    public override uint OverrideTooltips(SceneSection section, ItemInstance slotItem, bool carriedIsItem,
        bool slotIsItem, bool carriedSameAsSlot, int slotSpace, ref ToolTipItem buttonA, ref ToolTipItem buttonX,
        ref ToolTipItem buttonY, ref ToolTipItem buttonRT, ref ToolTipItem buttonBack, ref ToolTipItem buttonLB,
        ref ToolTipItem buttonRB)
    {
        if (section is not (IncubatorSections.Hotbar or IncubatorSections.Inventory) || slotItem.IsEmpty())
            return 0;
        if (Incubator.Book.Get(slotItem.GetItem()) != null)
            buttonY = ToolTipItem.QuickMoveIngredient;
        else if (FuelTable.GetTicks(Incubator.Name, slotItem) > 0)
            buttonY = ToolTipItem.QuickMoveFuel;
        return 0;
    }

    private void DrawFilled(MenuPainter painter, ResourceLocation empty, ResourceLocation full, float x, float y,
        float width, float height, float share)
    {
        float left = StageX(x);
        float right = StageX(x + width);
        float bottom = StageY(y + height);
        painter.Image(Load(empty), left, StageY(y), right, bottom, 0.0f, 0.0f, 1.0f, 1.0f, White);
        if (share > 0.0f)
            painter.Image(Load(full), left, Snap(bottom - height * share * StageScale), right, bottom, 0.0f,
                1.0f - share, 1.0f, 1.0f, White);
    }

    private static int Load(ResourceLocation sprite) =>
        Minecraft.GetInstance().Textures.LoadTexture(TextureName.Unindexed, sprite.ShortName);

    private static ResourceLocation Sprite(string name) => new(AetherMod.Id, "gui/sprites/menu/" + name);
}
