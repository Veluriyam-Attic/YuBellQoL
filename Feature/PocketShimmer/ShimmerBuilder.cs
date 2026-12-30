namespace YuBellQoL.Feature.PocketShimmer;

public class ShimmerBuilder : BuilderToggle
{
    public override int NumberOfStates => 3;

    public override string Texture => "YuBellQoL/Feature/PocketShimmer/ShimmerBuilder_On";
    public override string HoverTexture => "YuBellQoL/Feature/PocketShimmer/ShimmerBuilder_On_Hover";

    private const string _path = "YuBellQoL/Feature/PocketShimmer/ShimmerBuilder";
    public static Texture2D Texture_On = Request<Texture2D>($"{_path}_On", AssetRequestMode.ImmediateLoad).Value;
    public static Texture2D Texture_Off = Request<Texture2D>($"{_path}_Off",AssetRequestMode.ImmediateLoad).Value;
    public static Texture2D Texture_On_Hover = Request<Texture2D>($"{_path}_On_Hover", AssetRequestMode.ImmediateLoad).Value;
    public static Texture2D Texture_Off_Hover = Request<Texture2D>($"{_path}_Off_Hover", AssetRequestMode.ImmediateLoad).Value;

    public bool IsLock => CurrentState == 0;
    public bool IsOn => CurrentState == 1;
    public bool IsOff => CurrentState == 2;

    public override string DisplayValue() => GetTextValue("Mods.YuBellQoL.PocketShimmer.BuilderToggle.DisplayName",GetTextValue($"Mods.YuBellQoL.PocketShimmer.BuilderToggle.{(IsOn ? "On" : "Off")}"));

    public override bool Draw(SpriteBatch spriteBatch, ref BuilderToggleDrawParams drawParams)
    {
        drawParams.Texture = IsOn ? Texture_On : Texture_Off;
        drawParams.Color = Color.White;

        return true;
    }

    public override bool DrawHover(SpriteBatch spriteBatch, ref BuilderToggleDrawParams drawParams)
    {
        drawParams.Texture = IsOn ? Texture_On_Hover : Texture_Off_Hover;
        drawParams.Color = Color.White;

        return true;
    }

    public override bool Active() => !IsLock;

    public override bool OnLeftClick(ref SoundStyle? sound)
    {
        if (IsLock)
            return false;

        CurrentState = IsOn ? 2 : 1;

        SoundEngine.PlaySound(SoundID.MenuTick);
        return false;
    }
}
