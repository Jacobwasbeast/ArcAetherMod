using ArcAether.Materials;
using ArcAether.Mobs.Goals;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Text;

namespace ArcAether.Mobs.Monsters.Valkyries;

public sealed class Valkyrie : AetherMonster, IValkyrie
{
    private const string AngerTag = "AngryAt";
    private const string Lines = "gui.aether.valkyrie.dialog.";
    private const int LineCount = 3;
    private const int ChatPause = 60;
    private const int PuffCount = 5;
    private const int LungePause = 30;
    private const int TargetOdds = 10;
    private const int ManyMedals = 10;
    private const int SomeMedals = 5;
    private const float FullTurn = 180.0f;
    private const double Lift = 0.0225;
    private const double NearDistance = 3.0;
    private const double Health = 50.0;
    private const double Strength = 10.0;
    private const double Sight = 16.0;
    private const double Steadiness = 0.25;

    private static EntityDataAccessor<bool> s_isGrounded;

    private readonly WorstAttackerGoal _grudges;
    private string _enemy = string.Empty;
    private int _chatPause;

    internal Valkyrie(Level level) : base(level)
    {
        Flight = new ValkyrieFlight(this, s_isGrounded, Lift);
        MoveControl = new ValkyrieMoveControl(this);
        if (level.IsClientSide)
            return;
        _grudges = new WorstAttackerGoal(this);
        TargetSelector.AddGoal(1, _grudges, true);
        TargetSelector.AddGoal(3,
            new NearestAttackableTargetGoal(this, typeof(Player), TargetOdds, false, false,
                new PreyFilter(IsEnemy), false, false), true);
        ValkyrieGoals.Add(this, this, LungePause);
    }

    internal ValkyrieFlight Flight { get; }

    ValkyrieFlight IValkyrie.Flight => Flight;

    internal override MobKind Kind => ValkyrieKinds.Valkyrie;

    internal static void DefineData() => s_isGrounded = SynchedEntityData.DefineId(ValkyrieKinds.Valkyrie.GameType,
        EntityType.Monster, EntityDataSerializers.Boolean);

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_isGrounded, true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.AttackDamage).SetBaseValue(Strength);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(ValkyrieGoals.Stride);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(Sight);
        GetAttribute(SharedMonsterAttributes.KnockbackResistance).SetBaseValue(Steadiness);
    }

    public bool AppearNear(Entity target) => Flight.AppearNear(target, NearDistance, null);

    public override void Tick()
    {
        base.Tick();
        Flight.Tick();
    }

    public override void Travel(float xxa, float yya, float zza)
    {
        Flight.PrepareToMove();
        base.Travel(xxa, yya, zza);
        Flight.FinishMove();
    }

    public override void JumpFromGround()
    {
        base.JumpFromGround();
        Flight.IsGrounded = false;
    }

    public override void CustomServerAiStep()
    {
        base.CustomServerAiStep();
        if (_chatPause > 0)
            _chatPause--;
        if (GetTarget() is Player { } player)
            _enemy = player.IsDeadOrDying() ? string.Empty : player.GetUUID();
    }

    public override bool MobInteract(Player player, InteractionHand hand)
    {
        if (hand != InteractionHand.MainHand || GetTarget() != null)
            return false;
        LookAt(player, FullTurn, FullTurn);
        if (Level.IsClientSide || _chatPause > 0)
            return false;
        ItemInstance held = player.GetItemInHand(hand);
        Chat(player, held.GetItem() == AetherTreasures.VictoryMedal
            ? Lines + "medal." + RateMedals(held.GetCount())
            : PickLine(string.Empty));
        PlaySound(ValkyrieKinds.ValkyrieInteract, 1.0f, GetVoicePitch());
        _chatPause = ChatPause;
        return false;
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder holder) =>
        base.GetInteractTooltip(holder) ?? TalkPrompt;

    public override bool Hurt(DamageSource source, float amount)
    {
        bool isHurt = base.Hurt(source, amount);
        if (Level.IsClientSide || source.GetEntity() is not LivingEntity attacker)
            return isHurt;
        if (isHurt)
            _grudges.Blame(attacker, amount);
        if (attacker is Player player && GetTarget() == null && Level.GetDifficulty() != Difficulty.Peaceful &&
            GetHealth() > 0.0f)
            Chat(player, PickLine("attack."));
        return isHurt;
    }

    public override void SetTarget(LivingEntity target)
    {
        base.SetTarget(target);
        SetAggressive(target != null);
    }

    public override void SetAggressive(bool aggressive) => base.SetAggressive(aggressive || GetTarget() != null);

    public override bool DoHurtTarget(Entity target)
    {
        bool isHurt = base.DoHurtTarget(target);
        if (target is Player player && player.GetHealth() <= 0.0f)
            Chat(player, PickLine("playerdeath."));
        return isHurt;
    }

    public override void Die(DamageSource source)
    {
        if (!Level.IsClientSide)
        {
            if (source.GetEntity() is Player player)
                Chat(player, PickLine("defeated."));
            Level.BroadcastEntityEvent(this, Puffs.EventId, 0);
        }

        base.Die(source);
    }

    public override void HandleEntityEvent(byte @event, int data)
    {
        if (@event == Puffs.EventId)
            Puffs.Surround(this, PuffCount);
        else
            base.HandleEntityEvent(@event, data);
    }

    public override bool CanRide(Entity vehicle) => false;

    public override bool ShouldDespawnInPeaceful() => false;

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutString(AngerTag, _enemy);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        _enemy = tag.GetString(AngerTag);
    }

    private bool IsEnemy(Entity entity) => entity is Player player && player.GetUUID() == _enemy;

    private string PickLine(string topic) => Lines + topic + (Random.NextInt(LineCount) + 1);

    private static int RateMedals(int count) => count >= ManyMedals ? 1 : count >= SomeMedals ? 2 : 3;

    private static void Chat(Player player, string key) => player.DisplayClientMessage(
        L10N.GetJavaString(key).Replace("%s", player.GetDisplayName()), true);
}
