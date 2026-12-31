using Arc.Api.Attachments;
using ConsolesForever.Entities.Players;

namespace ArcAether.Darts;

internal sealed class StuckDarts
{
    private const string CountTag = "Count";
    private const int TicksPerSecond = 20;
    private const int LongestSeconds = 30;

    private readonly AttachmentType<int> _count;
    private readonly AttachmentType<int> _wait;

    internal StuckDarts(string name)
    {
        _count = AttachmentRegistry.Create<int>(AetherRegistry.Id("stuck_" + name))
            .Persistent((tag, count) => tag.PutInt(CountTag, count), tag => tag.GetInt(CountTag))
            .Synced((buffer, count) => buffer.WriteInt(count), buffer => buffer.ReadInt()).Register();
        _wait = AttachmentRegistry.Create<int>(AetherRegistry.Id("stuck_" + name + "_wait")).Register();
    }

    internal int GetCount(Player player) =>
        player.Attachments().Has(_count) ? player.Attachments().Get(_count) : 0;

    internal void Add(Player player) => player.Attachments().Set(_count, GetCount(player) + 1);

    internal void Tick(Player player)
    {
        int count = GetCount(player);
        if (count <= 0)
            return;
        int wait = player.Attachments().Has(_wait) ? player.Attachments().Get(_wait) : 0;
        if (wait <= 0)
            wait = TicksPerSecond * (LongestSeconds - count);
        --wait;
        player.Attachments().Set(_wait, wait);
        if (wait <= 0)
            player.Attachments().Set(_count, count - 1);
    }
}
