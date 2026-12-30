namespace YuBellQoL.Recipes.OtherTools;

public class Movement : ModSystem
{
    public override void AddRecipes()
    {
        // 冰雪镜
        Recipe.Create(IceMirror)
            .AddIngredient(Glass, 10)
            .AddRecipeGroup(BarGroups.AnyGoldBar)
            .AddIngredient(IceBlock, 3)
            .AddTile(TileID.Anvils)
            .Register();

        // 三叉戟
        Recipe.Create(Trident)
            .AddRecipeGroup(BarGroups.AnyGoldBar,8)
            .AddIngredient(Ruby)
            .AddIngredient(SharkFin, 3)
            .AddTile(TileID.Anvils)
            .Register();


    }
}
