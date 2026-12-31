using Arc.Api.Tags;
using ArcAether.Mobs.Goals;
using ArcAether.Mobs.Monsters.Valkyries;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;

namespace ArcAether.Mobs.Monsters.Bosses;

public sealed class ValkyrieQueen : DungeonBoss, IValkyrie
{
    internal const int MedalPrice = 10;

    private const string ReadyTag = "Ready";
    private const string Lines = "gui.aether.queen.dialog.";
    private const int PuffCount = 5;
    private const int TargetOdds = 10;
    private const float FullTurn = 180.0f;
    private const double Lift = 0.055;
    private const double NearDistance = 7.0;
    private const double Health = 500.0;
    private const double Strength = 13.5;
    private const double Sight = 28.0;

    private static EntityDataAccessor<bool> s_isGrounded;


    private readonly RoomBreaker _breaker;
    private readonly QueenCrusher _crusher;
    private bool _isReady;
    private bool _isShot;

    internal ValkyrieQueen(Level level) : base(level)
    {
        Flight = new ValkyrieFlight(this, s_isGrounded, Lift);
        MoveControl = new ValkyrieMoveControl(this);
        if (level.IsClientSide)
            return;
        _breaker = new RoomBreaker(this, "valkyrie_queen_unbreakable");
        _crusher = new QueenCrusher(this, _breaker);
        GoalSelector.AddGoal(1, new QueenTalkGoal(this), true);
        GoalSelector.AddGoal(1, new QueenRescueGoal(this), true);
        GoalSelector.AddGoal(2, new ThunderCrystalGoal(this), true);
        TargetSelector.AddGoal(3,
            new NearestAttackableTargetGoal(this, typeof(Player), TargetOdds, true, false,
                new PreyFilter(_ => IsFighting), false, false),
            true);
        ValkyrieGoals.Add(this, this, 0);
    }

    internal ValkyrieFlight Flight { get; }

    ValkyrieFlight IValkyrie.Flight => Flight;

    internal Player Visitor { get; set; }

    internal override MobKind Kind => DungeonBosses.ValkyrieQueen;

    private protected override SoundEvent SpeechSound => DungeonBosses.QueenInteract;

    internal static void DefineData() => s_isGrounded = SynchedEntityData.DefineId(
        DungeonBosses.ValkyrieQueen.GameType, EntityType.Monster, EntityDataSerializers.Boolean);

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
    }

    public bool AppearNear(Entity target) => Flight.AppearNear(target, NearDistance, Room?.Bounds);

    public override void Tick()
    {
        base.Tick();
        if (!Level.IsClientSide && GetTarget() != null)
            _crusher.Tick();
        Evaporate();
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

    public override bool MobInteract(Player player, InteractionHand hand)
    {
        if (hand != InteractionHand.MainHand || Level.IsClientSide || IsFighting)
            return false;
        if (_isReady)
        {
            SpeakToRoom(Lines + "ready");
            return true;
        }

        LookAt(player, FullTurn, FullTurn);
        if (Visitor != null || player is not ServerPlayer visitor)
            return true;
        PlaySound(SpeechSound, 1.0f, GetVoicePitch());
        QueenTalks.Open(visitor, this, Title);
        Visitor = visitor;
        return true;
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder holder) =>
        base.GetInteractTooltip(holder) ?? TalkPrompt;

    internal void Answer(Player visitor, QueenRequest request)
    {
        Visitor = null;
        switch (request)
        {
            case QueenRequest.Ask:
                Speak(visitor, Lines + "answer");
                break;
            case QueenRequest.Challenge:
                Consider(visitor);
                break;
            case QueenRequest.Withdraw:
                Speak(visitor, Lines + "deny_fight");
                break;
            default:
                Speak(visitor, Lines + "goodbye");
                break;
        }
    }

    public override bool Hurt(DamageSource source, float amount)
    {
        if (source.BypassInvulFlag)
            return base.Hurt(source, amount);
        if (!_isReady || Level.IsClientSide || source.GetEntity() is not LivingEntity attacker ||
            Level.GetDifficulty() == Difficulty.Peaceful || !CanBeFoughtBy(attacker) || !TakeHit(source, amount))
            return false;
        Blame(source, amount);
        if (IsFighting || GetHealth() <= 0.0f)
            return true;
        SpeakToRoom(Lines + "fight");
        Rouse();
        return true;
    }

    public override void Knockback(Entity attacker, float strength, double x, double z)
    {
        if (!_isShot)
            base.Knockback(attacker, strength, x, z);
    }

    public override bool DoHurtTarget(Entity target)
    {
        bool isHurt = base.DoHurtTarget(target);
        if (target is Player player && player.GetHealth() <= 0.0f)
            Speak(player, Lines + "playerdeath");
        return isHurt;
    }

    public override void Die(DamageSource source)
    {
        if (!Level.IsClientSide)
        {
            SpeakToRoom(Lines + "defeated");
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

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean(ReadyTag, _isReady);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        _isReady = tag.GetBoolean(ReadyTag);
    }

    private protected override string MakeName() => BossNames.MakeValkyrie(Random);

    private protected override bool DriesUp(BlockState state) =>
        base.DriesUp(state) && !_breaker.Spares(state);

    private bool TakeHit(DamageSource source, float amount)
    {
        _isShot = source.Projectile;
        bool isHurt = base.Hurt(source, amount);
        _isShot = false;
        return isHurt;
    }

    private void Consider(Player visitor)
    {
        if (Level.GetDifficulty() == Difficulty.Peaceful)
        {
            Speak(visitor, Lines + "peaceful");
            return;
        }

        if (!VictoryMedals.Take(visitor.Inventory, MedalPrice))
        {
            Speak(visitor, Lines + "no_medals");
            return;
        }

        SpeakToRoom(Lines + "begin");
        _isReady = true;
    }
}
