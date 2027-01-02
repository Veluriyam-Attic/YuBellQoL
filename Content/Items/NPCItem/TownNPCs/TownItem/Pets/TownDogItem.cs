namespace YuBellQoL.Content.Items.NPCItem.TownNPCs.TownItem.Pets;

public class TownDogItem : BaseTowntem
{
    public override int NPCType => NPCID.TownDog;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(LicenseDog)
            .Register();
    }
}
