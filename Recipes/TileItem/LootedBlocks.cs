namespace YuBellQoL.Recipes.TileItem;

public class LootedBlocks : ModSystem
{
    public override void AddRecipes()
    {
        // 骨块
        Recipe.Create(BoneBlock)
            .AddCondition(ImprovedStyleShort)
            .AddIngredient(Bone)
            .AddTile(TileID.CrystalBall)
            .Register();
    }
}
