namespace YuBellQoL.Feature.BetterDamageCalc.DamageCalc;

public static class DamageData
{
    public static void Initialize()
    {
        IsBosses = false;
        TotalHit = 0;
        CritHit = 0;
        ProjTotalDmg = 0;
        MeleeTotalDmg = 0;
        NPCData = new Dictionary<int, NPCDataClass>();
    }

    public static bool AnyBosses()
    {
        foreach (NPC npc in Main.npc)
        {
            if (npc.active && (npc.boss || npc.type == NPCID.EaterofWorldsBody || npc.type == NPCID.EaterofWorldsHead || npc.type == NPCID.EaterofWorldsTail))
            {
                return true;
            }
        }
        return false;
    }

    public static void Reset()
    {
        TotalHit = 0;
        CritHit = 0;
        ProjTotalDmg = 0;
        MeleeTotalDmg = 0;
        foreach (int NPCType in NPCData.Keys)
        {
            NPCData[NPCType].MeleeDmg.Clear();
            NPCData[NPCType].ProjDmg.Clear();
            NPCData[NPCType].SegmentType = -1;
            NPCData[NPCType].TotalLife = 0;
            NPCData[NPCType].TotalDamage = 0;
            NPCData[NPCType].TotalDamageIncludeSegs = 0;
        }
        NPCData.Clear();
    }

    public static bool IsBosses;

    public static int TotalHit;

    public static int CritHit;

    public static int ProjTotalDmg;

    public static int MeleeTotalDmg;

    public static Dictionary<int, NPCDataClass> NPCData;
}
