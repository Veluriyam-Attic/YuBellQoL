namespace YuBellQoL.Content.Items.Feature;

public class ShimmeringHoneybrew : VeluriyamItem
{
    public override string LocalizationCategory => LocalizationCategories.Items.Feature;

    public override void SetDefaults()
    {
        Item.CloneDefaults(Ambrosia);
    }

    public override bool CanUseItem(Player player)
        => player.builderAccStatus[GetInstance<ShimmerBuilder>().Type] == 0;

    public override bool? UseItem(Player player)
    {
        int toggleType = GetInstance<ShimmerBuilder>().Type;

        if (player.builderAccStatus[toggleType] != 0)
            return false;

        player.builderAccStatus[toggleType] = 1;

        return base.UseItem(player);
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddCondition(ImprovedStyleShort)
            .AddCondition(NearShimmer)
            .AddIngredient(Bottle)
            .Register();

        CreateRecipe()
            .AddCondition(EnhancedStyleShort)
            .AddCondition(PocketShimmerLocked)
            .AddIngredient(Bottle)
            .Register();
    }
}
