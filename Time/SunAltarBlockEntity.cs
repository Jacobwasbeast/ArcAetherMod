using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Util;
using ConsolesForever.Util.Text;

namespace ArcAether.Time;

public sealed class SunAltarBlockEntity : BlockEntity, INameable
{
    private const string TitleKey = "menu.aether.sun_altar";

    private readonly CensoredString _name = new();

    public override ulong GetType() => SunAltars.EntityType.GetGameType();

    public string GetName() => HasCustomName() ? _name.Get() : L10N.GetJavaString(TitleKey);

    public string GetCustomName() => HasCustomName() ? _name.Get() : "";

    public bool HasCustomName() => _name.CheckParentalFilter() != 0 && _name.Raw().Length > 0;

    public NameData GetNetworkNameData() => new(GetName(), _name.Uuid, _name.UuidLocal, _name.ChatCensored);

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _name.LoadFromTag(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        _name.SaveToTag(tag);
        return tag;
    }

    public override BlockEntity Clone()
    {
        var copy = new SunAltarBlockEntity();
        Clone(copy);
        copy._name.Set(_name.Raw(), _name.Uuid, _name.ChatCensored, _name.UuidLocal);
        return copy;
    }

    internal void TakeName(ItemInstance placed) => _name.Set(placed.GetHoverNameUnfiltered(), placed.GetOwnerUUID(),
        placed.WasCreatedByRestrictedPlayer(), placed.WasCreatedOnHost());
}
