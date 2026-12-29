namespace YuBellQoL.Feature.BetterDamageCalc;

public class BetterDamageCalcNew : ModSystem
{
    public override void Load()
    {
        DamageData.Initialize();
    }

    public override void Unload()
    {
        DamageData.Reset();
        BetterDamageCalcNew.config = null;
    }

    public static BDCConfig config;
}
