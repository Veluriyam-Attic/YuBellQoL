using Terraria.ModLoader.IO;

namespace YuBellQoL.Features.SelectAmmo;

public class SelectAmmoGlobalItem : GlobalItem
{
    public override bool InstancePerEntity => true;

    public string test = "   ";

    public bool Modified = false;
    public int AmmoType = 0;

    public override bool? CanChooseAmmo(Item weapon, Item ammo, Player player)
    {
        if (AmmoType == 0 || Modified == false)
            return base.CanChooseAmmo(weapon, ammo, player);

        //Main.NewText($"弹药名字:{ammo.Name},是否可以选择{ammo.type == AmmoType}");
        return ammo.type == AmmoType;
    }

    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    {
    }

    public override void SaveData(Item item, TagCompound tag)
    {
        base.SaveData(item, tag);
    }

    public override void LoadData(Item item, TagCompound tag)
    {
        base.LoadData(item, tag);
    }


}
