namespace YuBellQoL.Features.BetterDamageCalc.Content;

public class BDCConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;
    public override string LocalizationCategory => "BetterDamageCalc";

    public override ModConfig Clone()
    {
        return (BDCConfig)base.Clone();
    }

    public override void OnLoaded()
    {
        BetterDamageCalcNew.config = this;
    }

    [DefaultValue(false)]
    [LabelKey("$Mods.YuBellQoL.BetterDamageCalc.CalcByNPC")]
    [TooltipKey("$Mods.YuBellQoL.BetterDamageCalc.CalcByNPCDescription")]
    public bool CalcDamageByNPC;

    [DefaultValue(false)]
    [LabelKey("$Mods.YuBellQoL.BetterDamageCalc.CalcOtherDmg")]
    [TooltipKey("$Mods.YuBellQoL.BetterDamageCalc.CalcOtherDmgDescription")]
    public bool CalcOtherDamage;
}
