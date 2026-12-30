namespace YuBellQoL.Recipes.Fishing;

public class Tools : ModSystem
{
    public override void AddRecipes()
    {
        // 掠夺鲨
        Recipe.Create(ReaverShark)
            .AddCondition(EnhancedStyle)
            .AddIngredient(SharkFin, 3)
            .AddRecipeGroup(RecipeGroupID.IronBar, 5)
            .AddTile(TileID.Anvils)
            .Register();

        // 锯齿鲨
        Recipe.Create(SawtoothShark)
            .AddCondition(EnhancedStyle)
            .AddIngredient(SharkFin, 3)
            .AddIngredient(IronBar, 5)
            .AddTile(TileID.Anvils)
            .Register();

        // 岩鱼锤
        Recipe.Create(Rockfish)
            .AddCondition(EnhancedStyle)
            .AddIngredient(LeadBrick, 30)
            .AddTile(TileID.Anvils)
            .Register();

        // 优质钓鱼线
        Recipe.Create(HighTestFishingLine)
            .AddCondition(EnhancedStyle)
            .AddIngredient(WebRope,5)
            .AddTile(TileID.WorkBenches)
            .Register();

        Recipe.Create(HighTestFishingLine)
            .AddIngredient<AnglerItem>()
            .AddCondition(EnhancedStyle)
            .Register();

        Recipe.Create(HighTestFishingLine)
            .AddIngredient<AnglerItem>()
            .AddCondition(AnglerQuest.MoreThanAmount(5))
            .AddCondition(ImprovedStyle)
            .Register();
    }
}
