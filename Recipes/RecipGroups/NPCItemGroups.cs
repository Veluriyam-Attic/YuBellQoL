namespace YuBellQoL.Recipes.RecipGroups;

public class NPCItemGroups : ModSystem
{
    public static int AnyBeetle;

    public override void AddRecipeGroups()
    {
        AnyBeetle = RegisterGroupAny(
            this.Mod,
            nameof(AnyBeetle),
            "Mods.YuBellQoL.RecipeGroups.AnyBeetle",
            [ItemType<CochinealBeetleItem>(), ItemType<CyanBeetleItem>(), ItemType<LacBeetleItem>()]
            );

    }
}
