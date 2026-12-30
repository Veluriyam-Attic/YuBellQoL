namespace YuBellQoL.Recipes.OtherTools;

public class Movement : ModSystem
{
    public override void AddRecipes()
    {
        // 冰雪镜
        Recipe.Create(IceMirror)
            .AddIngredient(Glass, 10)
            .AddRecipeGroup(VRecipeGroups.AnyGoldBar)
            .AddIngredient(IceBlock, 3)
            .AddTile(TileID.Anvils)
            .Register();

        // 三叉戟
        Recipe.Create(Trident)
            .AddCondition(ImprovedStyle)
            .AddRecipeGroup(VRecipeGroups.AnyGoldBar,8)
            .AddIngredient(Ruby)
            .AddIngredient(SharkFin, 3)
            .AddTile(TileID.Anvils)
            .Register();

        // 混沌传送杖
        Recipe.Create(RodofDiscord)
            .AddCondition(ImprovedStyle)
            .AddCondition(KilledNPC.HasBeenKilled(NPCID.ChaosElemental))
            .AddCondition(Hardmode)
            .AddIngredient(SoulofLight, 25)
            .AddIngredient(SoulofNight, 25)
            .AddIngredient(CrystalShard, 100)
            .AddIngredient(ChaosFish)
            .AddRecipeGroup(VRecipeGroups.AnyMagicMirror)
            .AddIngredient(CrystalVileShard)
            .AddIngredient(QueenSlimeCrystal)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        Recipe.Create(RodofDiscord)
            .AddCondition(EnhancedStyle)
            .AddCondition(Hardmode)
            .AddIngredient(SoulofLight, 5)
            .AddIngredient(CrystalShard, 20)
            .AddIngredient(QueenSlimeCrystal)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        Recipe.Create(RodofDiscord)
            .AddCondition(UnlimitedStyle)
            .AddIngredient(CrystalShard, 5)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        // 和谐杖
        Recipe.Create(RodOfHarmony)
            .AddCondition(ImprovedStyle)
            .AddCondition(DownedMoonLord)
            .AddIngredient(RainbowCrystalStaff)
            .AddIngredient(CrystalShard, 20)
            .AddRecipeGroup(VRecipeGroups.AnyGoldBar, 5)
            .AddTile(TileID.LunarCraftingStation)
            .Register();

        // 伞
        Recipe.Create(Umbrella)
            .AddCondition(ImprovedStyle)
            .AddRecipeGroup(VRecipeGroups.AnyIronBar,2)
            .AddIngredient(RedPaint,3)
            .AddIngredient(WhitePaint,3)
            .AddIngredient(Silk,6)
            .AddTile(TileID.Loom)
            .Register();

        // 悲剧雨伞
        Recipe.Create(TragicUmbrella)
            .AddCondition(EnhancedStyle)
            .AddIngredient<ClothierItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        Recipe.Create(TragicUmbrella)
            .AddCondition(ImprovedStyle)
            .AddCondition(DownedSkeletron)
            .AddRecipeGroup(VRecipeGroups.AnyIronBar, 2)
            .AddIngredient(BlackPaint, 6)
            .AddIngredient(Silk, 6)
            .AddTile(TileID.Loom)
            .Register();

        // 魔法海螺
        Recipe.Create(MagicConch)
            .AddCondition(ImprovedStyle)
            .AddCondition(KilledNPC.AnyEvilBoss)
            .AddRecipeGroup(VRecipeGroups.AnyShell, 5)
            .AddIngredient(FallenStar)
            .AddTile(TileID.HeavyWorkBench)
            .Register();

        Recipe.Create(MagicConch)
            .AddCondition(EnhancedStyle)
            .AddRecipeGroup(VRecipeGroups.AnyShell, 5)
            .AddTile(TileID.HeavyWorkBench)
            .Register();
    }
}
