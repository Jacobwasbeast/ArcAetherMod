using Arc.Api.Client.Networking;
using Arc.Api.Client.Screen;
using Arc.Api.Networking;
using ArcAether.Lore;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Platform;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcAether.Screens;

internal sealed class LoreScreen : HandledScreen<LoreMenu>
{
    private const string Texts = "gui.aether.book_of_lore.";
    private const float PanelX0 = 392.0f;
    private const float PanelX1 = 888.0f;
    private const float PanelY0 = 103.0f;
    private const float PanelY1 = 617.0f;
    private const float SlideRoom = 50.0f;
    private const float BookX = 406.0f;
    private const float BookY = 117.0f;
    private const float BookWidth = 468.0f;
    private const float BookHeight = 210.0f;
    private const float BookU = 234.0f / 256.0f;
    private const float BookV = 105.0f / 256.0f;
    private const float LeftPageX0 = BookX + 16.0f;
    private const float LeftPageX1 = BookX + 222.0f;
    private const float RightPageX0 = BookX + 248.0f;
    private const float RightPageX1 = BookX + 446.0f;
    private const float PageY0 = BookY + 16.0f;
    private const float PageY1 = BookY + 186.0f;
    private const float NameY = BookY + 26.0f;
    private const float NameSpacing = 20.0f;
    private const float SubjectX = BookX + 137.0f;
    private const float SubjectY = BookY + 117.0f;
    private const float SubjectLabelX = LeftPageX0 + 24.0f;
    private const float SubjectLabelDrop = 9.0f;
    private const float ButtonY0 = BookY + BookHeight + 8.0f;
    private const float ButtonY1 = ButtonY0 + 36.0f;
    private const float ButtonWidth = 120.0f;
    private const float ListX = 451.0f;
    private const float LabelRight = 829.0f;
    private const float InventoryLabelY = 377.0f;
    private const float ListY = 407.0f;
    private const float HotbarY = 546.0f;
    private const uint White = 0xFFFFFFFF;

    private static readonly ResourceLocation s_book = new(AetherMod.Id, "gui/menu/lore_book");

    private readonly LorePages _pages = new();

    internal LoreScreen(LoreMenu handler, Inventory inventory, string title) : base(handler, inventory, title)
    {
        Initialize(false, PlayerId, handler, true, LoreMenu.InventoryStart, LoreSections.Hotbar, LoreSections.End,
            false);
    }

    public override int GetSectionStartOffset(SceneSection section) => section switch
    {
        LoreSections.Hotbar => LoreMenu.HotbarStart,
        LoreSections.Inventory => LoreMenu.InventoryStart,
        _ => LoreMenu.SubjectSlot
    };

    public override void Layout()
    {
        ArrangeInventory(PanelX0, PanelY0, PanelX1, PanelY1, ListY, HotbarY, SlideRoom);
        StageSlots(LoreSections.Subject, SubjectX, SubjectY, 1, 1, StageSlot);
        StageButton(LoreSections.Previous, BookX, ButtonY0, BookX + ButtonWidth, ButtonY1);
        StageButton(LoreSections.Next, BookX + BookWidth - ButtonWidth, ButtonY0, BookX + BookWidth, ButtonY1);
        StageInventory(LoreSections.Inventory, LoreSections.Hotbar, ListX, ListY, HotbarY);
    }

    public override void DrawScene(MenuPainter painter)
    {
        DrawInventoryPanel(painter);
        painter.Image(Minecraft.GetInstance().Textures.LoadTexture(TextureName.Unindexed, s_book.ShortName),
            StageX(BookX), StageY(BookY), StageX(BookX + BookWidth), StageY(BookY + BookHeight), 0.0f, 0.0f, BookU,
            BookV, White);
        DrawLeftPage(painter);
        DrawRightPage(painter);
        DrawButton(painter, LoreSections.Previous, "previous", _pages.HasPrevious);
        DrawButton(painter, LoreSections.Next, "next", _pages.HasNext);
        StageInventoryLabel(painter, ListX, InventoryLabelY, LabelRight);
        DrawSection(painter, LoreSections.Inventory);
        DrawSection(painter, LoreSections.Hotbar);
    }

    public override void HandleOtherClicked(int pad, SceneSection section, int buttonNum, bool quickKey)
    {
        if (buttonNum != 0 || quickKey)
            return;
        if (section == LoreSections.Previous && _pages.HasPrevious)
            Turn(-1);
        else if (section == LoreSections.Next && _pages.HasNext)
            Turn(1);
    }

    private void Turn(int pages)
    {
        _pages.Turn(pages);
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIPress);
    }

    private void DrawLeftPage(MenuPainter painter)
    {
        StageLabel(painter, L10N.GetString(Texts + "book"), LeftPageX0, NameY, LeftPageX1, true);
        StageLabel(painter, L10N.GetString(Texts + "of_lore"), LeftPageX0, NameY + NameSpacing, LeftPageX1, true);
        StageLabel(painter, L10N.GetString(Texts + "item"), SubjectLabelX, SubjectY + SubjectLabelDrop, SubjectX,
            false);
        DrawSection(painter, LoreSections.Subject);
    }

    private void DrawRightPage(MenuPainter painter)
    {
        ItemInstance subject = handler.Subject;
        float x = StageX(RightPageX0);
        float y = StageY(PageY0);
        string name = subject.IsEmpty() ? string.Empty : subject.GetHoverName();
        bool isNewEntry = _pages.Fit(painter, name, LoreEntries.Find(subject),
            (int)(StageX(RightPageX1) - x), (int)(StageY(PageY1) - y));
        if (isNewEntry)
            ClientPlayNetworking.Send(LoreReading.Channel, PacketByteBufs.Create());
        _pages.Draw(painter, x, y);
    }

    private void DrawButton(MenuPainter painter, SceneSection section, string text, bool isEnabled)
    {
        float x0 = 0.0f;
        float y0 = 0.0f;
        float x1 = 0.0f;
        float y1 = 0.0f;
        if (!ButtonRect(section, ref x0, ref y0, ref x1, ref y1))
            return;
        bool isPointedAt = isEnabled && CurrentSection == section && !C4JInput.Instance.UsesTouch(PlayerId);
        Art.Button(painter, x0, y0, x1, y1, isPointedAt, isEnabled, L10N.GetString(Texts + text), 1.0f);
    }
}
