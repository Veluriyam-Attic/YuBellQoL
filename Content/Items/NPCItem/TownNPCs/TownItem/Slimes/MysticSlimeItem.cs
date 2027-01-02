namespace YuBellQoL.Content.Items.NPCItem.TownNPCs.TownItem.Slimes;

public class MysticSlimeItem : BaseTowntem
{
    public override int NPCType => NPCID.TownSlimeYellow;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient<MysticFrogItem>()
            .AddIngredient(PurificationPowder)
            .AddIngredient(Gel, 10)
            .AddCondition(InJungle)
            .Register();
    }
}
