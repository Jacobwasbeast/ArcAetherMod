using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcAether.Presents;

public sealed class TntPresent : Entity
{
    private const string FuseTag = "Fuse";
    private const float Size = 0.98f;
    private const int FullFuse = 80;
    private const int ShortFuse = 10;
    private const double Toss = 0.02;
    private const double Hop = 0.2;
    private const double Gravity = 0.04;
    private const double Drag = 0.98;
    private const double GroundDrag = 0.7;
    private const double Bounce = -0.5;
    private const float BlastRadius = 1.0f;
    private const double BlastHeight = 0.0625;

    private static EntityDataAccessor<int> s_fuse;

    public TntPresent(Level level) : base(level, true)
    {
        FjDerivedCtorCalls();
        BlocksBuilding = true;
        SetSize(Size, Size);
    }

    internal TntPresent(Level level, double x, double y, double z) : this(level)
    {
        SetPos(x, y, z);
        double angle = level.Random.NextDouble() * Math.Tau;
        Xd = -Math.Sin(angle) * Toss;
        Yd = Hop;
        Zd = -Math.Cos(angle) * Toss;
        Fuse = ShortFuse;
        Xo = x;
        Yo = y;
        Zo = z;
    }

    internal int Fuse
    {
        get => EntityData.Get(s_fuse);
        private set => EntityData.Set(s_fuse, value, false);
    }

    internal static void DefineData() => s_fuse = SynchedEntityData.DefineId(AetherPresents.TntType.GetGameType(),
        EntityType.Entity, EntityDataSerializers.Int);

    public override ulong GetType() => AetherPresents.TntType.GetGameType();

    public override void DefineSynchedData() => EntityData.Define(s_fuse, FullFuse);

    public override bool MakeStepSound() => false;

    public override bool IsPickable() => !Removed;

    public override void Tick()
    {
        Xo = X;
        Yo = Y;
        Zo = Z;
        if (!IsNoGravity())
            Yd -= Gravity;
        Move(MoverType.Self, Xd, Yd, Zd, false);
        Xd *= Drag;
        Yd *= Drag;
        Zd *= Drag;
        if (OnGround)
        {
            Xd *= GroundDrag;
            Yd *= Bounce;
            Zd *= GroundDrag;
        }

        if (!Level.IsClientSide)
            BurnDown();
        else
            Level.AddParticle(ParticleType.ParticleSmoke, X, Y + 0.5, Z, 0.0, 0.0, 0.0, Array.Empty<int>());
    }

    public override void AddAdditonalSaveData(CompoundTag tag) => tag.PutShort(FuseTag, (short)Fuse);

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        if (tag.Contains(FuseTag))
            Fuse = tag.GetShort(FuseTag);
    }

    private void BurnDown()
    {
        if (--Fuse > 0)
        {
            UpdateInWaterState();
            return;
        }

        Remove();
        Level.Explode(this, X, Y + BbHeight * BlastHeight, Z, BlastRadius, false, true, false, false, false, -1.0f);
    }
}
