namespace YuBellQoL.Content.Items.NPCItem.TownNPCs.TownItem.Slimes;

public class NerdySlimeItem : BaseTowntem
{
    public override int NPCType => NPCID.TownSlimeBlue;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(KingSlimeTrophy)
            .AddIngredient(Gel, 10)
            .Register();

        CreateRecipe()
            .AddIngredient(KingSlimeMask)
            .AddIngredient(Gel, 10)
            .Register();

        CreateRecipe()
            .AddIngredient(KingSlimePetItem)
            .AddIngredient(Gel, 10)
            .Register();
    }
}
