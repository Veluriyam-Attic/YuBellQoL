using System.IO;

namespace YuBellQoL;

public class YuBellQoL : Mod
{
    public override void HandlePacket(BinaryReader reader, int whoAmI)
    {
        Features.BossDefeatStateSwitch.BossDefeatSync.HandlePacket(reader, whoAmI);
    }
}
