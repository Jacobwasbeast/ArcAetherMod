using Arc.Api.Brigadier.Builder;
using Arc.Api.Command;
using ConsolesForever.Server.Commands;
using ConsolesForever.Server.Commands.Chat;
using ConsolesForever.Server.Levels;
using ConsolesForever.Util.Text;

namespace ArcAether.Time;

internal static class EternalDayCommand
{
    private const int Done = 1;
    private const string Texts = "commands.aether.capability.time.eternal_day.";

    internal static void Register() => CommandRegistrationCallback.Event.Register((dispatcher, _) =>
        dispatcher.Register(CommandManager.Literal(AetherMod.Id).Then(CommandManager.Literal("eternal_day")
            .Requires(source => source.HasPermissionLevel((int)ChatCommandPermission.Operator))
            .Then(CommandManager.Literal("set").Then(BuildChoice(true)).Then(BuildChoice(false)))
            .Then(CommandManager.Literal("query").Executes(context => Answer(context.GetSource(), "query"))))));

    private static LiteralArgumentBuilder<CommandSource> BuildChoice(bool isEternal) =>
        CommandManager.Literal(Name(isEternal)).Executes(context => Set(context.GetSource(), isEternal));

    private static int Set(CommandSource source, bool isEternal)
    {
        if (source.Level is ServerLevel level && AetherClocks.Find(level) is { } clock)
        {
            clock.SetEternalDay(isEternal);
            AetherClocks.Share(level, clock);
        }

        return Answer(source, "set");
    }

    private static int Answer(CommandSource source, string text)
    {
        if (source.Level is ServerLevel level && AetherClocks.Find(level) is { } clock)
            source.SendFeedback(L10N.GetJavaString(Texts + text).Replace("%s", Name(clock.IsEternalDay)), true);
        return Done;
    }

    private static string Name(bool isEternal) => isEternal ? "true" : "false";
}
