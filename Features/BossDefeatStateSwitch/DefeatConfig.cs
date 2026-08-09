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
    [LabelKey("$Mods.YuBellQoL.BossDefeatStateSwitch.DefeatConfig.EnbaleBossDefeatSwitch.Label")]
    [TooltipKey("$Mods.YuBellQoL.BossDefeatStateSwitch.DefeatConfig.EnbaleBossDefeatSwitch.Tooltip")]
    public bool EnbaleBossDefeatSwitch;

    [DefaultValue(true)]
    [LabelKey("$Mods.YuBellQoL.BossDefeatStateSwitch.DefeatConfig.OnEnterWorldInfo.Label")]
    [TooltipKey("$Mods.YuBellQoL.BossDefeatStateSwitch.DefeatConfig.OnEnterWorldInfo.Tooltip")]
    public bool OnEnterWorldInfo;
}
