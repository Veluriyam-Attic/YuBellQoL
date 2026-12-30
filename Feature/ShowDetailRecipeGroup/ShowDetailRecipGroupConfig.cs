namespace YuBellQoL.Feature.ShowDetailRecipeGroup;

public class ShowDetailRecipGroupConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [DefaultValue(true)]
    public bool ShowDetailRecipGroup;

    public static ShowDetailRecipGroupConfig Instance;

    public override void OnLoaded() => Instance = this;
}
