namespace YuBellQoL.Content.Items.NPCItem.TownNPCs.TownItem;

public abstract class BaseTowntem : BaseNPCItem
{
    private Asset<Texture2D> _headTexture;
    private float _headHalfHeight;

    public override string Texture => $"Terraria/Images/NPC_Head_{NPC.TypeToDefaultHeadIndex(NPCType)}";
    public override LocalizedText Tooltip => GetText($"Mods.YuBellQoL.Items.NPCItem.Town.CommonTooltip");

    public override void SetStaticDefaults()
    {
        RegisterCatchable();
        Main.npcCatchable[NPCType] = true;
    }

    public override void SetDefaults()
    {
        Item.height = TextureAssets.NpcHead[NPC.TypeToDefaultHeadIndex(NPCType)].Height();
        Item.width = TextureAssets.NpcHead[NPC.TypeToDefaultHeadIndex(NPCType)].Width();

        _headTexture = TextureAssets.NpcHead[NPC.TypeToDefaultHeadIndex(NPCType)];
        _headHalfHeight = Item.height / 2f;

        // 别删
        base.SetDefaults();
    }
}
