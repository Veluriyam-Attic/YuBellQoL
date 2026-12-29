namespace YuBellQoL.Conditions;

public static class MainCondition
{
    public static Condition ImprovedStyle = new("Mods.YuBellQoL.Conditions.ImprovedStyle", () => Instance.Style >= Improved);
    public static Condition EnhancedStyle = new("Mods.YuBellQoL.Conditions.EnhancedStyle", () => Instance.Style >= Enhanced);
    public static Condition UnlimitedStyle = new("Mods.YuBellQoL.Conditions.UnlimitedStyle", () => Instance.Style >= Unlimited);


}
