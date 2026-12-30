namespace YuBellQoL.Conditions;

public static class FeatureCondition
{
    public static readonly Condition PocketShimmerUnlocked = new(
        "Mods.YuBellQoL.Conditions.PocketShimmerUnlocked",
        () => Main.LocalPlayer != null &&
              Main.LocalPlayer.builderAccStatus[GetInstance<ShimmerBuilder>().Type] != 0);
    public static readonly Condition PocketShimmerLocked = new(
        "Mods.YuBellQoL.Conditions.PocketShimmerLocked",
        () => Main.LocalPlayer != null &&
              Main.LocalPlayer.builderAccStatus[GetInstance<ShimmerBuilder>().Type] == 0);
    public static readonly Condition PocketShimmerOn = new(
        "Mods.YuBellQoL.Conditions.PocketShimmerOn",
        () => Main.LocalPlayer != null &&
              Main.LocalPlayer.builderAccStatus[GetInstance<ShimmerBuilder>().Type] == 1);
    public static readonly Condition PocketShimmerOff = new(
        "Mods.YuBellQoL.Conditions.PocketShimmerOff",
        () => Main.LocalPlayer != null &&
              Main.LocalPlayer.builderAccStatus[GetInstance<ShimmerBuilder>().Type] == 2);
}
