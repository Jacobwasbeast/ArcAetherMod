using ArcAether.Machines;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Platform;

namespace ArcAether.Screens;

internal sealed class RefiningScreen : FurnaceMenuScene
{
    private const int InventoryStart = RefiningBlockEntity.Slots;

    private readonly RefiningKind _kind;

    internal RefiningScreen(RefiningMenu menu, Inventory inventory, string title, int player) : base(
        player,
        new InventoryContainerMenuInitData { Inventory = inventory, Container = menu.Container, Player = player },
        ScreenLayers.Find(player))
    {
        _kind = menu.Kind;
        ((MachineStorage)menu.Container).Name = title;
        CraftingSections sections = Sections;
        sections.Icon = new ItemInstance(_kind.Block);
        sections.Smelting = RefiningGuide.TypeOf(_kind);
        Initialize(false, player, menu, true, InventoryStart, SceneSection.FurnaceHotbar, SceneSection.FurnaceMax,
            false);
        InitGuide(true, sections);
    }

    internal bool FindFuel(out ItemInstance fuel, out int ticks)
    {
        Inventory inventory = Minecraft.GetInstance().LocalPlayers[PlayerId].Inventory;
        fuel = ItemInstance.Empty;
        for (int slot = 0; slot < Inventory.InventorySize; ++slot)
        {
            ItemInstance stack = inventory.GetItem((uint)slot);
            if (stack.GetCount() > fuel.GetCount() && FuelTable.GetTicks(_kind.Name, stack) > 0)
                fuel = stack;
        }

        ticks = FuelTable.GetTicks(_kind.Name, fuel);
        return ticks > 0;
    }

    internal void SuggestFuel()
    {
        if (!GhostFuel.IsEmpty() && FuelTable.GetFirst(_kind.Name) is { } fuel)
            GhostFuel = new ItemInstance(fuel);
    }

    public override uint OverrideTooltips(SceneSection section, ItemInstance slotItem, bool carriedIsItem,
        bool slotIsItem, bool carriedSameAsSlot, int slotSpace, ref ToolTipItem buttonA, ref ToolTipItem buttonX,
        ref ToolTipItem buttonY, ref ToolTipItem buttonRT, ref ToolTipItem buttonBack, ref ToolTipItem buttonLB,
        ref ToolTipItem buttonRB)
    {
        if (buttonY is ToolTipItem.QuickMove or ToolTipItem.QuickMoveFuel or ToolTipItem.QuickMoveIngredient &&
            section is SceneSection.FurnaceHotbar or SceneSection.FurnaceInventory)
            buttonY = DescribeQuickMove(slotItem);
        return base.OverrideTooltips(section, slotItem, carriedIsItem, slotIsItem, carriedSameAsSlot, slotSpace,
            ref buttonA, ref buttonX, ref buttonY, ref buttonRT, ref buttonBack, ref buttonLB, ref buttonRB);
    }

    private ToolTipItem DescribeQuickMove(ItemInstance stack)
    {
        if (_kind.Book.Find(stack) != null)
            return ToolTipItem.QuickMoveIngredient;
        return FuelTable.GetTicks(_kind.Name, stack) > 0 ? ToolTipItem.QuickMoveFuel : ToolTipItem.QuickMove;
    }
}
