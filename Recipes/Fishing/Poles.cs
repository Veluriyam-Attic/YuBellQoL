namespace YuBellQoL.Recipes.Fishing;

public class Poles : ModSystem
{
    public override void AddRecipes()
    {
        // 甲虫钓竿
        Recipe.Create(ScarabFishingRod)
            .AddCondition(EnhancedStyleShort)
            .AddRecipeGroup(AnyBeetle)
            .AddTile(TileID.CookingPots)
            .Register();

        // 机械师钓竿
        Recipe.Create(MechanicsRod)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient<MechanicItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        Recipe.Create(MechanicsRod)
            .AddCondition(ImprovedStyleShort)
            .AddCondition(TownNPC.MovedInBefore(NPCID.Mechanic))
            .AddIngredient(Wire, 10)
            .AddIngredient(Wrench)
            .AddTile(TileID.Anvils)
            .Register();

        //玻璃钢钓竿
        Recipe.Create(FiberglassFishingPole)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient(JungleSpores, 5)
            .AddIngredient(Vine, 5)
            .AddIngredient(Glass, 20)
            .AddTile(TileID.Anvils)
            .Register();

        // 熔线钓钩
        Recipe.Create(HotlineFishingHook)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient<AnglerItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        Recipe.Create(HotlineFishingHook)
            .AddCondition(ImprovedStyleShort)
            .AddCondition(AnglerQuest.CanObtain_HotlineFishingHook)
            .AddIngredient<AnglerItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        Recipe.Create(HotlineFishingHook)
            .AddCondition(EnhancedStyleShort)
            .AddRecipeGroup(VRecipeGroups.AnyEvilBar,15)
            .AddIngredient(Fireblossom)
            .AddTile(TileID.Anvils)
            .Register();

        Recipe.Create(HotlineFishingHook)
            .AddCondition(EnhancedStyleShort)
            .AddRecipeGroup(VRecipeGroups.AnyEvilBar,15)
            .AddIngredient(HellstoneBar)
            .AddTile(TileID.Anvils)
            .Register();

        // 冤大头钓竿
        Recipe.Create(SittingDucksFishingRod)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient<TravelingMerchantItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        Recipe.Create(SittingDucksFishingRod)
            .AddCondition(ImprovedStyleShort)
            .AddRecipeGroup(VRecipeGroups.AnyEvilBar,15)
            .AddTile(TileID.Anvils)
            .Register();

        // 鱼饵投掷者
        Recipe.Create(BloodFishingRod)
            .AddCondition(EnhancedStyleShort)
            .AddRecipeGroup(VRecipeGroups.AnyEvilBar, 8)
            .AddRecipeGroup(VRecipeGroups.AnyEvilDrop, 5)
            .AddIngredient(SharkFin, 2)
            .AddTile(TileID.Anvils)
            .Register();

        // 金钓竿
        Recipe.Create(GoldenFishingRod)
            .AddCondition(EnhancedStyleShort)
            .AddRecipeGroup(VRecipeGroups.AnyGoldBar,15)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        Recipe.Create(GoldenFishingRod)
            .AddCondition(ImprovedStyleShort)
            .AddIngredient<AnglerItem>()
            #region 全部肉前有饵力的物品各一份
            .AddIngredient(ApprenticeBait)
            .AddIngredient(JourneymanBait)
            .AddIngredient(MasterBait)
            .AddIngredient(BlackDragonfly)
            .AddIngredient(BlackScorpion)
            .AddIngredient(BlueDragonfly)
            .AddIngredient(BlueJellyfish)
            .AddIngredient(Buggy)
            .AddIngredient(EnchantedNightcrawler)
            .AddIngredient(Firefly)
            .AddIngredient(GlowingSnail)
            .AddIngredient(GoldButterfly)
            .AddIngredient(GoldDragonfly)
            .AddIngredient(GoldGrasshopper)
            .AddIngredient(GoldLadyBug)
            .AddIngredient(GoldWaterStrider)
            .AddIngredient(GoldWorm)
            .AddIngredient(Grasshopper)
            .AddIngredient(GreenDragonfly)
            .AddIngredient(Grubby)
            .AddIngredient(HellButterfly)
            .AddIngredient(JuliaButterfly)
            .AddIngredient(LadyBug)
            .AddIngredient(Lavafly)
            .AddIngredient(Maggot)
            .AddIngredient(MagmaSnail)
            .AddIngredient(MonarchButterfly)
            .AddIngredient(OrangeDragonfly)
            .AddIngredient(PinkJellyfish)
            .AddIngredient(PurpleEmperorButterfly)
            .AddIngredient(RedAdmiralButterfly)
            .AddIngredient(RedDragonfly)
            .AddIngredient(Scorpion)
            .AddIngredient(Sluggy)
            .AddIngredient(Snail)
            .AddIngredient(Stinkbug)
            .AddIngredient(SulphurButterfly)
            .AddIngredient(TreeNymphButterfly)
            .AddIngredient(UlyssesButterfly)
            .AddIngredient(WaterStrider)
            .AddIngredient(Worm)
            .AddIngredient(YellowDragonfly)
            .AddIngredient(ZebraSwallowtailButterfly)
            #endregion
            .AddTile(TileID.CookingPots)
            .Register();
    }
}
