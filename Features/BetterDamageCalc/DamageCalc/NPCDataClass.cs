namespace YuBellQoL.Features.BetterDamageCalc.DamageCalc;

public class NPCDataClass
{
    public NPCDataClass()
    {
        this.ProjDmg = new Dictionary<string, int>();
        this.MeleeDmg = new Dictionary<int, int>();
        this.SegmentType = -1;
        this.TotalLife = 0;
        this.TotalDamage = 0;
        this.TotalDamageIncludeSegs = 0;
    }

    ~NPCDataClass()
    {
        this.ProjDmg.Clear();
        this.MeleeDmg.Clear();
        this.SegmentType = -1;
        this.TotalLife = 0;
        this.TotalDamage = 0;
        this.TotalDamageIncludeSegs = 0;
    }

    public Dictionary<string, int> ProjDmg;

    public Dictionary<int, int> MeleeDmg;

    public int SegmentType;

    public int TotalLife;

    public int TotalDamage;

    public int TotalDamageIncludeSegs;
}
