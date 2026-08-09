using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Events;
using Terraria.ID;

namespace YuBellQoL.Features.BossDefeatStateSwitch;

public class FuckBossLog : ModType
{
    protected override void Register() { }

    // orig：原方法 RightClick(UIMouseEvent) 的签名（实例方法把 self 放第一个参数）
    public delegate void Orig_RightClick(object self, UIMouseEvent evt);
    // detour：原委托 + 原方法参数，self 就是被右键的那个 TableOfContents 实例
    public delegate void RightClickDetour(Orig_RightClick orig, object self, UIMouseEvent evt);

    // ---- 反射缓存（BossChecklist 是弱引用，不在编译期依赖它）----
    private static FieldInfo f_TableOfContents_entry;
    private static PropertyInfo p_EntryInfo_Key;
    private static FieldInfo f_EntryInfo_modSource;
    private static FieldInfo f_EntryInfo_npcIDs;
    private static FieldInfo f_EntryInfo_downed;
    private static PropertyInfo p_TableOfContents_GetParentLog;
    private static PropertyInfo p_BossLogUI_HiddenEntriesMode;
    private static MethodInfo m_BossLogUI_RefreshPageContent;
    private static FieldInfo f_BossLogSystem_MarkedEntries;
    private static MethodInfo m_ModContent_NPCType;
    private static Assembly bclAssembly;
    private static MethodInfo m_BossTracker_FindEntryFromKey;
    private static FieldInfo f_BossChecklist_bossTracker;
    private static PropertyInfo p_EntryInfo_DisplayName;

    // BCL 自己维护的“击败”字段（血月、南瓜月、黑暗法师等原版没有记录的标志）
    private static readonly Dictionary<string, FieldInfo> bclDownedFields = new();

    public override void Load()
    {
        // 弱引用：BCL 没启用时直接跳过，不崩游戏
        if (!ModLoader.TryGetMod("BossChecklist", out Mod bcl))
            return;
        if(!DefeatConfig.Instance.EnbaleBossDefeatSwitch) return;

        #region 炸掉星号*喵
        // 找到 BCL 的 BossLogUI.UpdateTableofContents（私有实例方法）
        MethodInfo updateTableofContents = bcl.Code.GetType("BossChecklist.BossLogUI").GetMethod("UpdateTableofContents", BindingFlags.Instance | BindingFlags.NonPublic);
        // 用 IL 编辑把字符串“*”替换成空字符串
        MonoModHooks.Modify(updateTableofContents, il =>
        {
            ILCursor cursor = new(il);
            if (cursor.TryGotoNext(MoveType.Before, x => x.MatchLdstr("*")))
            {
                cursor.Remove();
                cursor.Emit(OpCodes.Ldstr, "");
            }
        });
        #endregion

        #region 修改右键逻辑
        // 注意：TableOfContents 是嵌套类，反射全名必须用“+”而不是“.”
        Type tableOfContents = bcl.Code.GetType("BossChecklist.UIElements.BossLogUIElements+TableOfContents");
        Type entryInfo = bcl.Code.GetType("BossChecklist.EntryInfo");
        Type bossLogUI = bcl.Code.GetType("BossChecklist.BossLogUI");
        Type bossLogSystem = bcl.Code.GetType("BossChecklist.Systems.BossLogSystem");
        Type downedSystem = bcl.Code.GetType("BossChecklist.Systems.DownedSystem");
        bclAssembly = bcl.Code;
        f_BossChecklist_bossTracker = bcl.Code.GetType("BossChecklist.BossChecklist")?.GetField("bossTracker", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
        m_BossTracker_FindEntryFromKey = bcl.Code.GetType("BossChecklist.BossTracker")?.GetMethod("FindEntryFromKey", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        // 缓存：右键方法 RightClick（public override，Instance|Public 能找到）
        MethodInfo tableOfContents_RightClick = tableOfContents.GetMethod("RightClick", BindingFlags.Instance | BindingFlags.Public);

        f_TableOfContents_entry = tableOfContents.GetField("entry", BindingFlags.Instance | BindingFlags.NonPublic);
        p_TableOfContents_GetParentLog = tableOfContents.GetProperty("GetParentLog", BindingFlags.Instance | BindingFlags.NonPublic);
        p_EntryInfo_Key = entryInfo.GetProperty("Key", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        p_EntryInfo_DisplayName = entryInfo.GetProperty("DisplayName", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        f_EntryInfo_modSource = entryInfo.GetField("modSource", BindingFlags.Instance | BindingFlags.NonPublic);
        f_EntryInfo_npcIDs = entryInfo.GetField("npcIDs", BindingFlags.Instance | BindingFlags.NonPublic);
        f_EntryInfo_downed = entryInfo.GetField("downed", BindingFlags.Instance | BindingFlags.NonPublic);
        p_BossLogUI_HiddenEntriesMode = bossLogUI.GetProperty("HiddenEntriesMode", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        m_BossLogUI_RefreshPageContent = bossLogUI.GetMethod("RefreshPageContent", BindingFlags.Instance | BindingFlags.Public);
        f_BossLogSystem_MarkedEntries = bossLogSystem?.GetField("MarkedEntries", BindingFlags.Static | BindingFlags.Public);

        // BCL 自建的击败标志（这些不在原版 NPC 里，必须走 BCL 自己的静态字段）
        void CacheDownedField(string key, string fieldName)
        {
            FieldInfo field = downedSystem?.GetField(fieldName, BindingFlags.Static | BindingFlags.Public);
            if (field != null)
                bclDownedFields[key] = field;
        }
        CacheDownedField("Terraria BloodMoon", "downedBloodMoon");
        CacheDownedField("Terraria FrostMoon", "downedFrostMoon");
        CacheDownedField("Terraria PumpkinMoon", "downedPumpkinMoon");
        CacheDownedField("Terraria Eclipse", "downedSolarEclipse");
        CacheDownedField("Terraria DD2DarkMageT3", "downedDarkMage");
        CacheDownedField("Terraria DD2OgreT3", "downedOgre");
        CacheDownedField("Terraria PirateShip", "downedFlyingDutchman");
        CacheDownedField("Terraria MartianSaucer", "downedMartianSaucer");

        void RightClick_Detour(Orig_RightClick orig, object self, UIMouseEvent evt)
        {
            // 配置关闭时保留 BCL 原本的右键行为
            if (DefeatConfig.Instance is not { EnbaleBossDefeatSwitch: true })
            {
                orig(self, evt);
                return;
            }

            object parentLog = p_TableOfContents_GetParentLog.GetValue(self);
            // 隐藏条目模式仍走原逻辑（右键切换隐藏）
            if (parentLog != null && (bool)p_BossLogUI_HiddenEntriesMode.GetValue(parentLog))
            {
                orig(self, evt);
                return;
            }

            object entry = f_TableOfContents_entry.GetValue(self);
            if (entry == null)
            {
                orig(self, evt);
                return;
            }

            string key = (string)p_EntryInfo_Key.GetValue(entry);
            string displayName = (string)p_EntryInfo_DisplayName.GetValue(entry);
            string modSource = (string)f_EntryInfo_modSource.GetValue(entry);
            Func<bool> downed = (Func<bool>)f_EntryInfo_downed.GetValue(entry);
            bool newValue = !downed();

            bool success;
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                // 客户端：先本地改一下让 UI 立即响应，同时把请求发给服务器写权威状态
                BossDefeatSync.RequestToggle(key, newValue);
                success = ApplyLocalToggle(entry, downed, key, newValue);
            }
            else
            {
                success = ApplyLocalToggle(entry, downed, key, newValue);
                // 服务器/主机：改完广播给所有客户端
                if (success && Main.netMode == NetmodeID.Server)
                    BroadcastAfterAuthoritative(key, Main.myPlayer);
            }

            if (!success)
            {
                Main.NewText(Language.GetTextValue("Mods.YuBellQoL.BossDefeatStateSwitch.Failed",displayName), Color.Red);
                return;
            }
            else
            {
                Main.NewText(Language.GetTextValue("Mods.YuBellQoL.BossDefeatStateSwitch.Success", displayName, 
                    (newValue ? 
                    Language.GetTextValue("Mods.YuBellQoL.BossDefeatStateSwitch.Defeated")
                    :
                    Language.GetTextValue("Mods.YuBellQoL.BossDefeatStateSwitch.Alive")
                    )), Color.LightGreen);
            }

            // 调试提示：如果写入后 downed() 没有立刻变成目标值，说明写错了状态源
            if (downed() != newValue)
                Main.NewText($"{key} 写入后状态不符：期望 {newValue}，实际 {downed()}。", Color.Orange);

            // 真正的状态已经改了，顺手把 BCL 的“手动标记”清掉，避免显示被旧标记干扰
            if (f_BossLogSystem_MarkedEntries?.GetValue(null) is HashSet<string> marked && marked.Remove(key))
            {
                // 单机直接生效；多人下交给 BCL 的同步包（尽力而为）
                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    try
                    {
                        Type networking = bcl.Code.GetType("BossChecklist.Networking");
                        networking?.GetMethod("RequestMarkedEntryUpdate", BindingFlags.Public | BindingFlags.Static)
                            ?.Invoke(null, new object[] { key, false });
                    }
                    catch { }
                }
            }

            SoundEngine.PlaySound(SoundID.Unlock);
            m_BossLogUI_RefreshPageContent.Invoke(parentLog, null);
        }

        MonoModHooks.Add(tableOfContents_RightClick, RightClick_Detour);
        #endregion
    }

    /// <summary>原版 BCL 内置条目：直接写游戏真正的静态标志。</summary>
    private static bool ApplyLocalToggle(object entry, Func<bool> downed, string key, bool value)
    {
        if (TrySetVanilla(key, value, Main.myPlayer))
            return true;
        if (TrySetGeneric(downed, value)) // 覆盖 Calamity 与其它 mod 的静态字段/静态属性
            return true;
        return TrySetAAModBestiary(entry, downed, value);
    }

    /// <summary>服务器收到客户端请求后，按权威状态执行切换。</summary>
    internal static bool ApplyAuthoritative(string key, bool value, int playerIndex)
    {
        if (TrySetVanilla(key, value, playerIndex))
            return true;

        object entry = FindEntryByKey(key);
        if (entry == null)
            return false;

        Func<bool> downed = (Func<bool>)f_EntryInfo_downed.GetValue(entry);
        if (TrySetGeneric(downed, value))
            return true;
        return TrySetAAModBestiary(entry, downed, value);
    }

    /// <summary>把服务器上的权威改动广播给所有客户端。</summary>
    internal static void BroadcastAfterAuthoritative(string key, int playerIndex)
    {
        if (key == "Terraria TorchGod")
            NetMessage.SendData(MessageID.SyncPlayer, -1, -1, null, playerIndex);
        else
            NetMessage.SendData(MessageID.WorldData);
    }

    private static object FindEntryByKey(string key)
    {
        object tracker = f_BossChecklist_bossTracker?.GetValue(null);
        return tracker == null ? null : m_BossTracker_FindEntryFromKey?.Invoke(tracker, new object[] { key });
    }

    private static bool TrySetVanilla(string key, bool value, int playerIndex = -1)
    {
        switch (key)
        {
            // Bosses
            case "Terraria KingSlime": NPC.downedSlimeKing = value; return true;
            case "Terraria EyeofCthulhu": NPC.downedBoss1 = value; return true;
            case "Terraria EaterofWorlds":
            case "Terraria BrainofCthulhu": NPC.downedBoss2 = value; return true;
            case "Terraria QueenBee": NPC.downedQueenBee = value; return true;
            case "Terraria Skeletron": NPC.downedBoss3 = value; return true;
            case "Terraria Deerclops": NPC.downedDeerclops = value; return true;
            case "Terraria WallofFlesh": Main.hardMode = value; return true;
            case "Terraria QueenSlimeBoss": NPC.downedQueenSlime = value; return true;
            case "Terraria TheTwins": NPC.downedMechBoss2 = value; return true;
            case "Terraria TheDestroyer": NPC.downedMechBoss1 = value; return true;
            case "Terraria SkeletronPrime": NPC.downedMechBoss3 = value; return true;
            case "Terraria Plantera": NPC.downedPlantBoss = value; return true;
            case "Terraria Golem": NPC.downedGolemBoss = value; return true;
            case "Terraria DD2Betsy": DD2Event.DownedInvasionT3 = value; return true;
            case "Terraria HallowBoss": NPC.downedEmpressOfLight = value; return true;
            case "Terraria DukeFishron": NPC.downedFishron = value; return true;
            case "Terraria CultistBoss": NPC.downedAncientCultist = value; return true;
            case "Terraria MoonLord": NPC.downedMoonlord = value; return true;

            // 特殊条目
            case "Terraria TorchGod":
                Player torchPlayer = playerIndex >= 0 && playerIndex < Main.player.Length ? Main.player[playerIndex] : Main.LocalPlayer;
                torchPlayer.unlockedBiomeTorches = value;
                return true;
            case "Terraria OldOnesArmy":
                DD2Event.DownedInvasionT1 = value;
                DD2Event.DownedInvasionT2 = value;
                DD2Event.DownedInvasionT3 = value;
                return true;
            case "Terraria LunarEvent":
                NPC.downedTowerSolar = value;
                NPC.downedTowerStardust = value;
                NPC.downedTowerNebula = value;
                NPC.downedTowerVortex = value;
                return true;

            // 入侵 / 事件
            case "Terraria GoblinArmy": NPC.downedGoblins = value; return true;
            case "Terraria FrostLegion": NPC.downedFrost = value; return true;
            case "Terraria PirateInvasion": NPC.downedPirates = value; return true;
            case "Terraria MartianMadness": NPC.downedMartians = value; return true;

            // 南瓜月 / 霜月小 Boss
            case "Terraria MourningWood": NPC.downedHalloweenTree = value; return true;
            case "Terraria Pumpking": NPC.downedHalloweenKing = value; return true;
            case "Terraria Everscream": NPC.downedChristmasTree = value; return true;
            case "Terraria SantaNK1": NPC.downedChristmasSantank = value; return true;
            case "Terraria IceQueen": NPC.downedChristmasIceQueen = value; return true;
        }

        // BCL 自建的击败标志
        if (bclDownedFields.TryGetValue(key, out FieldInfo field))
        {
            field.SetValue(null, value);
            return true;
        }

        return false;
    }

    /// <summary>
    /// 通用方案：顺着 downed 委托的 IL，找到它真正读取的静态 bool 字段，
    /// 或找到它调用的静态属性 getter，并调用对应的 setter。
    /// Calamity 的 DownedBossSystem 就是这种结构。
    /// </summary>
    private static bool TrySetGeneric(Func<bool> downed, bool value)
    {
        Action<bool> setter = FindWritableSetter(downed.Method);
        if (setter == null)
            return false;

        setter(value);
        return true;
    }

    private static Action<bool> FindWritableSetter(MethodBase method)
    {
        return FindWritableSetter(method, new HashSet<MethodBase>());
    }

    private static Action<bool> FindWritableSetter(MethodBase method, HashSet<MethodBase> visited)
    {
        if (method == null || !visited.Add(method))
            return null;

        List<ILInstruction> il = DecodeIL(method);
        if (il == null)
            return null;

        foreach (ILInstruction ins in il)
        {
            if (ins.Name == "ldsfld" && ins.Operand is FieldInfo field && field.IsStatic && field.FieldType == typeof(bool))
                return v => field.SetValue(null, v);

            if ((ins.Name == "call" || ins.Name == "callvirt") && ins.Operand is MethodInfo called)
            {
                // 法狗魂石：WorldSavingSystem.downedBoss[index]
                if (called.IsStatic && called.Name == "get_DownedBoss" && called.ReturnType == typeof(bool[]) &&
                    called.DeclaringType?.FullName == "FargowiltasSouls.Core.Systems.WorldSavingSystem")
                {
                    int index = -1;
                    for (int j = il.IndexOf(ins) + 1; j < il.Count; j++)
                    {
                        if (il[j].Name.StartsWith("ldc.i4") && il[j].Operand is int literal)
                        {
                            index = literal;
                            break;
                        }
                        if (il[j].Name is "ldelem.u1" or "ldelem.i1" or "ldelem.ref")
                            break;
                    }

                    if (index >= 0)
                    {
                        FieldInfo arrayField = called.DeclaringType.GetField("downedBoss", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                        return v =>
                        {
                            if (arrayField?.GetValue(null) is bool[] array && index < array.Length)
                                array[index] = v;
                        };
                    }
                }

                if (called.IsStatic && called.Name.StartsWith("get_") && called.ReturnType == typeof(bool))
                {
                    // 静态属性有 setter 就直接用（Calamity.DownedBossSystem 就是这种）
                    PropertyInfo property = called.DeclaringType?.GetProperty(
                        called.Name.Substring(4),
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                    if (property is { CanWrite: true })
                        return v => property.SetValue(null, v);
                }
            }
        }

        return null;
    }

    /// <summary>
    /// AAModClassic 特判：它的很多 Boss 用 Bestiary 击杀数（BeenKilled）判断。
    /// 直接把这些 NPC（含普通/觉醒两种形态）的击杀数写成 0/1，就是真正的状态。
    /// </summary>
    private static bool TrySetAAModBestiary(object entry, Func<bool> downed, bool value)
    {
        string modSource = (string)f_EntryInfo_modSource.GetValue(entry);
        if (modSource != "AAModClassic")
            return false;

        // 优先从 downed 委托的 IL 收集所有参与判定的 NPC 类型（普通形态 + 觉醒形态）
        HashSet<int> npcTypeIds = CollectAAModNpcTypeIds(downed);
        if (npcTypeIds.Count == 0 && f_EntryInfo_npcIDs.GetValue(entry) is System.Collections.IEnumerable npcIds)
        {
            foreach (object idObj in npcIds)
                npcTypeIds.Add((int)idObj);
        }

        bool any = false;
        foreach (int type in npcTypeIds)
        {
            if (!ContentSamples.NpcsByNetId.TryGetValue(type, out NPC sample))
                continue;

            string creditId = sample.GetBestiaryCreditId();
            if (string.IsNullOrEmpty(creditId))
                continue;

            Main.BestiaryTracker.Kills.SetKillCountDirectly(creditId, value ? 1 : 0);
            any = true;
        }

        return any;
    }

    /// <summary>
    /// 顺着 AAModClassic 的 downed 委托（必要时再进 AAWorld 的属性 getter），
    /// 找出所有 NPCExtensions.BeenKilled&lt;T&gt; 调用里用到的 NPC 类型。
    /// </summary>
    private static HashSet<int> CollectAAModNpcTypeIds(Func<bool> downed)
    {
        var result = new HashSet<int>();
        CollectAAModNpcTypeIds(downed.Method, result, new HashSet<MethodBase>());
        return result;
    }

    private static void CollectAAModNpcTypeIds(MethodBase method, HashSet<int> result, HashSet<MethodBase> visited)
    {
        if (method == null || !visited.Add(method))
            return;

        List<ILInstruction> il = DecodeIL(method);
        if (il == null)
            return;

        foreach (ILInstruction ins in il)
        {
            if ((ins.Name == "call" || ins.Name == "callvirt") && ins.Operand is MethodInfo called)
            {
                // BeenKilled<T>()：直接收集泛型参数对应的 ModNPC 类型
                if (called.Name == "BeenKilled" && called.IsGenericMethod && called.GetGenericArguments().Length == 1)
                {
                    Type npcClass = called.GetGenericArguments()[0];
                    try
                    {
                        m_ModContent_NPCType ??= typeof(ModContent).GetMethods()
                            .First(m => m.Name == "NPCType" && m.IsGenericMethodDefinition && m.GetParameters().Length == 0);
                        int npcType = (int)m_ModContent_NPCType.MakeGenericMethod(npcClass).Invoke(null, null);
                        result.Add(npcType);
                    }
                    catch { }
                }

                // AAWorld 的计算属性：继续看 getter 内部用了哪些 BeenKilled
                if (called.IsStatic && called.Name.StartsWith("get_") && called.DeclaringType?.FullName == "AAModClassic.AAWorld")
                    CollectAAModNpcTypeIds(called, result, visited);
            }
        }
    }

    // ---- 轻量 IL 解码器（只关心 call / ldsfld 这类带 token 的指令）----
    private sealed class ILInstruction
    {
        public string Name;
        public object Operand;
    }

    private static List<ILInstruction> DecodeIL(MethodBase method)
    {
        System.Reflection.MethodBody body = method?.GetMethodBody();
        if (body == null)
            return null;

        byte[] il = body.GetILAsByteArray();
        if (il == null)
            return null;

        Dictionary<ushort, System.Reflection.Emit.OpCode> opcodes = typeof(System.Reflection.Emit.OpCodes)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(System.Reflection.Emit.OpCode))
            .Select(f => (System.Reflection.Emit.OpCode)f.GetValue(null))
            .ToDictionary(o => unchecked((ushort)o.Value));

        var result = new List<ILInstruction>();
        int pos = 0;
        while (pos < il.Length)
        {
            ushort opVal = il[pos++];
            if (opVal == 0xFE && pos < il.Length)
                opVal = (ushort)(0xFE00 | il[pos++]);

            System.Reflection.Emit.OpCode op = opcodes.TryGetValue(opVal, out System.Reflection.Emit.OpCode found) ? found : default;
            int operandSize = op == default ? 0 : op.OperandType switch
            {
                System.Reflection.Emit.OperandType.InlineNone => 0,
                System.Reflection.Emit.OperandType.ShortInlineBrTarget or System.Reflection.Emit.OperandType.ShortInlineI or System.Reflection.Emit.OperandType.ShortInlineVar => 1,
                System.Reflection.Emit.OperandType.InlineVar => 2,
                System.Reflection.Emit.OperandType.InlineBrTarget or System.Reflection.Emit.OperandType.InlineField or System.Reflection.Emit.OperandType.InlineI
                    or System.Reflection.Emit.OperandType.InlineMethod or System.Reflection.Emit.OperandType.InlineSig or System.Reflection.Emit.OperandType.InlineString
                    or System.Reflection.Emit.OperandType.InlineTok or System.Reflection.Emit.OperandType.InlineType => 4,
                System.Reflection.Emit.OperandType.InlineI8 or System.Reflection.Emit.OperandType.InlineR => 8,
                System.Reflection.Emit.OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(il, pos),
                _ => 0
            };

            if (operandSize < 0 || pos + operandSize > il.Length)
                break;

            object operand = null;
            if (operandSize >= 4)
            {
                int token = BitConverter.ToInt32(il, pos);
                switch (op.OperandType)
                {
                    case System.Reflection.Emit.OperandType.InlineI:
                        operand = BitConverter.ToInt32(il, pos);
                        break;
                    case System.Reflection.Emit.OperandType.InlineMethod:
                        operand = SafeResolve(() => method.Module.ResolveMethod(token));
                        break;
                    case System.Reflection.Emit.OperandType.InlineField:
                        operand = SafeResolve(() => method.Module.ResolveField(token));
                        break;
                    case System.Reflection.Emit.OperandType.InlineType:
                        operand = SafeResolve(() => method.Module.ResolveType(token));
                        break;
                    case System.Reflection.Emit.OperandType.InlineString:
                        operand = SafeResolve(() => method.Module.ResolveString(token));
                        break;
                    case System.Reflection.Emit.OperandType.InlineTok:
                        operand = SafeResolve(() => method.Module.ResolveMember(token));
                        break;
                }
                pos += operandSize;
            }
            else if (operandSize > 0)
            {
                if (operandSize == 1 && op.Name == "ldc.i4.s")
                    operand = (int)(sbyte)il[pos];
                pos += operandSize;
            }

            if (operand == null && op.Name.StartsWith("ldc.i4."))
            {
                operand = op.Name switch
                {
                    "ldc.i4.m1" => -1,
                    "ldc.i4.0" => 0,
                    "ldc.i4.1" => 1,
                    "ldc.i4.2" => 2,
                    "ldc.i4.3" => 3,
                    "ldc.i4.4" => 4,
                    "ldc.i4.5" => 5,
                    "ldc.i4.6" => 6,
                    "ldc.i4.7" => 7,
                    "ldc.i4.8" => 8,
                    _ => null
                };
            }

            result.Add(new ILInstruction { Name = op == default ? "" : op.Name, Operand = operand });
        }

        return result;
    }

    private static T SafeResolve<T>(Func<T> resolver) where T : class
    {
        try { return resolver(); }
        catch { return null; }
    }
}
