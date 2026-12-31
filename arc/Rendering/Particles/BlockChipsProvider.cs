using ConsolesForever.Blocks;
using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Particles.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Rendering.Particles;

internal sealed class BlockChipsProvider : ParticleProvider
{
    private readonly TerrainParticleProvider _chips = new();
    private readonly int[] _block;

    internal BlockChipsProvider(Block block) => _block = new[] { Block.GetStateId(block.DefaultBlockState) };

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params) => _chips.CreateParticle(type, level, x, y, z, xa, ya, za, _block);
}
