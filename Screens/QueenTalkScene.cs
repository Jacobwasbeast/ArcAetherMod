using System;
using System.Collections.Generic;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Screen;
using Arc.Api.Networking;
using ArcAether.Mobs.Monsters.Bosses;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Util.Text;

namespace ArcAether.Screens;

internal sealed class QueenTalkScene : UILegacyScene
{
    private const string Lines = "gui.aether.player.dialog.";
    private const string ChallengeKey = "gui.aether.queen.dialog.challenge";
    private const int AskRow = 0;
    private const int ChallengeRow = 1;
    private const int LeaveRow = 2;
    private const int AcceptRow = 3;
    private const int WithdrawRow = 4;
    private const float Inset = 9.0f;
    private const float LineHeight = 10.0f;
    private const float TextGap = 5.0f;

    private static ClientScreenType s_type;

    private readonly int _queen;
    private readonly string _title;
    private string _speech = string.Empty;
    private float _speechHeight;

    private QueenTalkScene(int pad, UILayer layer, QueenGreeting greeting) : base(pad, layer)
    {
        _queen = greeting.Queen;
        _title = greeting.Title;
        AddChoice(AskRow, "question");
        AddChoice(ChallengeRow, "challenge");
        AddChoice(LeaveRow, "leave");
    }

    internal static void Register()
    {
        s_type = ClientScreenType.Register(AetherRegistry.Id("valkyrie_queen"),
            (pad, data, layer) => new QueenTalkScene(pad, layer, (QueenGreeting)data));
        ClientPlayNetworking.RegisterGlobalReceiver(QueenTalks.OpenChannel, (_, handler, buffer, _) =>
            s_type.Open(handler.PlayerId, new QueenGreeting(buffer.ReadVarInt(), buffer.ReadString())));
    }

    public override int GetSceneType() => s_type.SceneId;

    public override void OnListPress(int id)
    {
        switch (id)
        {
            case AskRow:
                Reply(QueenRequest.Ask);
                break;
            case ChallengeRow:
                HearTerms();
                break;
            case AcceptRow:
                Reply(QueenRequest.Challenge);
                break;
            case WithdrawRow:
                Reply(QueenRequest.Withdraw);
                break;
            default:
                Back();
                break;
        }
    }

    public override void Back() => Reply(QueenRequest.Leave);

    public override bool Measure()
    {
        float unusable = Frame.Height - Frame.Bottom + 2.0f * CompactMargin;
        int height = Math.Max(MenuFrame.CompactHeight, (int)MathF.Ceiling(MeasurePanel() + unusable));
        if (Frame.MinHeight == height)
            return false;
        Frame.MinHeight = height;
        return true;
    }

    public override void Draw(MenuPainter painter)
    {
        List<string> title = painter.Wrap(_title, (int)List.Width);
        List<string> speech = painter.Wrap(_speech, (int)List.Width);
        _speechHeight = title.Count * LineHeight + TextGap;
        if (_speech.Length > 0)
            _speechHeight += speech.Count * LineHeight + TextGap;
        float width = List.Width + Inset * 2.0f;
        float height = MeasurePanel();
        float x = MathF.Floor((Frame.Width - width) / 2.0f);
        float y = MathF.Floor(CompactTop(height));
        MenuLegacyArt.Panel(painter, x, y, x + width, y + height, 1.0f);
        float next = Write(painter, title, x + Inset, y + Inset);
        if (_speech.Length > 0)
            next = Write(painter, speech, x + Inset, next);
        List.Place(x + Inset, next, List.ContentHeight());
        List.Draw(painter, 1.0f);
    }

    private static float Write(MenuPainter painter, List<string> lines, float x, float y)
    {
        foreach (string line in lines)
        {
            painter.Text(line, (int)x, (int)y, MenuLegacyArt.DefaultLabel, false);
            y += LineHeight;
        }

        return y + TextGap;
    }

    private float MeasurePanel() => _speechHeight + List.ContentHeight() + Inset * 2.0f;

    private void AddChoice(int row, string line) => List.AddButton(row, L10N.GetJavaString(Lines + line));

    private void HearTerms()
    {
        if (Minecraft.GetInstance().LocalPlayers[PlayerId] is not { } player)
            return;
        _speech = L10N.GetJavaString(ChallengeKey);
        List.Clear();
        int medals = VictoryMedals.Count(player.Inventory);
        if (medals >= ValkyrieQueen.MedalPrice)
            AddChoice(AcceptRow, "have_medals");
        else
            List.AddButton(AcceptRow,
                $"{L10N.GetJavaString(Lines + "no_medals")} ({medals}/{ValkyrieQueen.MedalPrice})");
        AddChoice(WithdrawRow, "deny_fight");
    }

    private void Reply(QueenRequest request)
    {
        if (Minecraft.GetInstance().LocalPlayers[PlayerId]?.PacketListener is { } listener)
            ClientPlayNetworking.Send(listener, QueenTalks.AnswerChannel,
                PacketByteBufs.Create().WriteVarInt(_queen).WriteVarInt((int)request));
        NavigateBack();
    }
}
