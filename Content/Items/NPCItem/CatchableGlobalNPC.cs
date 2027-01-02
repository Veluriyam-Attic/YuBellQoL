namespace YuBellQoL.Content.Items.NPCItem;

public sealed class CatchableGlobalNPC : GlobalNPC
{
    private static readonly int[] CatchItems = new int[NPCLoader.NPCCount];

    public static void Register([MagicNumber(typeof(NPCID))] int npcType, [MagicNumber(typeof(ItemID))] int itemType)
    {
        if ((uint)npcType < (uint)CatchItems.Length)
        {
            CatchItems[npcType] = itemType;
        }
    }

    public override void SetDefaults(NPC entity)
    {
        int type = entity.type;
        if ((uint)type < (uint)CatchItems.Length)
        {
            int itemType = CatchItems[type];
            if (itemType > 0)
            {
                entity.catchItem = itemType;
            }
        }
    }

    public override void Unload()
    {
        Array.Clear(CatchItems, 0, CatchItems.Length);
    }
}
