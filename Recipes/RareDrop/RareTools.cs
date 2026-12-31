namespace YuBellQoL.Recipes.RareDrop;

public class RareTools : ModSystem
{
    public override void AddRecipes()
    {
        // 骨镐
        Recipe.Create(BonePickaxe)
            .AddCondition(EnhancedStyleShort)
            .AddCondition(DownedSkeletron)
            .AddIngredient(Bone, 15)
            .AddTile(TileID.Anvils)
            .Register();

        // 屠夫链锯
        Recipe.Create(ButchersChainsaw)
            .AddCondition(EnhancedStyleShort)
            .AddCondition(DownedPlantera)
            .AddIngredient(IronBar, 15)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        // 血锤斧
        Recipe.Create(BloodHamaxe)
            .AddCondition(EnhancedStyleShort)
            .AddCondition(Hardmode)
            .AddIngredient(CrimtaneBar, 15)
            .AddTile(TileID.Anvils)
            .Register();
    }
}
