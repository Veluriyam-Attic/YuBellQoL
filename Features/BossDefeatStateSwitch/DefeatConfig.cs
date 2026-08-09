namespace YuBellQoL.Features.BossDefeatStateSwitch;

internal class DefeatConfig : ModConfig
{
    public override string LocalizationCategory => "BossDefeatStateSwitch";

    public static DefeatConfig Instance;

    public override void OnLoaded()
    {
        Instance = this;
    }

    public override ConfigScope Mode =>  ConfigScope.ServerSide;

    [ReloadRequired]
    [DefaultValue(true)]
    public bool EnbaleBossDefeatSwitch;
}
