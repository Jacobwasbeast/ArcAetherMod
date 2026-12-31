using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Moas;

internal static class MoaBreeds
{
    private const string PlainSaddle = "moa_saddle";
    private const int StaffUses = 100;

    private static MoaBreed[] s_all;
    private static int s_totalWeight;

    internal static Item NatureStaff { get; private set; }

    internal static MoaBreed Black { get; private set; }

    internal static IReadOnlyList<MoaBreed> All => s_all;

    internal static void Register()
    {
        Black = new MoaBreed("black", "black_moa_saddle", 8, 25, 0x222222);
        s_all = new[]
        {
            new MoaBreed("blue", PlainSaddle, 3, 100, 0x7777FF), new("white", PlainSaddle, 4, 50, 0xFFFFFF), Black
        };
        foreach (MoaBreed breed in s_all)
            s_totalWeight += breed.Weight;
        NatureStaff = AetherRegistry.AddItem("nature_staff",
            new Item().SetMaxStackSize(1).HandEquipped().SetMaxDamage(StaffUses),
            AetherShelves.EquipmentAndUtilities);
    }

    internal static int IndexOf(MoaBreed breed) => System.Array.IndexOf(s_all, breed);

    internal static MoaBreed Find(string id, Random random)
    {
        foreach (MoaBreed breed in s_all)
            if (breed.Id == id)
                return breed;
        return Pick(random);
    }

    internal static MoaBreed Pick(Random random)
    {
        int roll = random.NextInt(s_totalWeight);
        foreach (MoaBreed breed in s_all)
        {
            roll -= breed.Weight;
            if (roll < 0)
                return breed;
        }
        return s_all[0];
    }
}
