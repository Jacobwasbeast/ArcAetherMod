using Arc.Api.Client.Event.Player;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using ArcAether.Weapons.CloudStaff;
using ConsolesForever.Client.Players;

namespace ArcAether.Controls;

internal static class CloudStaffSwing
{
    internal static void Register() => ClientPreAttackCallback.Event.Register(PreAttack);

    private static bool PreAttack(LocalPlayer player, bool clicked)
    {
        if (clicked && player.GetMainHandItem().GetItem() is CloudStaffItem)
            ClientPlayNetworking.Send(player.PacketListener, CloudStaffs.ShootChannel, PacketByteBufs.Create());
        return false;
    }
}
