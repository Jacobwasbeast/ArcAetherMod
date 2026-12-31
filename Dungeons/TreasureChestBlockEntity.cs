using Arc.Api.BlockEntities;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcAether.Dungeons;

public sealed class TreasureChestBlockEntity : ChestBlockEntity, IWorldlyContainer, IBlockEntityClientSerializable
{
    private const int ContainerSize = 27;
    private const string SavedLock = "Locked";
    private const string SavedKind = "Kind";

    private static readonly int[] s_slots = CountSlots();

    internal bool IsSealed { get; private set; } = true;
    internal DungeonKind Kind { get; private set; } = DungeonKind.Bronze;

    public override ulong GetType() => AetherDungeons.TreasureChestType.GetGameType();

    public override string GetName() => HasCustomName() ? GetCustomName() : Kind.ChestTitle;

    public override NameData GetNetworkNameData() => HasCustomName()
        ? base.GetNetworkNameData()
        : new NameData(Kind.ChestTitle, CustomName.Uuid, CustomName.UuidLocal, CustomName.ChatCensored);

    public override BlockEntity Clone()
    {
        var copy = new TreasureChestBlockEntity();
        Clone(copy);
        for (uint i = 0; i < Items.Size(); ++i)
            copy.Items.Set(i, Items.OpIndex(i).Copy());
        copy.CustomName.Set(CustomName.Raw(), CustomName.Uuid, CustomName.ChatCensored, CustomName.UuidLocal);
        copy.IsSealed = IsSealed;
        copy.Kind = Kind;
        return copy;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        FromClientTag(tag);
    }

    public override CompoundTag Save(CompoundTag tag) => base.Save(ToClientTag(tag));

    public void FromClientTag(CompoundTag tag)
    {
        IsSealed = !tag.Contains(SavedLock) || tag.GetBoolean(SavedLock);
        Kind = DungeonKind.Find(tag.GetString(SavedKind));
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        tag.PutBoolean(SavedLock, IsSealed);
        tag.PutString(SavedKind, Kind.Id);
        return tag;
    }

    public int[] GetSlotsForFace(Direction face) => s_slots;

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) =>
        !IsSealed && face != Direction.Down;

    public bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) =>
        !IsSealed && face == Direction.Down;

    internal void Unseal()
    {
        IsSealed = false;
        SetChanged();
        this.Sync();
    }

    internal void Fill(DungeonKind kind, ResourceLocation loot, long seed)
    {
        Kind = kind;
        SetLootTable(loot, seed);
        SetChanged();
        this.Sync();
    }

    private static int[] CountSlots()
    {
        var slots = new int[ContainerSize];
        for (int i = 0; i < slots.Length; ++i)
            slots[i] = i;
        return slots;
    }
}
