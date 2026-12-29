namespace YuBellQoL.NPCs;

public abstract class BaseNPCItem : ModItem
{
    public abstract int NPCType { get; }

    public class CatchableGlobalNPC : GlobalNPC 
    {
        public int NPCTypeCloned = -1;
        public int ItemTypeCloned = -1;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.type == NPCTypeCloned;

        public override void SetDefaults(NPC entity)
        {
            entity.catchItem = ItemTypeCloned;
        }
    }

    public override void Load()
    {
        CatchableGlobalNPC.ItemTypeCloned = this.Type;
        CatchableGlobalNPC.NPCTypeCloned = this.NPCType;
    }

    public override string Texture => $"Terraria/Images/NPC_{NPCType}";

    public override LocalizedText DisplayName => Lang.GetNPCName(NPCType);
    public override LocalizedText Tooltip => Language.GetText($"Mods.YuBellQoL.Items.NPCItem.CommonTooltip");

    public override void SetStaticDefaults()
    {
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
        Item.maxStack = 9999;
        Item.makeNPC = NPCType;
    }
}