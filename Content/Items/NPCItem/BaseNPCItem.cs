namespace YuBellQoL.Content.Items.NPCItem;

public abstract class BaseNPCItem : ModItem
{
    public abstract int NPCType { get; }

    protected void RegisterCatchable() => CatchableGlobalNPC.Register(NPCType, Type);

    public override string Texture => $"Terraria/Images/NPC_{NPCType}";

    public override LocalizedText DisplayName => Lang.GetNPCName(NPCType);
    public override LocalizedText Tooltip => GetText($"Mods.YuBellQoL.Items.NPCItem.NPC.CommonTooltip");

    public override void SetStaticDefaults()
    {
        RegisterCatchable();

        Texture2D texture = TextureAssets.Npc[NPCType].Value;
        int frameCount = Main.npcFrameCount[NPCType];

        Main.RegisterItemAnimation(Type, new DrawAnimationVertical(6, frameCount));
        Sets.AnimatesAsSoul[Type] = true;

        Main.npcCatchable[NPCType] = true;
    }

    public override void SetDefaults()
    {
        Item.rare = ItemRarityID.Quest;
        Item.maxStack = 9999;
        Item.UseSound = SoundID.Item44;

        Item.useStyle = ItemUseStyleID.Swing;
        Item.useTime = 10;
        Item.useAnimation = 10;
        Item.noUseGraphic = true;
        Item.consumable = true;
        Item.makeNPC = NPCType;
    }
}
