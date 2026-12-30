using System.Collections.Generic;
using Arc;
using ArcAether.Weapons;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Items;

namespace ArcAether.Hooks;

[Mixin(typeof(ItemInstance))]
public static class WornWeaponHooks
{
    [Inject("GetAttributeModifiers", At.Return)]
    public static void Wearing(ItemInstance self, EquipmentSlot slot, ref CallbackInfo ci,
        ref Dictionary<AttributeId, AttributeModifier> result) => WeaponStrikes.ChangeDamage(self, result);
}
