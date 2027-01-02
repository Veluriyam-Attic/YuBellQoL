namespace YuBellQoL.Content.Items.NPCItem.TownNPCs.TownItem.Pets;

public class TownCatItem : BaseTowntem
{
    public override int NPCType => NPCID.TownCat;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(LicenseCat)
            .Register();
    }
}
