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
            .AddCondition(KilledNPC.AnyHasBeenKilled(NPCID.WallCreeper,NPCID.WallCreeperWall,NPCID.BlackRecluse,NPCID.BlackRecluseWall))
            .AddIngredient(WebRope, 5)
            .AddTile(TileID.Anvils)
            .Register();

        // 鱼钩
        Recipe.Create(FishHook)
            .AddCondition(EnhancedStyle)
            .AddIngredient<AnglerItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        Recipe.Create(FishHook)
            .AddCondition(ImprovedStyle)
            .AddCondition(AnglerQuest.MoreThanAmount(5))
            .AddIngredient<AnglerItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        Recipe.Create(FishHook)
            .AddCondition(EnhancedStyle)
            .AddIngredient(GrapplingHook)
            .AddIngredient(Sapphire, 5)
            .AddCondition(TownNPC.MovedInBefore(NPCID.Angler))
            .AddTile(TileID.Anvils)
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
            .AddIngredient(Diamond,3)
            .AddIngredient(Ruby,3)
            .AddTile(TileID.Anvils)
            .Register();

        // 双钩
        Recipe.Create(DualHook)
            .AddCondition(EnhancedStyle)
            .AddCondition(DownedTwins)
            .AddIngredient(MechanicalEye)
            .AddIngredient(Chain)
            .AddTile(TileID.Anvils)
            .Register();

        Recipe.Create(DualHook)
            .AddCondition(ImprovedStyle)
            .AddIngredient(AdamantiteBar)
            .AddIngredient(CobaltBar)
            .AddIngredient(Chain)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        Recipe.Create(DualHook)
            .AddCondition(EnhancedStyle)
            .AddCondition(Hardmode)
            .AddIngredient(Sapphire)
            .AddIngredient(Ruby)
            .AddIngredient(Chain)
            .AddTile(TileID.Anvils)
            .Register();

        // 荧光钩
        Recipe.Create(IlluminantHook)
            .AddCondition(EnhancedStyle)
            .AddIngredient(LightKey)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        Recipe.Create(IlluminantHook)
            .AddCondition(ImprovedStyle)
            .AddCondition(KilledNPC.HasBeenKilled(NPCID.BigMimicHallow))
            .AddIngredient(LightKey)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        // 蠕虫钩
        Recipe.Create(WormHook)
            .AddCondition(EnhancedStyle)
            .AddIngredient(NightKey)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        Recipe.Create(WormHook)
            .AddCondition(ImprovedStyle)
            .AddCondition(KilledNPC.AnyHasBeenKilled(NPCID.BigMimicCorruption,NPCID.BigMimicCrimson))
            .AddIngredient(NightKey)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        // 肌腱钩
        Recipe.Create(TendonHook)
            .AddCondition(EnhancedStyle)
            .AddIngredient(NightKey)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        Recipe.Create(TendonHook)
            .AddCondition(ImprovedStyle)
            .AddCondition(KilledNPC.AnyHasBeenKilled(NPCID.BigMimicCorruption, NPCID.BigMimicCrimson))
            .AddIngredient(NightKey)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        // 静止钩
        Recipe.Create(StaticHook)
            .AddCondition(EnhancedStyle)
            .AddIngredient<SteampunkerItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        // 刺钩
        Recipe.Create(ThornHook)
            .AddCondition(ImprovedStyle)
            .AddCondition(DownedPlantera)
            .AddIngredient(Stinger, 4)
            .AddIngredient(JungleSpores, 2)
            .AddIngredient(Vine, 8)
            .AddTile(TileID.WorkBenches)
            .Register();

        // 阴森钩
        Recipe.Create(SpookyHook)
            .AddCondition(ImprovedStyle)
            .AddCondition(DownedMourningWood)
            .AddIngredient(SpookyWood, 10)
            .AddTile(TileID.WorkBenches)
            .Register();

        // 圣诞钩
        Recipe.Create(ChristmasHook)
            .AddCondition(ImprovedStyle)
            .AddCondition(DownedEverscream)
            .AddIngredient(GrapplingHook)
            .AddIngredient(Diamond)
            .AddIngredient(Amber)
            .AddIngredient(Ruby)
            .AddIngredient(Emerald)
            .AddIngredient(Sapphire)
            .AddIngredient(Topaz)
            .AddIngredient(Amethyst)
            .AddIngredient(FallenStar)
            .AddTile(TileID.Anvils)
            .Register();

        Recipe.Create(ChristmasHook)
            .AddCondition(EnhancedStyle)
            .AddCondition(DownedEverscream)
            .AddIngredient(GrapplingHook)
            .AddIngredient(FallenStar)
            .AddTile(TileID.Anvils)
            .Register();

        // 反重力钩
        Recipe.Create(AntiGravityHook)
            .AddCondition(ImprovedStyle)
            .AddIngredient(MartianConduitPlating, 5)
            .AddTile(TileID.Sawmill)
            .Register();
    }
}
