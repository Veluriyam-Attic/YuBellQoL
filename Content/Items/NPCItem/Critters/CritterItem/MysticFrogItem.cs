namespace YuBellQoL.Content.Items.NPCItem.Critters.CritterItem;

public class MysticFrogItem : BaseCritterItem
{
    public override int NPCType => NPCID.BoundTownSlimeYellow;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(Frog)
            .AddCondition(InJungle)
            .Register();
    }
}
