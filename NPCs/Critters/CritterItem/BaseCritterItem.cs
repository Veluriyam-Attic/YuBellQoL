namespace YuBellQoL.NPCs.Critters.CritterItem;

public abstract class BaseCritterItem : BaseNPCItem
{
    public override LocalizedText Tooltip => Language.GetText($"Mods.YuBellQoL.Items.CritterItem.CommonTooltip");

    public override void SetDefaults()
    {
        Item.width = ContentSamples.NpcsByNetId[NPCType].width;
        Item.height = ContentSamples.NpcsByNetId[NPCType].height;
        // 不要删
        base.SetDefaults();
    }
}
