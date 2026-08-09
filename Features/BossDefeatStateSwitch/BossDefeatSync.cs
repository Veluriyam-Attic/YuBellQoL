using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace YuBellQoL.Features.BossDefeatStateSwitch;

/// <summary>
/// 负责把右键切换请求从客户端送到服务器，由服务器写权威状态再广播回所有客户端。
/// </summary>
public static class BossDefeatSync
{
    internal static void HandlePacket(BinaryReader reader, int whoAmI)
    {
        if (reader.ReadByte() != 0)
            return;

        string key = reader.ReadString();
        bool value = reader.ReadBoolean();

        if (FuckBossLog.ApplyAuthoritative(key, value, whoAmI))
            FuckBossLog.BroadcastAfterAuthoritative(key, whoAmI);
    }

    internal static void RequestToggle(string key, bool value)
    {
        if (Main.netMode != NetmodeID.MultiplayerClient)
            return;

        ModPacket packet = ModContent.GetInstance<YuBellQoL>().GetPacket();
        packet.Write((byte)0);
        packet.Write(key);
        packet.Write(value);
        packet.Send();
    }
}
