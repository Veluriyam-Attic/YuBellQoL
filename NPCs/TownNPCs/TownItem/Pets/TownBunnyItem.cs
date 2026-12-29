namespace YuBellQoL.NPCs.TownNPCs.TownItem.Pets;

public class TownBunnyItem : BaseTowntem
{
    public override int NPCType => NPCID.TownBunny;

    public override void AddRecipes()
    {
        CreateRecipe()
           .AddIngredient(LicenseBunny)
           .Register();
    }
}
