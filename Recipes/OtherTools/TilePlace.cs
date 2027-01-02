namespace YuBellQoL.Recipes.OtherTools;

public class TilePlace : ModSystem
{
    public override void AddRecipes()
    {
        // 树叶魔杖
        Recipe.Create(LeafWand)
            .AddCondition(ImprovedStyleShort)
            .AddRecipeGroup(VRecipeGroups.AnyWood,50)
            .AddIngredient<LeafBlock>(50)
            .AddTile(TileID.CrystalBall)
            .Register();

        // 生命木魔杖
        Recipe.Create(LivingWoodWand)
            .AddCondition(ImprovedStyleShort)
            .AddRecipeGroup(VRecipeGroups.AnyWood,50)
            .AddTile(TileID.CrystalBall)
            .Register();

        // 红木树叶魔杖
        Recipe.Create(LivingMahoganyLeafWand)
            .AddCondition(ImprovedStyleShort)
            .AddIngredient(RichMahogany,50)
            .AddIngredient<MahoganyLeafBlock>(50)
            .AddTile(TileID.CrystalBall)
            .Register();

        // 生命红木魔杖
        Recipe.Create(LivingMahoganyWand)
            .AddCondition(ImprovedStyleShort)
            .AddIngredient(RichMahogany,50)
            .AddTile(TileID.CrystalBall)
            .Register();

        // 蜂巢魔杖
        Recipe.Create(HiveWand)
            .AddCondition(ImprovedStyleShort)
            .AddIngredient(Hive, 50)
            .AddTile(TileID.CrystalBall)
            .Register();

        // 白骨魔杖
        Recipe.Create(BoneWand)
            .AddCondition(ImprovedStyleShort)
            .AddIngredient(BoneBlock,50)
            .AddTile(TileID.CrystalBall)
            .Register();

        Recipe.Create(BoneWand)
            .AddCondition(ImprovedStyleShort)
            .AddIngredient(Bone, 50)
            .AddTile(TileID.CrystalBall)
            .Register();
    }
}