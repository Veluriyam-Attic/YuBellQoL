namespace YuBellQoL.Content.Items.NPCItem.TownNPCs.TownItem.Slimes;

public class ClumsySlimeItem : BaseTowntem
{
    public override int NPCType => NPCID.TownSlimePurple;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(SillyBalloonTiedPurple)
            .AddIngredient(Gel, 10)
            .Register();
    }
}
