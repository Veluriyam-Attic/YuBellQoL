namespace YuBellQoL.Content.Items.NPCItem.TownNPCs.TownItem.Slimes;

public class SurlySlimeItem : BaseTowntem
{
    public override int NPCType => NPCID.TownSlimeRed;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(BloodMoonStarter)
            .AddIngredient(Gel, 10)
            .Register();
    }
}
