namespace YuBellQoL.Features.BossDefeatStateSwitch;

public class DefeatStatePlayer : ModPlayer
{
    public override void OnEnterWorld()
    {
        if (DefeatConfig.Instance.OnEnterWorldInfo)
        {
            Main.NewText(Language.GetTextValue("Mods.YuBellQoL.BossDefeatStateSwitch.OnEnterWorldInfo"));
        }
    }
}
