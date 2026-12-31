using Arc.Api.Attachments;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;

namespace ArcAether.Feats;

internal sealed class FeatLog
{
    private static AttachmentType<FeatLog> s_type;

    private readonly bool[] _given = new bool[FeatMark.All.Count];

    internal static void Register() => s_type = AttachmentRegistry.Create<FeatLog>(AetherRegistry.Id("feats"))
        .InitialValue(() => new FeatLog()).Persistent(Save, Load).CopyOnDeath().Register();

    internal static FeatLog Of(ServerPlayer player) => player.Attachments().GetOrCreate(s_type);

    internal bool Add(FeatMark mark)
    {
        if (_given[mark.Index])
            return false;
        _given[mark.Index] = true;
        return true;
    }

    private static void Save(CompoundTag tag, FeatLog log)
    {
        foreach (FeatMark mark in FeatMark.All)
        {
            if (log._given[mark.Index])
                tag.PutBoolean(mark.Name, true);
        }
    }

    private static FeatLog Load(CompoundTag tag)
    {
        var log = new FeatLog();
        foreach (FeatMark mark in FeatMark.All)
            log._given[mark.Index] = tag.GetBoolean(mark.Name);
        return log;
    }
}
