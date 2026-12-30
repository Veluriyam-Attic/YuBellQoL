namespace YuBellQoL.Recipes.Fishing;

public class Tools : ModSystem
{
    public override void AddRecipes()
    {
        // 掠夺鲨
        Recipe.Create(ReaverShark)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient(SharkFin, 3)
            .AddRecipeGroup(RecipeGroupID.IronBar, 5)
            .AddTile(TileID.Anvils)
            .Register();

        // 锯齿鲨
        Recipe.Create(SawtoothShark)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient(SharkFin, 3)
            .AddRecipeGroup(RecipeGroupID.IronBar, 5)
            .AddTile(TileID.Anvils)
            .Register();

        // 岩鱼锤
        Recipe.Create(Rockfish)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient(LeadBrick, 30)
            .AddTile(TileID.Anvils)
            .Register();

        // 臭臭
        Recipe.Create(PoopBlock,9999)
            .AddIngredient<AnglerItem>()
            .Register();
    }
}
