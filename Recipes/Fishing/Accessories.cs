namespace YuBellQoL.Recipes.Fishing;

public class Accessories : ModSystem
{
    public override void AddRecipes()
    {
        // 优质钓鱼线
        Recipe.Create(HighTestFishingLine)
            .AddCondition(EnhancedStyle)
            .AddIngredient(WebRope, 5)
            .AddTile(TileID.WorkBenches)
            .Register();

        Recipe.Create(HighTestFishingLine)
            .AddCondition(EnhancedStyle)
            .AddIngredient<AnglerItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        Recipe.Create(HighTestFishingLine)
            .AddCondition(ImprovedStyle)
            .AddIngredient<AnglerItem>()
            .AddCondition(AnglerQuest.MoreThanAmount(5))
            .AddTile(TileID.CookingPots)
            .Register();

    }
}
