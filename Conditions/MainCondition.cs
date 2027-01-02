namespace YuBellQoL.Conditions;

public static class MainCondition
{
    public static Condition DisabledStyleShort = new ("Mods.YuBellQoL.Conditions.DisabledStyleShort", () => Instance.Style == Disabled);
    public static Condition ImprovedStyleShort = new("Mods.YuBellQoL.Conditions.ImprovedStyleShort", () => Instance.Style >= Improved);
    public static Condition EnhancedStyleShort = new("Mods.YuBellQoL.Conditions.EnhancedStyleShort", () => Instance.Style >= Enhanced);
    public static Condition UnlimitedStyleShort = new("Mods.YuBellQoL.Conditions.UnlimitedStyleShort", () => Instance.Style >= Unlimited);

    public static Condition DisabledStyle = new("Mods.YuBellQoL.Conditions.DisabledStyle", () => Instance.Style == Disabled);

    public static Condition ImprovedStyle = new("Mods.YuBellQoL.Conditions.ImprovedStyle", () => Instance.Style >= Improved);
    public static Condition EnhancedStyle = new("Mods.YuBellQoL.Conditions.EnhancedStyle", () => Instance.Style >= Enhanced);
    public static Condition UnlimitedStyle = new("Mods.YuBellQoL.Conditions.UnlimitedStyle", () => Instance.Style >= Unlimited);
}
