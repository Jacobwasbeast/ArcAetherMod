using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items.Materials;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcAether.Mobs.Monsters.Whirlwinds;

public sealed class PassiveWhirlwind : Whirlwind
{
    private const int White = 0xFFFFFF;
    private const int SpecksPerTick = 2;
    private const float FullShade = 255.0f;

    public PassiveWhirlwind(Level level) : base(level)
    {
    }

    internal override MobKind Kind => AetherMonsters.Whirlwind;

    protected override int FirstColour => White;

    protected override int Specks => SpecksPerTick;

    protected override ParticleType Speck => AetherMonsters.WhirlwindSpeck;

    protected override ResourceLocation Junk => AetherMonsters.WhirlwindJunk;

    public override bool MobInteract(Player player, InteractionHand hand)
    {
        if (!player.Abilities.Instabuild || DyeItem.GetColor(player.GetItemInHand(hand).GetItem()) is not { } dye)
            return base.MobInteract(player, hand);
        float[] shades = Sheep.GetColorArray(dye);
        if (!Level.IsClientSide)
            Colour = (int)(shades[0] * FullShade) << 16 | (int)(shades[1] * FullShade) << 8 |
                     (int)(shades[2] * FullShade);
        return true;
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder holder) =>
        holder.Player.Abilities.Instabuild && DyeItem.IsDye(holder.ItemInstance.GetItem())
            ? StringId.TooltipsDye
            : base.GetInteractTooltip(holder);
}
