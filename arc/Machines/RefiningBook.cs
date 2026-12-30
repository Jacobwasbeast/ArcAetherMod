using ConsolesForever.Items;

namespace ArcAether.Machines;

internal sealed class RefiningBook : MachineBook<RefiningRecipe>
{
    internal RefiningBook(string name) : base(name, RefiningRecipe.Read)
    {
    }

    internal RefiningRecipe Find(ItemInstance input) =>
        !input.IsEmpty() && Get(input.GetItem()) is { } recipe && recipe.Fits(input) ? recipe : null;

    internal bool Takes(ItemInstance input) => Get(input.GetItem()) != null;

    internal float GetExperience(Item made)
    {
        foreach (RefiningRecipe recipe in Recipes)
            if (recipe.Makes(made))
                return recipe.Experience;
        return 0.0f;
    }
}
