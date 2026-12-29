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

        // 松鼠钩
        Recipe.Create(SquirrelHook)
            .AddCondition(ImprovedStyle)
            .AddIngredient(Squirrel)
            .AddIngredient(VineRope)
            .AddTile(TileID.Anvils)
            .Register();

        // 蛛丝吊索
        Recipe.Create(WebSlinger)
            .AddCondition(EnhancedStyle)
            .AddIngredient(WebRope, 5)
            .AddTile(TileID.Anvils)
            .Register();

        Recipe.Create(WebSlinger)
            .AddCondition(ImprovedStyle)
            .AddIngredient(SpiderFang)
            .AddIngredient(WebRope, 5)
            .AddTile(TileID.Anvils)
            .Register();

        // 优质钓鱼线
        Recipe.Create(HighTestFishingLine)
            .AddCondition(EnhancedStyle)
            .AddIngredient(WebRope,5)
            .AddTile(TileID.WorkBenches)
            .Register();
    }
}
