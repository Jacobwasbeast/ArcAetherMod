using System.Collections.Generic;
using ArcAether.Machines;
using ConsolesForever.Blocks;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Items;
using ConsolesForever.Items.Food;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Util.Text;

namespace ArcAether.Screens;

internal static class RefiningGuide
{
    private const int BlockGroup = 0;
    private const int FoodGroup = 1;
    private const int OtherGroup = 2;
    private const int AnyWear = -1;

    private static readonly RefiningKind[] s_kinds = { RefiningKind.Altar, RefiningKind.Freezer };

    internal static FurnaceRecipesType TypeOf(RefiningKind kind) =>
        FurnaceRecipesType.Count + System.Array.IndexOf(s_kinds, kind);

    internal static RefiningKind Find(FurnaceRecipesType type) =>
        type < FurnaceRecipesType.Count ? null : s_kinds[type - FurnaceRecipesType.Count];

    internal static void AddEntries(RefiningKind kind, List<UICraftingGuideEntry> entries)
    {
        foreach (RefiningRecipe recipe in kind.Book.Recipes)
        {
            if (recipe.IsRepair)
                foreach (Item item in recipe.Inputs)
                    entries.Add(CreateEntry(recipe.Show(item), new[] { item }));
            else
                entries.Add(CreateEntry(recipe.Show(null), recipe.Inputs));
        }

        entries.Sort(Compare);
    }

    internal static int CountFuel(RefiningKind kind, UICraftingGuide guide)
    {
        int count = 0;
        for (int index = 0; index < guide.Owned.Count; ++index)
            if (Item.ById(guide.Owned[index].first) is { } item &&
                FuelTable.GetTicks(kind.Name, new ItemInstance(item)) > 0)
                count += guide.OwnedCounts[index];
        return count;
    }

    private static UICraftingGuideEntry CreateEntry(ItemInstance result, IReadOnlyList<Item> inputs)
    {
        string name = result.GetHoverName();
        var entry = new UICraftingGuideEntry
        {
            Recipe = -1, Result = result, Icon = result.Copy(), Group = FindGroup(result.GetItem()), Name = name,
            Search = Lower(name)
        };
        var ingredient = new UICraftingGuideIngredient { Count = 1 };
        foreach (Item input in inputs)
            ingredient.Items.Add((Item.GetId(input), AnyWear));
        entry.Ingredients.Add(ingredient);
        entry.Ingredients.Add(new UICraftingGuideIngredient { Count = 1, Fuel = true });
        return entry;
    }

    private static int FindGroup(Item item) =>
        item is FoodItem ? FoodGroup : item is BlockItem ? BlockGroup : OtherGroup;

    private static int Compare(UICraftingGuideEntry first, UICraftingGuideEntry second) =>
        first.Group != second.Group
            ? first.Group.CompareTo(second.Group)
            : Item.GetId(first.Result.GetItem()).CompareTo(Item.GetId(second.Result.GetItem()));

    private static string Lower(string text)
    {
        char[] letters = text.ToCharArray();
        for (int index = 0; index < letters.Length; ++index)
            letters[index] = TextUtil.Towlower(letters[index]);
        return new string(letters);
    }
}
