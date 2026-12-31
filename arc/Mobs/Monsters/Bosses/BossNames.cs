using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcAether.Mobs.Monsters.Bosses;

internal static class BossNames
{
    private const int FewestMiddles = 2;
    private const int ExtraMiddles = 2;
    private const string Pause = ", ";
    private const string RareSunSpirit = "Karthuul";

    private static readonly string[] s_valkyrieFirst = { "Signy", "Har", "Her", "Gon", "Sko", "Hil" };
    private static readonly string[] s_valkyrieMiddle = { "fjo", "ska", "bri", "" };
    private static readonly string[] s_valkyrieLast = { "tur", "pul", "dul", "gul", "or" };

    private static readonly string[] s_first =
    {
        "Del", "Ros", "Per", "Cyn", "Flar", "Ba", "Lab", "Az", "Ob", "Al", "Pas", "Nun", "Ur", "Ter", "Jar", "Est",
        "Car", "Houl", "In", "Kop", "Shot", "Vast", "Ael", "Skal", "Geld", "Er", "Sald", "Sar", "Binthe", "Haur",
        "Syn", "Kren", "Verd", "Pav", "Mart", "Yal", "Kor", "Lar", "Mel", "Claune", "For", "Rusk", "Pan", "Dir",
        "Chies", "Kil", "Odas", "Toc", "Plag", "Uld", "Yar", "Win", "Ry", "Harg", "Ty", "Druc", "Vald", "Keld", "Ar",
        "Das", "Klab", "Wearn", "Pes", "Art", "Na", "Harab", "Cal", "Ha", "Nev", "Wy", "Las", "Jes", "Kir", "Oc",
        "Brow", "Nist", "Var", "Lor", "Naut", "Hab", "Ard", "Vard", "Nor", "Tes", "Rol", "Ge", "Daf", "Tral", "Scaun",
        "Kol", "Star", "Ald", "Nap", "Loc", "Cor", "Chy", "Hy", "Har", "Char", "Bay", "Rald", "Yas", "Grave", "Dras",
        "Sep", "Shy", "Eth", "El", "Crac", "Hob", "Zol", "Bel", "Bar", "Zald", "Hal", "Ryle", "Obr", "Dain", "Jast",
        "Mold", "Bae", "As", "Ki", "Val", "Par", "Ash", "Ost", "Haith", "I", "Ca", "Vad", "Ro", "Dez", "Kuv", "Vab",
        "Dar", "Ral", "Mar", "Quarne", "Pulg", "Hor", "Ka", "Quer", "And", "Ny", "Ym", "Wal", "Tarl", "Vart", "Pro",
    };

    private static readonly string[] s_middle =
    {
        "cath", "yd", "rik", "nal", "y", "ro", "stead", "carn", "tak", "chean", "ain", "ak", "loc", "ras", "ien",
        "cuth", "alen", "is", "carad", "acy", "la", "asc", "arn", "ayn", "sene", "art", "lyn", "cam", "mel", "ly",
        "eas", "il", "oller", "bin", "a", "astar", "tuny", "iera", "aldy", "ene", "in", "yne", "id", "aur", "era",
        "fyn", "om", "sume", "ir", "que", "warty", "tan", "warne", "tar", "lene", "ron", "valer", "war", "ant", "iam",
        "ew", "am", "ime", "varn", "orn", "quent", "geth", "aver", "car", "lin", "luth", "as", "gant", "gine",
        "carth", "ayne", "asty", "arik", "lir", "on", "codd", "az", "tyne", "wat", "erry", "aryne", "ert", "quin",
        "rath", "ame", "tin", "ter", "quine", "arth", "arne", "eth", "zane", "gar", "an", "yn", "gayn", "ax", "ast",
        "azer", "ont", "or", "ian", "gur", "et", "er", "im", "dar", "end", "doth", "en", "aller", "reth", "juin",
        "arny", "un", "len", "ere", "ane", "aryn", "dy", "gary", "arry", "arty", "ydd", "ris", "ar", "ance", "hen",
        "el", "air", "rum",
    };

    private static readonly string[] s_last =
    {
        "cath", "carth", "ayne", "yd", "arik", "asty", "rik", "lir", "dor", "nal", "on", "codd", "y", "ber", "ro",
        "stead", "ta", "tyne", "wat", "carn", "erry", "chean", "ain", "aryne", "al", "ak", "ert", "ras", "ien",
        "alen", "is", "acy", "la", "ame", "ter", "arn", "quine", "ayn", "sene", "art", "arth", "lyn", "mel", "arne",
        "ern", "eth", "ly", "zane", "se", "gar", "eas", "ty", "an", "il", "yn", "oller", "gayn", "a", "bin", "iel",
        "azer", "astar", "tuny", "ont", "iera", "aldy", "ene", "ian", "or", "in", "sa", "yne", "era", "er", "fyn",
        "im", "dar", "sume", "doth", "en", "aller", "ir", "reth", "que", "arny", "ney", "warty", "un", "juin", "nik",
        "warne", "ere", "yr", "lene", "ane", "valer", "war", "ant", "iam", "ew", "dy", "aryn", "gary", "ime", "varn",
        "orn", "tha", "arty", "quent", "arry", "aver", "geth", "car", "lin", "ydd", "ris", "nyd", "ance", "luth",
        "ar", "dal", "gant", "el", "tyn", "air", "gine", "boo",
    };

    internal static string MakeValkyrie(Random random)
    {
        string name = Pick(s_valkyrieFirst, random);
        if (name != s_valkyrieFirst[0])
            name += Pick(s_valkyrieMiddle, random) + Pick(s_valkyrieLast, random);
        return name + Pause + L10N.GetJavaString("gui.aether.queen.title");
    }

    internal static string MakeSunSpirit(Random random)
    {
        string title = L10N.GetJavaString("gui.aether.sun_spirit.title");
        return random.NextInt(s_first.Length + 1) == 0 ? RareSunSpirit + Pause + title : MakeTitled(random, title);
    }

    internal static string MakeTitled(Random random, string title)
    {
        string name = Pick(s_first, random);
        for (int left = FewestMiddles + random.NextInt(ExtraMiddles); left > 0; left--)
            name += Pick(s_middle, random);
        return name + Pick(s_last, random) + Pause + title;
    }

    private static string Pick(string[] parts, Random random) => parts[random.NextInt(parts.Length)];
}
