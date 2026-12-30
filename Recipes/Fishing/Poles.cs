namespace YuBellQoL.Recipes.Fishing;

public class Poles : ModSystem
{
    public override void AddRecipes()
    {
        // 甲虫钓竿
        Recipe.Create(ScarabFishingRod)
            .AddCondition(EnhancedStyle)
            .AddRecipeGroup(AnyBeetle)
            .AddTile(TileID.CookingPots)
            .Register();

        // 机械师钓竿
        Recipe.Create(MechanicsRod)
            .AddCondition(EnhancedStyle)
            .AddIngredient<MechanicItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        Recipe.Create(MechanicsRod)
            .AddCondition(ImprovedStyle)
            .AddCondition(TownNPC.MovedInBefore(NPCID.Mechanic))
            .AddIngredient(Wire, 10)
            .AddIngredient(Wrench)
            .AddTile(TileID.Anvils)
            .Register();

        // 熔线钓钩
        Recipe.Create(HotlineFishingHook)
            .AddCondition(EnhancedStyle)
            .AddIngredient<AnglerItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        Recipe.Create(HotlineFishingHook)
            .AddCondition(ImprovedStyle)
            .AddCondition(AnglerQuest.CanObtain_HotlineFishingHook)
            .AddIngredient<AnglerItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        Recipe.Create(HotlineFishingHook)
            .AddCondition(EnhancedStyle)
            .AddRecipeGroup(BarGroups.AnyEvilBar,15)
            .AddIngredient(Fireblossom)
            .AddTile(TileID.Anvils)
            .Register();

        Recipe.Create(HotlineFishingHook)
            .AddCondition(EnhancedStyle)
            .AddRecipeGroup(BarGroups.AnyEvilBar,15)
            .AddIngredient(HellstoneBar)
            .AddTile(TileID.Anvils)
            .Register();

        // 冤大头钓竿
        Recipe.Create(SittingDucksFishingRod)
            .AddCondition(ImprovedStyle)
            .AddIngredient<TravelingMerchantItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        Recipe.Create(SittingDucksFishingRod)
            .AddCondition(EnhancedStyle)
            .AddRecipeGroup(BarGroups.AnyEvilBar,15)
            .AddTile(TileID.Anvils)
            .Register();

        // 鱼饵投掷者
        Recipe.Create(BloodFishingRod)
            .AddCondition(EnhancedStyle)
            .AddRecipeGroup(BarGroups.AnyEvilBar, 8)
            .AddRecipeGroup(MaterialGroups.AnyEvilDrop, 5)
            .AddIngredient(SharkFin, 2)
            .AddTile(TileID.Anvils)
            .Register();

        // 金钓竿
        Recipe.Create(GoldenFishingRod)
            .AddCondition(ImprovedStyle)
            .AddCondition(AnglerQuest.Obtained_GoldenFishingRod)
            .Register();
    }
}
