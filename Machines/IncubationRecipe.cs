using System.Collections.Generic;
using Arc.Api.Recipes;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcAether.Machines;

internal sealed class IncubationRecipe : MachineRecipe
{
    private const float FullTurn = 360.0f;

    private readonly ResourceLocation _mob;
    private readonly CompoundTag _tag;

    private IncubationRecipe(List<Item> inputs, ResourceLocation mob, CompoundTag tag, int ticks) : base(inputs,
        ticks)
    {
        _mob = mob;
        _tag = tag;
    }

    internal static IncubationRecipe Read(JsonValue json) => new(
        IngredientRegistry.Resolve(JavaData.JsonMember(json, "ingredient")),
        new ResourceLocation(JavaData.JsonString(json, "entity")),
        TagParser.ParseCompound(JavaData.JsonString(json, "tag")), (int)JavaData.JsonNumber(json, "ticks", 0.0));

    internal void Hatch(Level level, BlockPos pos, ItemInstance egg)
    {
        if (EntityIO.NewEntity(_mob, level) is not Mob mob)
            return;
        mob.MoveTo(pos.X + 0.5, pos.Y, pos.Z + 0.5, level.Random.NextFloat() * FullTurn, 0.0f);
        mob.FinalizeMobSpawn(level.GetCurrentDifficultyAt(pos), null, "");
        mob.ReadAdditionalSaveData(_tag);
        if (egg.HasCustomHoverName())
            mob.SetCustomName(egg.GetHoverNameUnfiltered(), egg.GetOwnerUUID(), egg.WasCreatedByRestrictedPlayer());
        level.AddEntity(mob);
    }
}
