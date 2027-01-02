namespace YuBellQoL.Recipes.TileItem;

public class FoundBlocks : ModSystem
{
    public override void AddRecipes()
    {
        // 树叶块
        Recipe.Create(ItemType<LeafBlock>())
            .AddCondition(ImprovedStyleShort)
            .AddRecipeGroup(VRecipeGroups.AnyWood)
            .AddTile(TileID.CrystalBall)
            .Register();

        // 红木树叶块
        Recipe.Create(ItemType<MahoganyLeafBlock>())
            .AddCondition(ImprovedStyleShort)
            .AddIngredient(RichMahogany)
            .AddTile(TileID.CrystalBall)
            .Register();
    }
}
