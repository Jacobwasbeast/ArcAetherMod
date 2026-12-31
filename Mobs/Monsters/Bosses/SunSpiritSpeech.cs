using ConsolesForever.Levels;

namespace ArcAether.Mobs.Monsters.Bosses;

internal sealed class SunSpiritSpeech
{
    private const string Threat = "§c";
    private const string Challenge = "§6";
    private const int Dismissal = 1;
    private const int LastWarning = 8;
    private const int ChallengeLine = 9;
    private const int ReturnLine = 10;
    private const int Pause = 14;

    private readonly SunSpirit _spirit;
    private int _pause;

    internal SunSpiritSpeech(SunSpirit spirit) => _spirit = spirit;

    internal int Line { get; set; }

    internal void Tick()
    {
        if (_pause > 0)
            --_pause;
    }

    internal bool Continue()
    {
        if (_pause > 0)
            return false;
        _pause = Pause;
        if (_spirit.Level.GetDifficulty() == Difficulty.Peaceful)
        {
            _spirit.Say(Threat, "line" + Dismissal);
            return false;
        }

        int line = Line++;
        if (line == ChallengeLine)
        {
            _spirit.Say(Challenge, "line" + line);
            _spirit.AcceptChallenge();
        }
        else if (line > ChallengeLine)
        {
            _spirit.Say(Threat, "line" + ReturnLine);
            Line = ChallengeLine;
        }
        else if (line is 5 or 6 or 7)
        {
            _spirit.Say(Threat, "line" + line + ".1");
            _spirit.Say(Threat, "line" + line + ".2");
        }
        else
            _spirit.Say(Threat, "line" + line);

        return line <= LastWarning;
    }
}
