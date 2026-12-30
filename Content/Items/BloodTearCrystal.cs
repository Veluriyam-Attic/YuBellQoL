namespace YuBellQoL.Content.Items;

public class BloodTearCrystal : VeluriyamItem
{
    public override void SetDefaults()
    {
        Item.CloneDefaults(BloodMoonStarter);
    }

    public override bool IsLoadingEnabled(Mod mod)
    {
        return false;
    }
}
