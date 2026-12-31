using ConsolesForever.Core;
using ConsolesForever.Levels.Generation.Structures.Templates;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Io;
using System.Collections.Generic;
using System.IO.Compression;
using System.IO;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcAether.Dungeons.Templates;

internal sealed class DungeonTemplate
{
    private const string FloodedTag = "flooded";
    private const string MarkerTag = "metadata";

    private readonly StructureTemplate _source = new();
    private readonly List<TemplateBlock> _blocks = new();
    private readonly List<TemplateMarker> _markers = new();

    internal DungeonTemplate(byte[] file)
    {
        _source.Load(NbtIo.ReadCompressed(new ByteArrayInputStream(Unzip(file))));
        foreach (PaletteBlock block in _source.JavaPalettes[0])
        {
            if (block.State.GetBlock() == GameBlocks.StructureBlock)
                _markers.Add(new TemplateMarker(block.Nbt.GetString(MarkerTag), block.Pos));
            else
                _blocks.Add(new TemplateBlock(block.Pos, block.State,
                    block.Nbt != null && block.Nbt.Contains(FloodedTag)));
        }

        _source.BlockInfos.Clear();
        _source.ClearJavaPalettes();
    }

    internal BlockPos Size => _source.Size;

    internal IReadOnlyList<TemplateBlock> Blocks => _blocks;

    internal IReadOnlyList<TemplateMarker> Markers => _markers;

    internal BoundingBox GetBox(BlockPos corner, JavaPlacement placement) =>
        _source.GetBoundingBox(corner, placement);

    private static byte[] Unzip(byte[] file)
    {
        using var packed = new GZipStream(new MemoryStream(file), CompressionMode.Decompress);
        using var plain = new MemoryStream();
        packed.CopyTo(plain);
        return plain.ToArray();
    }
}
