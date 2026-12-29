namespace YuBellQoL.NPCs.TownNPCs.TownItem.Slimes;

public class MysticSlimeItem : BaseTowntem
{
    public override int NPCType => NPCID.TownSlimeYellow;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(Frog)
            .AddIngredient(PurificationPowder)
            .AddIngredient(Gel, 10)
            .AddCondition(InJungle)
            .Register();
    }
}
