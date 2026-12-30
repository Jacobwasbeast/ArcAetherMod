using System;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcAether.Machines;

internal sealed class RefiningResultSlot : Slot
{
    private readonly RefiningBook _book;
    private readonly Player _player;
    private int _taken;

    internal RefiningResultSlot(RefiningBook book, Player player, IContainer container) : base(container,
        RefiningBlockEntity.ResultSlot, 0, 0)
    {
        _book = book;
        _player = player;
    }

    public override bool MayPlace(ItemInstance item) => false;

    public override bool MayCombine(ItemInstance item) => false;

    public override ItemInstance Remove(int count)
    {
        if (HasItem())
            _taken += Math.Min(count, GetItem().GetCount());
        return base.Remove(count);
    }

    public override ItemInstance OnTake(Player player, ItemInstance item)
    {
        CheckTakeAchievements(item);
        base.OnTake(player, item);
        return item;
    }

    public override void OnQuickCraft(ItemInstance item, int count)
    {
        _taken += count;
        CheckTakeAchievements(item);
    }

    public override void CheckTakeAchievements(ItemInstance item)
    {
        item.OnCraftedBy(_player.Level, _player, _taken);
        if (!_player.Level.IsClientSide)
            Reward(_taken * _book.GetExperience(item.GetItem()));
        _taken = 0;
    }

    private void Reward(float experience)
    {
        Level level = _player.Level;
        int left = (int)experience;
        if (level.Random.NextFloat() < experience - left)
            ++left;
        while (left > 0)
        {
            int value = ExperienceOrb.GetExperienceValue(left);
            left -= value;
            level.AddEntity(new ExperienceOrb(level, _player.X, _player.Y + 0.5, _player.Z + 0.5, value));
        }
    }
}
