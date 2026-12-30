namespace YuBellQoL.Feature.ShowDetailRecipeGroup
{
    internal class ModifyName : ModSystem
    {
        public override void PostSetupRecipes()
        {
            RecipeGroup.recipeGroups = RecipeGroup.recipeGroups.ToDictionary(
                kv => kv.Key,
                kv =>
                {
                    Func<string> original = kv.Value.GetText;
                    kv.Value.GetText = () => original() +
                        (ShowDetailRecipGroupConfig.Instance.ShowDetailRecipGroup
                            ? $" ({string.Join(", ", kv.Value.ValidItems.Select(t => Lang.GetItemName(t).Value).Distinct())})"
                            : "");

                    return kv.Value;
                });
        }
    }
}
