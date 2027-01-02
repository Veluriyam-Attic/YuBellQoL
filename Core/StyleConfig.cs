namespace YuBellQoL.Core;

public class StyleConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ServerSide;

    public enum QolStyle
    {
        Disabled,
        Improved,
        Enhanced,
        Unlimited,
    }

    [DefaultValue(Enhanced)]
    public QolStyle Style;

    public static StyleConfig Instance = null;

    public override void OnLoaded() => Instance = this;
}
