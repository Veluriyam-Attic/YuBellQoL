namespace YuBellQoL.Content.Items.NPCItem.TownNPCs.TownItem.Slimes;

public class SquireSlimeItem : BaseTowntem
{
    public override int NPCType => NPCID.TownSlimeCopper;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(CopperShortsword)
            .AddIngredient(Gel, 10)
            .Register();

        CreateRecipe()
            .AddIngredient(CopperHelmet)
            .AddIngredient(Gel, 10)
            .Register();
    }
}
