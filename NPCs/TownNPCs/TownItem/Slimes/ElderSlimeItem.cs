namespace YuBellQoL.NPCs.TownNPCs.TownItem.Slimes;

public class ElderSlimeItem : BaseTowntem
{
    public override int NPCType => NPCID.TownSlimeOld;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(GoldenKey)
            .AddIngredient(ItemID.Chest)
            .AddIngredient(Gel, 10)
            .AddCondition(DownedSkeletron)
            .Register();
    }
}
