using System;
using System.Collections.Generic;
using Arc.Api.Recipes;
using Arc.Api.Tags;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcAether.Machines;

internal sealed class RefiningRecipe
{
    private const string KeepsDataTag = "save_nbt_in_recipe";

    private readonly Item _result;
    private readonly int _count;

    private RefiningRecipe(List<Item> inputs, Item result, int count, int ticks, float experience)
    {
        Inputs = inputs;
        _result = result;
        _count = count;
        Ticks = ticks;
        Experience = experience;
    }

    internal IReadOnlyList<Item> Inputs { get; }

    internal int Ticks { get; }

    internal float Experience { get; }

    internal bool IsRepair => _result == null;

    internal static RefiningRecipe Read(JsonValue json)
    {
        List<Item> inputs = IngredientRegistry.Resolve(JavaData.JsonMember(json, "ingredient"));
        int ticks = (int)JavaData.JsonNumber(json, "ticks", 0.0);
        JsonValue result = JavaData.JsonMember(json, "result");
        if (result == null)
            return new RefiningRecipe(inputs, null, 1, ticks, 0.0f);
        string name = JavaData.JsonString(result, "item");
        Item item = Item.ByRegistryName(name) ?? throw new FormatException("Unknown item " + name);
        return new RefiningRecipe(inputs, item, (int)JavaData.JsonNumber(result, "count", 1.0), ticks,
            (float)JavaData.JsonNumber(json, "experience", 0.0));
    }

    internal bool Fits(ItemInstance input) => !IsRepair || input.IsDamaged();

    internal bool Makes(Item item) => _result == item;

    internal ItemInstance Show(Item input) => new(_result ?? input, _count);

    internal ItemInstance Make(ItemInstance input)
    {
        ItemInstance made = Show(input.GetItem());
        if (!IsRepair && !TagRegistry.Item(AetherRegistry.Id(KeepsDataTag)).Contains(_result))
            return made;
        if (input.HasTag())
            made.SetTag(input.Tag.Copy());
        return made;
    }
}
