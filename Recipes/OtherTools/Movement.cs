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
            .AddCondition(ImprovedStyleShort)
            .AddRecipeGroup(VRecipeGroups.AnyGoldBar,10)
            .AddIngredient(Ruby)
            .AddIngredient(SharkFin, 3)
            .AddTile(TileID.Anvils)
            .Register();

        // 混沌传送杖
        Recipe.Create(RodofDiscord)
            .AddCondition(ImprovedStyleShort)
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
            .AddCondition(EnhancedStyleShort)
            .AddCondition(Hardmode)
            .AddIngredient(SoulofLight, 5)
            .AddIngredient(CrystalShard, 20)
            .AddIngredient(QueenSlimeCrystal)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        Recipe.Create(RodofDiscord)
            .AddCondition(UnlimitedStyleShort)
            .AddIngredient(CrystalShard, 5)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        // 和谐杖
        Recipe.Create(RodOfHarmony)
            .AddCondition(ImprovedStyleShort)
            .AddCondition(DownedMoonLord)
            .AddIngredient(RainbowCrystalStaff)
            .AddIngredient(CrystalShard, 20)
            .AddRecipeGroup(VRecipeGroups.AnyGoldBar, 5)
            .AddTile(TileID.LunarCraftingStation)
            .Register();

        // 伞
        Recipe.Create(Umbrella)
            .AddCondition(ImprovedStyleShort)
            .AddRecipeGroup(VRecipeGroups.AnyIronBar,2)
            .AddIngredient(RedPaint,3)
            .AddIngredient(WhitePaint,3)
            .AddIngredient(Silk,6)
            .AddTile(TileID.Loom)
            .Register();

        // 悲剧雨伞
        Recipe.Create(TragicUmbrella)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient<ClothierItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        Recipe.Create(TragicUmbrella)
            .AddCondition(ImprovedStyleShort)
            .AddCondition(DownedSkeletron)
            .AddRecipeGroup(VRecipeGroups.AnyIronBar, 2)
            .AddIngredient(BlackPaint, 6)
            .AddIngredient(Silk, 6)
            .AddTile(TileID.Loom)
            .Register();

        // 魔法海螺
        Recipe.Create(MagicConch)
            .AddCondition(ImprovedStyleShort)
            .AddCondition(KilledNPC.AnyEvilBoss)
            .AddRecipeGroup(VRecipeGroups.AnyShell, 5)
            .AddIngredient(FallenStarfish)
            .AddTile(TileID.HeavyWorkBench)
            .Register();

        Recipe.Create(MagicConch)
            .AddCondition(EnhancedStyleShort)
            .AddRecipeGroup(VRecipeGroups.AnyShell, 5)
            .AddIngredient(FallenStar)
            .AddTile(TileID.HeavyWorkBench)
            .Register();

        Recipe.Create(MagicConch)
            .AddCondition(EnhancedStyleShort)
            .AddCondition(InSkyHeight)
            .AddRecipeGroup(VRecipeGroups.AnyShell, 5)
            .AddTile(TileID.HeavyWorkBench)
            .Register();

        // 恶魔海螺
        Recipe.Create(DemonConch)
            .AddCondition(ImprovedStyleShort)
            .AddCondition(KilledNPC.AnyEvilBoss)
            .AddRecipeGroup(VRecipeGroups.AnyShell, 5)
            .AddIngredient(HellstoneBar)
            .AddTile(TileID.HeavyWorkBench)
            .Register();

        Recipe.Create(DemonConch)
            .AddCondition(EnhancedStyleShort)
            .AddRecipeGroup(VRecipeGroups.AnyShell, 5)
            .AddIngredient(Hellstone)
            .AddTile(TileID.HeavyWorkBench)
            .Register();

        Recipe.Create(DemonConch)
            .AddCondition(EnhancedStyleShort)
            .AddCondition(NearLava)
            .AddRecipeGroup(VRecipeGroups.AnyShell, 5)
            .AddTile(TileID.HeavyWorkBench)
            .Register();

        // 耍蛇者长笛
        Recipe.Create(MysticCoilSnake)
            .AddCondition(ImprovedStyleShort)
            .AddRecipeGroup(VRecipeGroups.AnyGoldBar, 50)
            .AddRecipeGroup(VRecipeGroups.AnyRope, 500)
            .AddTile(TileID.Anvils)
            .Register();

        Recipe.Create(MysticCoilSnake)
            .AddCondition(ImprovedStyleShort)
            .AddRecipeGroup(VRecipeGroups.AnyGoldBar, 50)
            .AddRecipeGroup(VRecipeGroups.AnyRopeCoil, 50)
            .AddTile(TileID.Anvils)
            .Register();

        Recipe.Create(MysticCoilSnake)
            .AddCondition(EnhancedStyleShort)
            .AddRecipeGroup(VRecipeGroups.AnyGoldBar, 5)
            .AddTile(TileID.Anvils)
            .Register();


    }
}
