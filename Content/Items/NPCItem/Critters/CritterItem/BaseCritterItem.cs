namespace YuBellQoL.Content.Items.NPCItem.Critters.CritterItem;

public abstract class BaseCritterItem : BaseNPCItem
{
    public override LocalizedText Tooltip => GetText($"Mods.YuBellQoL.Items.NPCItem.Critter.CommonTooltip");

    public override void SetDefaults()
    {
        Item.width = ContentSamples.NpcsByNetId[NPCType].width;
        Item.height = ContentSamples.NpcsByNetId[NPCType].height;
        // 不要删
        base.SetDefaults();
    }
}
