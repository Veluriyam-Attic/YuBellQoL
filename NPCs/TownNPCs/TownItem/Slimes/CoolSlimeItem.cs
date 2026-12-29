namespace YuBellQoL.NPCs.TownNPCs.TownItem.Slimes;

public class CoolSlimeItem : BaseTowntem
{
    public override int NPCType => NPCID.TownSlimeGreen;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(Confetti, 25)
            .AddIngredient(Gel, 10)
            .Register();
    }
}
