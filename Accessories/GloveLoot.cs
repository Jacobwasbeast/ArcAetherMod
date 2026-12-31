using System;
using System.Collections.Generic;
using Arc.Api.Util;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Loot;

namespace ArcAether.Accessories;

internal static class GloveLoot
{
    private const int SwapOdds = 4;
    private const string Chests = "chests/";
    private const string GoldReward = "chests/dungeon/gold/gold_dungeon_reward";

    internal static void Swap(Identifier table, LootTableContext context, List<ItemInstance> drops)
    {
        if (!table.GetPath().StartsWith(Chests, StringComparison.Ordinal))
            return;
        for (int index = 0; index < drops.Count; ++index)
            if (drops[index].GetItem() is ArmorItem armour && Find(armour.Material, table) is { } gloves &&
                context.Level.Random.NextInt(SwapOdds) == 0)
                drops[index] = Match(gloves, drops[index], context);
    }

    private static GlovesItem Find(ArmorMaterial material, Identifier table)
    {
        if (material == ArmorMaterial.Chain && table.GetPath() == GoldReward)
            return null;
        for (int index = 0; index < GloveKind.All.Length; ++index)
            if (GloveKind.All[index].Metal == null && GloveKind.All[index].Material == material)
                return AetherAccessories.Gloves[index];
        return null;
    }

    private static ItemInstance Match(GlovesItem item, ItemInstance armour, LootTableContext context)
    {
        var gloves = new ItemInstance(item);
        Dictionary<Enchantment, int> enchantments = EnchantmentHelper.GetEnchantments(armour);
        if (enchantments.Count == 0)
            return gloves;
        int cost = 0;
        bool isTreasure = false;
        foreach (KeyValuePair<Enchantment, int> enchantment in enchantments)
        {
            cost = Math.Max(cost, enchantment.Key.GetMinCost(enchantment.Value));
            isTreasure |= enchantment.Key.IsTreasureOnly();
            if (enchantment.Key.CanEnchant(gloves))
                gloves.Enchant(enchantment.Key, enchantment.Value);
        }

        if (!gloves.IsEnchanted())
            gloves = EnchantmentHelper.EnchantItem(context.Level.Random, gloves, cost, isTreasure);
        return gloves.IsEnchanted() ? gloves : armour;
    }
}
