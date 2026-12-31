using ConsolesForever.Nbt;

namespace ArcAether.Mobs.Animals;

internal sealed class CarriedAerbunny
{
    private readonly Aerbunny _aerbunny;
    private readonly CompoundTag _saved;

    internal CarriedAerbunny(Aerbunny aerbunny) => _aerbunny = aerbunny;

    internal CarriedAerbunny(CompoundTag saved) => _saved = saved;

    internal CompoundTag Save()
    {
        if (_aerbunny == null)
            return _saved;
        var tag = new CompoundTag();
        _aerbunny.SaveAsPassenger(tag);
        return tag;
    }
}
