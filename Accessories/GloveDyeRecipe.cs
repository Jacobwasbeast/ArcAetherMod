using System;
using Arc.Api.Recipes;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcAether.Accessories;

internal sealed class GloveDyeRecipe : SpecialCraftingRecipe
{
    private const int MostColour = 255;

    public override bool Matches(CraftingContainer grid, Level level)
    {
        bool hasGloves = false;
        bool hasDye = false;
        for (uint slot = 0; slot < grid.GetContainerSize(); ++slot)
        {
            Item item = grid.GetItem(slot).GetItem();
            if (grid.GetItem(slot).IsEmpty())
                continue;
            if (DyeItem.IsDye(item))
                hasDye = true;
            else if (item is GlovesItem { IsDyeable: true } && !hasGloves)
                hasGloves = true;
            else
                return false;
        }

        return hasGloves && hasDye;
    }

    public override ItemInstance Assemble(CraftingContainer grid)
    {
        ItemInstance gloves = ItemInstance.Empty;
        var mix = new DyeMix();
        for (uint slot = 0; slot < grid.GetContainerSize(); ++slot)
        {
            ItemInstance stack = grid.GetItem(slot);
            if (stack.IsEmpty())
                continue;
            if (stack.GetItem() is not GlovesItem)
            {
                mix.Add(DyeItem.GetColor(stack.GetItem()).TextureDiffuseColors);
                continue;
            }

            gloves = stack.Copy();
            gloves.SetCount(1);
            if (GlovesItem.IsDyed(stack))
                mix.Add(GlovesItem.GetColour(stack));
        }

        GlovesItem.SetColour(gloves, mix.Blend());
        return gloves;
    }

    private struct DyeMix
    {
        private int _red;
        private int _green;
        private int _blue;
        private int _brightness;
        private int _count;

        internal void Add(float[] dye) =>
            Add((int)(dye[0] * MostColour), (int)(dye[1] * MostColour), (int)(dye[2] * MostColour));

        internal void Add(int colour) => Add(colour >> 16 & MostColour, colour >> 8 & MostColour, colour & MostColour);

        internal readonly int Blend()
        {
            float scale = (float)_brightness / _count / (Math.Max(_red, Math.Max(_green, _blue)) / _count);
            return (int)(_red / _count * scale) << 16 | (int)(_green / _count * scale) << 8 |
                (int)(_blue / _count * scale);
        }

        private void Add(int red, int green, int blue)
        {
            _red += red;
            _green += green;
            _blue += blue;
            _brightness += Math.Max(red, Math.Max(green, blue));
            ++_count;
        }
    }
}
