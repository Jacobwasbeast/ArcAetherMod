using System.Collections.Generic;
using Arc.Api.Resource;

namespace ArcAether.Dungeons.Templates;

internal static class DungeonTemplates
{
    private const string Folder = "structure/";
    private const string Extension = ".nbt";

    private static readonly Dictionary<string, DungeonTemplate> s_loaded = new();

    internal static DungeonTemplate Get(string name)
    {
        lock (s_loaded)
        {
            if (s_loaded.TryGetValue(name, out DungeonTemplate template))
                return template;
            IResourceManager files = ResourceManagerHelper.Get(ResourceType.ServerData).GetResourceManager();
            template = new DungeonTemplate(files.GetResource(AetherRegistry.Id(Folder + name + Extension)).GetBytes());
            s_loaded.Add(name, template);
            return template;
        }
    }
}
