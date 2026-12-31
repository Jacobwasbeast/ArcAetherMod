using ArcAether.Dungeons;
using ArcAether.Mobs.Goals;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Bosses;
using ConsolesForever.Entities.Players;
using ConsolesForever.GameRules;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Commands.Chat;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcAether.Mobs.Monsters.Bosses;

public abstract class DungeonBoss : AetherMonster
{
    private const int Experience = 50;
    private const int ChatPause = 15;
    private const float HearingRange = 16.0f;
    private const string TooFarKey = "gui.aether.boss.too_far";

    private readonly ServerBossEvent _bar;
    private readonly WorstAttackerGoal _grudges;
    private int _chatCooldown;

    protected DungeonBoss(Level level) : base(level)
    {
        SetPersistenceRequired(true);
        if (level.IsClientSide)
            return;
        _bar = new ServerBossEvent(Kind.NameKey, "", BossBarColor.Red, BossBarOverlay.Progress);
        _bar.SetPlayBossMusic(true);
        _bar.SetVisible(false);
        _grudges = new WorstAttackerGoal(this);
        TargetSelector.AddGoal(1, _grudges, true);
    }

    internal BossRoom Room { get; private set; }

    internal bool IsFighting => _bar is { Visible: true };

    private protected string Title => _bar.Name.Length > 0 ? _bar.Name : L10N.GetJavaString(Kind.NameKey);

    private protected virtual SoundEvent SpeechSound => null;

    private protected abstract string MakeName();

    internal void Settle(BossRoom room) => Room = room;

    public override void CustomServerAiStep()
    {
        base.CustomServerAiStep();
        _bar.SetPercent(GetHealth() / GetMaxHealth());
        if (_chatCooldown > 0)
            _chatCooldown--;
        if (Room == null)
            return;
        Room.Watch(this, _bar);
        if (IsFighting && (Room.IsEmpty || !Room.Contains(this)))
            Rest();
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData data,
        string dataString)
    {
        if (!HasCustomName())
            _bar.SetName(MakeName());
        return base.FinalizeMobSpawn(difficulty, data, dataString);
    }

    public override void SetCustomName(string customName, string ownerUUID, bool namedByRestrictedPlayer)
    {
        base.SetCustomName(customName, ownerUUID, namedByRestrictedPlayer);
        _bar?.SetName(customName);
    }

    public override void StartSeenByPlayer(Player player)
    {
        base.StartSeenByPlayer(player);
        if (Room == null || Room.Counts(player))
            _bar.AddPlayer(player, 0);
    }

    public override void StopSeenByPlayer(Player player)
    {
        base.StopSeenByPlayer(player);
        _bar.RemovePlayer(player);
    }

    public override void Die(DamageSource source)
    {
        base.Die(source);
        if (Level.IsClientSide)
            return;
        _bar.SetPercent(0.0f);
        Room?.Unlock(Level);
    }

    public override void Remove()
    {
        base.Remove();
        _bar?.RemoveAllPlayers();
    }

    public override int GetExperienceReward(Player player) => Experience;

    public override void SetAggressive(bool aggressive) => base.SetAggressive(aggressive || IsFighting);

    public override void CheckDespawn()
    {
    }

    public override bool ShouldDespawnInPeaceful() => false;

    public override bool RemoveWhenFarAway() => false;

    public override bool CanChangeDimensions() => false;

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean("BossFight", IsFighting);
        tag.PutString("BossName", _bar.Name);
        if (Room != null)
            tag.Put("Dungeon", Room.Save());
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        SetFighting(tag.GetBoolean("BossFight"));
        if (tag.Contains("BossName"))
            _bar.SetName(tag.GetString("BossName"));
        if (tag.Contains("Dungeon"))
            Room = BossRoom.Load(tag.GetCompound("Dungeon"));
    }

    internal virtual void Mourn(ServerPlayer player)
    {
    }

    private protected virtual void Rouse()
    {
        SetHealth(GetMaxHealth());
        SetFighting(true);
        Room?.SetOpen(Level, false);
    }

    private protected virtual void Rest()
    {
        SetFighting(false);
        SetTarget(null);
        if (Room == null)
            return;
        SetPos(Room.Origin.X, Room.Origin.Y, Room.Origin.Z);
        Room.SetOpen(Level, true);
    }

    private void SetFighting(bool isFighting)
    {
        _bar.SetVisible(isFighting);
        SetAggressive(isFighting);
    }

    private protected void Blame(DamageSource source, float damage)
    {
        if (!Level.IsClientSide && source.GetEntity() is LivingEntity attacker)
            _grudges.Blame(attacker, damage);
    }

    private protected bool CanBeFoughtBy(LivingEntity attacker)
    {
        if (Room == null || Room.HoldsInside(attacker))
            return true;
        Tell(attacker, TooFarKey);
        return false;
    }

    private protected void Tell(LivingEntity listener, string key)
    {
        if (listener is not Player player || Level.IsClientSide || _chatCooldown > 0)
            return;
        _chatCooldown = ChatPause;
        player.DisplayClientMessage(L10N.GetJavaString(key), true);
    }

    private protected void Speak(Player listener, string key)
    {
        if (listener is ServerPlayer player)
            ChatCommands.Reply(player, $"§f[§e{Title}§f]: {L10N.GetJavaString(key)}");
        PlaySound(SpeechSound, 1.0f, GetVoicePitch());
    }

    private protected void SpeakToRoom(string key)
    {
        foreach (Player player in Level.Players)
            if (IsHeardBy(player))
                Speak(player, key);
    }

    private protected void Announce(string text)
    {
        foreach (Player player in Level.Players)
            if (IsHeardBy(player))
                ChatCommands.Reply((ServerPlayer)player, text);
    }

    private protected void Evaporate()
    {
        if (Level.IsClientSide || !Level.GetGameRules().GetBoolean((int)GameRulesRule.Mobgriefing))
            return;
        Evaporate(
            new BlockPos(BoundingBox.MinX - 1.0, BoundingBox.MinY - 1.0, BoundingBox.MinZ - 1.0),
            new BlockPos(BoundingBox.MaxX, BoundingBox.MaxY, BoundingBox.MaxZ));
    }

    internal void Evaporate(BlockPos low, BlockPos high)
    {
        for (int x = low.X; x <= high.X; x++)
        for (int y = low.Y; y <= high.Y; y++)
        for (int z = low.Z; z <= high.Z; z++)
        {
            var pos = new BlockPos(x, y, z);
            if (DriesUp(Level.GetBlockState(pos)))
                Dry(pos);
        }
    }

    private bool IsHeardBy(Player player) =>
        Room == null ? DistanceTo(player) <= HearingRange : Room.Contains(player);

    private protected virtual bool DriesUp(BlockState state) => state.GetMaterial().IsLiquid();

    private void Dry(BlockPos pos)
    {
        Level.SetBlockAndUpdate(pos, Blocks.Air.DefaultBlockState);
        Puffs.At(Level, pos);
        Level.PlaySound(null, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, DungeonBosses.WaterEvaporate,
            SoundSource.Blocks, 0.5f, 2.6f + (Random.NextFloat() - Random.NextFloat()) * 0.8f, 16.0f);
    }
}
