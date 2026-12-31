using System;
using Arc.Api.Achievements;
using Arc.Api.Registries;
using Arc.Api.Util;
using ArcAether.Sounds;
using ConsolesForever.Items;
using ConsolesForever.Sounds;
using ConsolesForever.Stats;

namespace ArcAether.Feats;

internal sealed class FeatPage
{
    private const string TextPrefix = "advancement.aether.";
    private const string DescriptionSuffix = ".desc";

    private readonly AchievementPage _page;

    internal FeatPage(string name, string icon) =>
        _page = ArcAchievements.RegisterPage(AetherRegistry.Id(name), new ItemInstance(FindItem(icon)));

    internal static Item FindItem(string name)
    {
        var id = new Identifier(name.Contains(':') ? name : AetherMod.Id + ":" + name);
        return Registry.Items.Get(id) ?? throw new ArgumentException("There is no item " + name);
    }

    internal FeatMark Add(string name, string icon, bool isHidden = false) =>
        Add(name, icon, AetherSounds.FeatChime, isHidden);

    internal FeatMark Add(string name, string icon, SoundEvent chime, bool isHidden = false) =>
        new(name, AddAchievement(name, icon, chime, isHidden));

    internal void AddFound(string name, string icon, params string[] items)
    {
        FeatMark mark = Add(name, icon);
        foreach (string item in items)
            FoundItems.Add(item, mark);
    }

    internal void AddSet(string name, string icon, bool isHidden, params string[] items)
    {
        var steps = new AchievementStep[items.Length];
        for (int i = 0; i < items.Length; ++i)
        {
            Stat stat = ArcAchievements.RegisterStat(AetherRegistry.Id(name + "_" + items[i]));
            steps[i] = new AchievementStep(new ItemInstance(FindItem(items[i])), stat);
            FoundItems.Add(items[i], new FeatMark(name + "/" + items[i], stat));
        }

        AddAchievement(name, icon, AetherSounds.FeatChime, isHidden).SetGoal(new AchievementGoal(steps));
    }

    private Achievement AddAchievement(string name, string icon, SoundEvent chime, bool isHidden)
    {
        string title = TextPrefix + name;
        Achievement achievement = ArcAchievements.Register(AetherRegistry.Id(name), _page,
            new Achievement(new ItemInstance(FindItem(icon)))
            {
                Title = title,
                Description = title + DescriptionSuffix,
                IsHidden = isHidden
            });
        if (chime != null)
            FeatChimes.Set(achievement, chime);
        return achievement;
    }
}
