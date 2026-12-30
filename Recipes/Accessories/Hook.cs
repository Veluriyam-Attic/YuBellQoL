namespace YuBellQoL.Recipes.Accessories;

public class Hook : ModSystem
{
    public override void AddRecipes()
    {
        // 松鼠钩
        Recipe.Create(SquirrelHook)
            .AddCondition(ImprovedStyleShort)
            .AddIngredient(Squirrel)
            .AddIngredient(VineRope)
            .AddTile(TileID.Anvils)
            .Register();

        Recipe.Create(SquirrelHook)
            .AddCondition(ImprovedStyleShort)
            .AddCondition(TownNPC.MovedInBefore(NPCID.BestiaryGirl))
            .AddIngredient(VineRope)
            .AddTile(TileID.Anvils)
            .Register();

        // 蛛丝吊索
        Recipe.Create(WebSlinger)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient(WebRope, 5)
            .AddTile(TileID.Anvils)
            .Register();

        Recipe.Create(WebSlinger)
            .AddCondition(ImprovedStyleShort)
            .AddCondition(KilledNPC.AnyHasBeenKilled(NPCID.WallCreeper,NPCID.WallCreeperWall,NPCID.BlackRecluse,NPCID.BlackRecluseWall))
            .AddIngredient(WebRope, 5)
            .AddTile(TileID.Anvils)
            .Register();

        // 鱼钩
        Recipe.Create(FishHook)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient<AnglerItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        Recipe.Create(FishHook)
            .AddCondition(ImprovedStyleShort)
            .AddCondition(AnglerQuest.MoreThanAmount(5))
            .AddIngredient<AnglerItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        Recipe.Create(FishHook)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient(GrapplingHook)
            .AddIngredient(Sapphire, 5)
            .AddCondition(TownNPC.MovedInBefore(NPCID.Angler))
            .AddTile(TileID.Anvils)
            .Register();

        // 蝙蝠钩
        Recipe.Create(BatHook)
            .AddCondition(ImprovedStyleShort)
            .AddIngredient(BatBat)
            .AddTile(TileID.Anvils)
            .Register();

        // 糖棒钩
        Recipe.Create(CandyCaneHook)
            .AddCondition(ImprovedStyleShort)
            .AddIngredient(CandyCaneBlock, 5)
            .AddTile(TileID.HeavyWorkBench)
            .Register();

        Recipe.Create(CandyCaneHook)
            .AddCondition(ImprovedStyleShort)
            .AddIngredient(GreenCandyCaneBlock, 5)
            .AddTile(TileID.HeavyWorkBench)
            .Register();

        Recipe.Create(CandyCaneHook)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient(Diamond,3)
            .AddIngredient(Ruby,3)
            .AddTile(TileID.Anvils)
            .Register();

        // 双钩
        Recipe.Create(DualHook)
            .AddCondition(EnhancedStyleShort)
            .AddCondition(DownedTwins)
            .AddIngredient(MechanicalEye)
            .AddIngredient(Chain)
            .AddTile(TileID.Anvils)
            .Register();

        Recipe.Create(DualHook)
            .AddCondition(ImprovedStyleShort)
            .AddIngredient(AdamantiteBar)
            .AddIngredient(CobaltBar)
            .AddIngredient(Chain)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        Recipe.Create(DualHook)
            .AddCondition(EnhancedStyleShort)
            .AddCondition(Hardmode)
            .AddIngredient(Sapphire)
            .AddIngredient(Ruby)
            .AddIngredient(Chain)
            .AddTile(TileID.Anvils)
            .Register();

        // 荧光钩
        Recipe.Create(IlluminantHook)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient(LightKey)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        Recipe.Create(IlluminantHook)
            .AddCondition(ImprovedStyleShort)
            .AddCondition(KilledNPC.HasBeenKilled(NPCID.BigMimicHallow))
            .AddIngredient(LightKey)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        // 蠕虫钩
        Recipe.Create(WormHook)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient(NightKey)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        Recipe.Create(WormHook)
            .AddCondition(ImprovedStyleShort)
            .AddCondition(KilledNPC.AnyHasBeenKilled(NPCID.BigMimicCorruption,NPCID.BigMimicCrimson))
            .AddIngredient(NightKey)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        // 肌腱钩
        Recipe.Create(TendonHook)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient(NightKey)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        Recipe.Create(TendonHook)
            .AddCondition(ImprovedStyleShort)
            .AddCondition(KilledNPC.AnyHasBeenKilled(NPCID.BigMimicCorruption, NPCID.BigMimicCrimson))
            .AddIngredient(NightKey)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        // 静止钩
        Recipe.Create(StaticHook)
            .AddCondition(EnhancedStyleShort)
            .AddIngredient<SteampunkerItem>()
            .AddTile(TileID.CookingPots)
            .Register();

        // 刺钩
        Recipe.Create(ThornHook)
            .AddCondition(ImprovedStyleShort)
            .AddCondition(DownedPlantera)
            .AddIngredient(Stinger, 4)
            .AddIngredient(JungleSpores, 2)
            .AddIngredient(Vine, 8)
            .AddTile(TileID.WorkBenches)
            .Register();

        // 阴森钩
        Recipe.Create(SpookyHook)
            .AddCondition(ImprovedStyleShort)
            .AddCondition(DownedMourningWood)
            .AddIngredient(SpookyWood, 10)
            .AddTile(TileID.WorkBenches)
            .Register();

        // 圣诞钩
        Recipe.Create(ChristmasHook)
            .AddCondition(ImprovedStyleShort)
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
            .AddCondition(EnhancedStyleShort)
            .AddCondition(DownedEverscream)
            .AddIngredient(GrapplingHook)
            .AddIngredient(FallenStar)
            .AddTile(TileID.Anvils)
            .Register();

        // 反重力钩
        Recipe.Create(AntiGravityHook)
            .AddCondition(ImprovedStyleShort)
            .AddIngredient(MartianConduitPlating, 5)
            .AddTile(TileID.Sawmill)
            .Register();
    }
}
