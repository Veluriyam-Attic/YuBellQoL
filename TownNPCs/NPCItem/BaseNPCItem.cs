using ReLogic.Content;
using Terraria.GameContent.Tile_Entities;

namespace YuBellQoL.TownNPCs.NPCItem;

public abstract class BaseNPCItem : ModItem
{
    public abstract int NPCType { get; }

    private Asset<Texture2D> _headTexture;
    private float _headHalfHeight;

    public override string Texture => $"Terraria/Images/NPC_Head_{NPC.TypeToDefaultHeadIndex(NPCType)}";
    public override LocalizedText DisplayName => Lang.GetNPCName(NPCType);
    public override LocalizedText Tooltip => Language.GetText($"Mods.YuBellQoL.Items.NPCItem.CommonTooltip");

    public override void SetDefaults()
    {
        Item.height = TextureAssets.NpcHead[NPC.TypeToDefaultHeadIndex(NPCType)].Height();
        Item.width = TextureAssets.NpcHead[NPC.TypeToDefaultHeadIndex(NPCType)].Width();

        _headTexture = TextureAssets.NpcHead[NPC.TypeToDefaultHeadIndex(NPCType)];
        _headHalfHeight = Item.height / 2f;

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

    public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
    {
        Vector2 drawPosition = Item.Center - Main.screenPosition - new Vector2(Item.width / 2f, _headHalfHeight);

        QuickDraw.GlowOutline.Draw(
            2,
            Pi.Pi_6,
            _headTexture.Value,
            drawPosition,
            Color.Gold
        );

        return base.PreDrawInWorld(spriteBatch, lightColor, alphaColor, ref rotation, ref scale, whoAmI);
    }

    public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
    {
        Vector2 drawPosition = position - new Vector2(Item.width / 2f, _headHalfHeight);

        QuickDraw.GlowOutline.Draw(
            2,
            Pi.Pi_6,
            _headTexture.Value,
            drawPosition,
            Color.Gold
        );

        return base.PreDrawInInventory(spriteBatch, position, frame, drawColor, itemColor, origin, scale);
    }
}