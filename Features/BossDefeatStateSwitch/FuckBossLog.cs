// ============================================================
// 本文件用于对 BossChecklist（BCL）做弱引用兼容的补丁：
// 1. 把 BCL 目录里的“*”星号标记替换为空字符串；
// 2. 修改目录条目的右键逻辑：右键时不再只改 BCL 的显示状态，
//    而是顺着“是否已击败”的 Func<bool> 委托的 IL，追到真正
//    存状态的字段/属性（可能是原版的 NPC.downedBoss1，也可能
//    是别的 mod 的存档字段/自动属性 backing field），直接
//    SetValue 修改真实击败状态。
// ============================================================

// 用别名固定指向 System.Reflection.Emit 的类型，避免和全局 using 的 Mono.Cecil.Cil 同名类型冲突
using EmitOpCode = System.Reflection.Emit.OpCode;
using EmitOpCodes = System.Reflection.Emit.OpCodes;
using EmitOperandType = System.Reflection.Emit.OperandType;


namespace YuBellQoL.Features.BossDefeatStateSwitch;

public class FuckBossLog : ModType
{
    protected override void Register() { }

    // orig：原方法 RightClick(UIMouseEvent) 的签名（实例方法把 self 放第一个参数）
    public delegate void Orig_RightClick(object self, UIMouseEvent evt);
    // detour：原委托 + 原方法参数，self 就是被右键的那个 TableOfContents 实例
    public delegate void RightClickDetour(Orig_RightClick orig, object self, UIMouseEvent evt);

    public override void Load()
    {
        // 弱引用：BCL 没启用时直接跳过，不崩游戏
        if (ModLoader.TryGetMod("BossChecklist", out Mod bcl))
        {
            #region 炸掉星号*喵
            // 找到 BCL 的 BossLogUI.UpdateTableofContents（私有实例方法）
            MethodInfo UpdateTableofContents = bcl.Code.GetType("BossChecklist.BossLogUI").GetMethod("UpdateTableofContents", BindingFlags.Instance | BindingFlags.NonPublic);
            // 用 IL 编辑把字符串“*”替换成空字符串
            MonoModHooks.Modify(UpdateTableofContents, ((il) =>
            {
                ILCursor cursor = new(il);

                if (cursor.TryGotoNext(MoveType.Before,
                    x => x.MatchLdstr("*")
                    ))
                {
                    cursor.Remove();
                    cursor.Emit(OpCodes.Ldstr, "");
                }

            }));
            #endregion

            #region 修改右键逻辑
            // 注意：TableOfContents 是嵌套类，反射全名必须用“+”而不是“.”
            Type TableOfContents = bcl.Code.GetType("BossChecklist.UIElements.BossLogUIElements+TableOfContents");

            // 缓存：右键方法 RightClick（public override，Instance|Public 能找到）
            MethodInfo TableOfContents_RightClick = TableOfContents.GetMethod("RightClick", BindingFlags.Instance | BindingFlags.Public);
            // 缓存：internal 属性 GetParentLog
            PropertyInfo TableOfContents_GetParentLog = TableOfContents.GetProperty("GetParentLog", BindingFlags.Instance | BindingFlags.NonPublic);;

            // 缓存：BossLogSystem.MarkedEntries 静态字段
            FieldInfo BossLogSystem_MarkedEntries = bcl.Code.GetType("BossChecklist.Systems.BossLogSystem")
                ?.GetField("MarkedEntries", BindingFlags.Static | BindingFlags.Public);

            // 缓存：BossLogUI.RefreshPageContent 方法（public 无参）
            MethodInfo BossLogUI_RefreshPageContent = bcl.Code.GetType("BossChecklist.BossLogUI").GetMethod("RefreshPageContent", BindingFlags.Instance | BindingFlags.Public);

            void RightClick_Detour(Orig_RightClick orig,object self, UIMouseEvent evt)
            {
                orig(self,evt);


                PropertyInfo GetParentLog = self.GetType().GetProperty("GetParentLog", BindingFlags.Instance | BindingFlags.NonPublic); ;
                BossLogSystem_MarkedEntries.SetValue(self, new HashSet<string>());

                BossLogUI_RefreshPageContent.Invoke(GetParentLog.GetValue(self), null);
            }

            MonoModHooks.Add(TableOfContents_RightClick, RightClick_Detour);
            #endregion
        }
    }
}
