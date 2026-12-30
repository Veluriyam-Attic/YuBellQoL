namespace YuBellQoL.Recipes.Accessories;

public class Hook : ModSystem
{
    public override void AddRecipes()
    {
        // 松鼠钩
        Recipe.Create(SquirrelHook)
            .AddCondition(ImprovedStyle)
            .AddIngredient(Squirrel)
            .AddIngredient(VineRope)
            .AddTile(TileID.Anvils)
            .Register();

        Recipe.Create(SquirrelHook)
            .AddCondition(ImprovedStyle)
            .AddCondition(TownNPC.MovedInBefore(NPCID.BestiaryGirl))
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
            .AddCondition(KilledNPC.HasBeenKilledAny(NPCID.WallCreeper,NPCID.WallCreeperWall,NPCID.BlackRecluse,NPCID.BlackRecluseWall))
            .AddIngredient(WebRope, 5)
            .AddTile(TileID.Anvils)
            .Register();

        // 鱼钩
        Recipe.Create(FishHook)
            .AddCondition(EnhancedStyle)
            .AddIngredient<AnglerItem>()
            .AddTile(TileID.Anvils)
            .Register();

        Recipe.Create(FishHook)
            .AddCondition(ImprovedStyle)
            .AddCondition(AnglerQuest.MoreThanAmount(5))
            .AddIngredient<AnglerItem>()
            .AddTile(TileID.Anvils)
            .Register();

        Recipe.Create(FishHook)
            .AddCondition(EnhancedStyle)
            .AddIngredient(GrapplingHook)
            .AddRecipeGroup(RecipeGroupID.IronBar, 5)
            .AddCondition(TownNPC.MovedInBefore(NPCID.Angler))
            .Register();

        // 蝙蝠钩
        Recipe.Create(BatHook)
            .AddCondition(ImprovedStyle)
            .AddIngredient(BatBat)
            .AddTile(TileID.Anvils)
            .Register();

        // 糖棒钩
        Recipe.Create(CandyCaneHook)
            .AddCondition(ImprovedStyle)
            .AddIngredient(CandyCaneBlock, 5)
            .AddTile(TileID.HeavyWorkBench)
            .Register();

        Recipe.Create(CandyCaneHook)
            .AddCondition(ImprovedStyle)
            .AddIngredient(GreenCandyCaneBlock, 5)
            .AddTile(TileID.HeavyWorkBench)
            .Register();

        Recipe.Create(CandyCaneHook)
            .AddCondition(EnhancedStyle)
            .AddIngredient(Marble,5)
            .AddIngredient(ClayBlock,5)
            .AddTile(TileID.Anvils)
            .Register();
    }
}
