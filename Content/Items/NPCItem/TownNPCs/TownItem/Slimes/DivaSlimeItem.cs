namespace YuBellQoL.Content.Items.NPCItem.TownNPCs.TownItem.Slimes;

public class DivaSlimeItem : BaseTowntem
{
    public override int NPCType => NPCID.TownSlimeRainbow;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(GelBalloon)
            .AddIngredient(Gel, 10)
            .Register();
    }
}
