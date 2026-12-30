using System;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Screen;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcAether.Time;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Network;
using ConsolesForever.Core;
using ConsolesForever.Util.Text;

namespace ArcAether.Screens;

internal sealed class SunAltarScene : UILegacyScene
{
    private const int TimeRow = 0;
    private const int Steps = 72;
    private const int StepTicks = AetherClock.TicksPerDay / Steps;
    private const float Inset = 9.0f;
    private const float TitleRoom = 23.0f;
    private const float PanelRoom = 32.0f;
    private const string TimeKey = "gui.aether.sun_altar.time";

    private static ClientScreenType s_type;

    private readonly BlockPos _pos;
    private readonly string _title;

    private SunAltarScene(int pad, UILayer layer, SunAltarRequest request) : base(pad, layer)
    {
        _pos = request.Pos;
        _title = request.Title;
        List.AddSlider(TimeRow, L10N.GetJavaString(TimeKey), 0, Steps - 1, request.Time / StepTicks, true);
    }

    internal static void Register()
    {
        s_type = ClientScreenType.Register(new Identifier(AetherMod.Id, "sun_altar"),
            (pad, data, layer) => new SunAltarScene(pad, layer, (SunAltarRequest)data));
        ClientPlayNetworking.RegisterGlobalReceiver(SunAltars.OpenChannel, (client, handler, buffer, _) =>
            Open(client, handler, buffer.ReadBlockPos(), buffer.ReadString()));
    }

    public override int GetSceneType() => s_type.SceneId;

    public override void OnListSlide(int id, int value)
    {
        if (Minecraft.GetInstance().LocalPlayers[PlayerId]?.PacketListener is { } listener)
            ClientPlayNetworking.Send(listener, SunAltars.TurnChannel,
                PacketByteBufs.Create().WriteBlockPos(_pos).WriteVarInt(value * StepTicks));
    }

    public override bool Measure()
    {
        float unusable = Frame.Height - Frame.Bottom + 2.0f * CompactMargin;
        int height = Math.Max(MenuFrame.CompactHeight,
            (int)MathF.Ceiling(List.ContentHeight() + PanelRoom + unusable));
        if (Frame.MinHeight == height)
            return false;
        Frame.MinHeight = height;
        return true;
    }

    public override void Draw(MenuPainter painter)
    {
        float width = List.Width + Inset * 2.0f;
        float height = List.ContentHeight();
        float x = MathF.Floor((Frame.Width - width) / 2.0f);
        float y = MathF.Floor(CompactTop(height + PanelRoom));
        MenuLegacyArt.Panel(painter, x, y, x + width, y + height + PanelRoom, 1.0f);
        painter.Text(_title, (int)(x + Inset), (int)(y + Inset), MenuLegacyArt.DefaultLabel, false);
        List.Place(x + Inset, y + TitleRoom, height);
        List.Draw(painter, 1.0f);
    }

    private static void Open(Minecraft client, ClientPacketListener handler, BlockPos pos, string title)
    {
        if (client.LocalPlayers[handler.PlayerId] is { } player && AetherClocks.Find(player.Level) is { } clock)
            s_type.Open(handler.PlayerId, new SunAltarRequest(pos, title, clock.TimeOfDay));
    }
}
