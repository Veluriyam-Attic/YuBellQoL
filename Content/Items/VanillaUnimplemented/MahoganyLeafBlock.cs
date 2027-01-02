namespace YuBellQoL.Content.Items.VanillaUnimplemented;

public class MahoganyLeafBlock : VeluriyamItem
{
    public override string LocalizationCategory => LocalizationCategories.Items.VanillaUnimplemented;

    public override void Load()
    {
        VeluriyamGlobalTile.Permanent_DropEvent += (int i, int j, int type) =>
        {
            if (type != TileID.LivingMahoganyLeaves)
                return;

            int num = Terraria.Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i * 16, j * 16, 16, 16, ItemType<MahoganyLeafBlock>(), 1, noBroadcast: false, -1);
            Main.item[num].TryCombiningIntoNearbyItems(num);
        };
    }

    public override void SetDefaults()
    {
        Item.CloneDefaults(Wood);

        Item.createTile = TileID.LivingMahoganyLeaves;
    }
}
