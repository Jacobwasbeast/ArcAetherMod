using Arc.Api.Content;
using Arc.Api.Event.Player;
using ArcAether.Effects;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using System.Collections.Generic;

namespace ArcAether.Buckets;

internal static class SkyrootBuckets
{
    private const int EmptyStack = 16;
    private const int Fuel = 200;
    private const int RemedyTicks = 200;
    private const int PoisonTicks = 500;

    private static readonly Dictionary<Item, Item> s_twins = new();

    internal static Item Empty { get; private set; }

    internal static Item Poison { get; private set; }

    internal static void Register()
    {
        Empty = Add("skyroot_bucket", BucketFillType.Empty, Items.Bucket, new SkyrootBucketDispensing());
        Empty.MaxStackSize = EmptyStack;
        FuelRegistry.Instance.Add(Empty, Fuel);
        AddFilled("skyroot_water_bucket", BucketFillType.Water, Items.WaterBucket);
        AddFilled("skyroot_pufferfish_bucket", BucketFillType.Puffer, Items.PufferBucket);
        AddFilled("skyroot_salmon_bucket", BucketFillType.Salmon, Items.SalmonBucket);
        AddFilled("skyroot_cod_bucket", BucketFillType.Fish, Items.FishBucket);
        AddFilled("skyroot_tropical_fish_bucket", BucketFillType.Tropical, Items.TropicalBucket);
        Add("skyroot_milk_bucket", BucketFillType.Milk, Items.MilkBucket).SetCraftingRemainingItem(Empty);
        AddDosed("skyroot_remedy_bucket", new DosedBucketItem(AetherEffects.Remedy, RemedyTicks, Rarity.Rare));
        Poison = AddDosed("skyroot_poison_bucket",
            new DosedBucketItem(AetherEffects.Inebriation, PoisonTicks, Rarity.Common));
        UseEntityCallback.Event.Register(AnimalBuckets.Fill);
    }

    internal static Item GetTwin(Item gameBucket) => s_twins.GetValueOrDefault(gameBucket, gameBucket);

    internal static ItemInstance Refit(ItemInstance stack) =>
        s_twins.TryGetValue(stack.GetItem(), out Item twin) ? new ItemInstance(twin) : stack;

    internal static bool IsHolding(ItemInstance stack, BucketFillType fill) =>
        stack.GetItem() is SkyrootBucketItem bucket && bucket.FillType == fill;

    private static void AddFilled(string name, BucketFillType fill, Item twin) =>
        Add(name, fill, twin, new FilledSkyrootBucketDispensing()).SetCraftingRemainingItem(Empty);

    private static Item AddDosed(string name, DosedBucketItem bucket) =>
        AetherRegistry.AddItem(name, bucket, AetherShelves.FoodAndDrinks).SetCraftingRemainingItem(Empty);

    private static Item Add(string name, BucketFillType fill, Item twin, DefaultDispenseItemBehavior dispensing)
    {
        Item bucket = Add(name, fill, twin);
        DispenserBlock.DispenserRegistry.Add(bucket, dispensing);
        return bucket;
    }

    private static Item Add(string name, BucketFillType fill, Item twin)
    {
        Item bucket = AetherRegistry.AddItem(name, new SkyrootBucketItem(fill), AetherShelves.EquipmentAndUtilities);
        s_twins.Add(twin, bucket);
        return bucket;
    }
}
