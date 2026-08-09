namespace YuBellQoL.Features.BetterDamageCalc.Content;

public class DPSPlayer : ModPlayer
{
    public override void PostUpdateMiscEffects()
    {
        if (!DamageData.IsBosses && DamageData.AnyBosses())
        {
            DamageData.IsBosses = true;
        }
        if (DamageData.IsBosses && !DamageData.AnyBosses())
        {
            DamageData.IsBosses = false;
            Main.NewText(string.Concat(new string[]
            {
                    Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.YouHaveHit"),
                    DamageData.TotalHit.ToString(),
                    Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.TimesAndCrit"),
                    DamageData.CritHit.ToString(),
                    Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.TimesAndCritRate"),
                    Math.Round((double)((float)DamageData.CritHit / (float)DamageData.TotalHit * 100f), 3).ToString(),
                    Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.Percentage3")
            }), new Color?(Color.LightPink));
            this.CalcPercent();
            DamageData.Reset();
        }
    }

    public void CalcPercent()
    {
        Main.NewText(Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.Line1"), new Color?(Color.LightGreen));
        if (BetterDamageCalcNew.config.CalcDamageByNPC)
        {
            using (Dictionary<int, NPCDataClass>.KeyCollection.Enumerator enumerator = DamageData.NPCData.Keys.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    int NPCType = enumerator.Current;
                    string name = Lang.GetNPCName(NPCType).Value;
                    if (DamageData.NPCData[NPCType].SegmentType != -1)
                    {
                        name = name + Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.SegMark") + Lang.GetNPCName(DamageData.NPCData[NPCType].SegmentType).Value + ")";
                    }
                    Main.NewText("                [" + name + "]", new Color?(Color.LightGreen));
                    float TotalDmgForThisNPC = (float)DamageData.NPCData[NPCType].TotalDamage;
                    float TotalDmgForThisNPCIncludeSegs = (float)DamageData.NPCData[NPCType].TotalDamageIncludeSegs;
                    foreach (int ItemType in DamageData.NPCData[NPCType].MeleeDmg.Keys)
                    {
                        Main.NewText(string.Concat(new string[]
                        {
                                Lang.GetItemName(ItemType).Value,
                                Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.DamageDealt"),
                                DamageData.NPCData[NPCType].MeleeDmg[ItemType].ToString(),
                                Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.Percentage1"),
                                Math.Round((double)((float)DamageData.NPCData[NPCType].MeleeDmg[ItemType] / TotalDmgForThisNPC * 100f), 3).ToString(),
                                Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.Percentage2")
                        }), new Color?(Color.LightGreen));
                    }
                    foreach (string ProjName in DamageData.NPCData[NPCType].ProjDmg.Keys)
                    {
                        Main.NewText(string.Concat(new string[]
                        {
                                ProjName,
                                Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.DamageDealt"),
                                DamageData.NPCData[NPCType].ProjDmg[ProjName].ToString(),
                                Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.Percentage1"),
                                Math.Round((double)((float)DamageData.NPCData[NPCType].ProjDmg[ProjName] / TotalDmgForThisNPC * 100f), 3).ToString(),
                                Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.Percentage2")
                        }), new Color?(Color.LightGreen));
                    }
                    if (BetterDamageCalcNew.config.CalcOtherDamage)
                    {
                        if (DamageData.NPCData[NPCType].SegmentType == -1)
                        {
                            float value = (float)DamageData.NPCData[NPCType].TotalLife - TotalDmgForThisNPCIncludeSegs;
                            if (value > 0f)
                            {
                                Main.NewText(Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.OtherDamage") + value.ToString() + Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.Dot"), new Color?(Color.LightGreen));
                            }
                            else
                            {
                                Main.NewText(Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.OtherDamageTooSmall"), new Color?(Color.LightGreen));
                            }
                        }
                        else
                        {
                            Main.NewText(Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.OtherDamageSegs"), new Color?(Color.LightGreen));
                        }
                    }
                }
                goto IL_0684;
            }
        }
        Dictionary<int, int> TotalMeleeDmg = new Dictionary<int, int>();
        Dictionary<string, int> TotalProjDmg = new Dictionary<string, int>();
        float TotalDmg = 0f;
        foreach (int NPCType2 in DamageData.NPCData.Keys)
        {
            foreach (int ItemType2 in DamageData.NPCData[NPCType2].MeleeDmg.Keys)
            {
                if (!TotalMeleeDmg.ContainsKey(ItemType2))
                {
                    TotalMeleeDmg.Add(ItemType2, 0);
                }
                Dictionary<int, int> dictionary = TotalMeleeDmg;
                int num = ItemType2;
                dictionary[num] += DamageData.NPCData[NPCType2].MeleeDmg[ItemType2];
                TotalDmg += (float)DamageData.NPCData[NPCType2].MeleeDmg[ItemType2];
            }
            foreach (string ProjName2 in DamageData.NPCData[NPCType2].ProjDmg.Keys)
            {
                if (!TotalProjDmg.ContainsKey(ProjName2))
                {
                    TotalProjDmg.Add(ProjName2, 0);
                }
                Dictionary<string, int> dictionary2 = TotalProjDmg;
                string text = ProjName2;
                dictionary2[text] += DamageData.NPCData[NPCType2].ProjDmg[ProjName2];
                TotalDmg += (float)DamageData.NPCData[NPCType2].ProjDmg[ProjName2];
            }
        }
        foreach (int ItemType3 in TotalMeleeDmg.Keys)
        {
            Main.NewText(string.Concat(new string[]
            {
                    Lang.GetItemName(ItemType3).Value,
                    Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.DamageDealt"),
                    TotalMeleeDmg[ItemType3].ToString(),
                    Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.Percentage1"),
                    Math.Round((double)((float)TotalMeleeDmg[ItemType3] / TotalDmg * 100f), 3).ToString(),
                    Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.Percentage2")
            }), new Color?(Color.LightGreen));
        }
        foreach (string ProjName3 in TotalProjDmg.Keys)
        {
            Main.NewText(string.Concat(new string[]
            {
                    ProjName3,
                    Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.DamageDealt"),
                    TotalProjDmg[ProjName3].ToString(),
                    Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.Percentage1"),
                    Math.Round((double)((float)TotalProjDmg[ProjName3] / TotalDmg * 100f), 3).ToString(),
                    Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.Percentage2")
            }), new Color?(Color.LightGreen));
        }
    IL_0684:
        Main.NewText(Language.GetTextValue("Mods.YuBellQoL.BetterDamageCalc.Line2"), new Color?(Color.LightGreen));
    }

    public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (target.friendly)
        {
            return;
        }
        if (DamageData.IsBosses)
        {
            DamageData.TotalHit++;
            if (hit.Crit)
            {
                DamageData.CritHit++;
            }
            DamageData.MeleeTotalDmg += hit.Damage;
            if (!DamageData.NPCData.ContainsKey(target.type))
            {
                DamageData.NPCData.Add(target.type, new NPCDataClass());
                if (target.realLife != -1)
                {
                    DamageData.NPCData[target.type].SegmentType = Main.npc[target.realLife].type;
                    if (!DamageData.NPCData.ContainsKey(Main.npc[target.realLife].type))
                    {
                        DamageData.NPCData.Add(Main.npc[target.realLife].type, new NPCDataClass());
                    }
                    DamageData.NPCData[Main.npc[target.realLife].type].TotalDamageIncludeSegs += hit.Damage;
                    if (!target.GetGlobalNPC<MarkGNPC>().Marked)
                    {
                        DamageData.NPCData[Main.npc[target.realLife].type].TotalLife += target.lifeMax;
                        target.GetGlobalNPC<MarkGNPC>().Marked = true;
                    }
                }
                else if (!target.GetGlobalNPC<MarkGNPC>().Marked)
                {
                    DamageData.NPCData[target.type].TotalLife += target.lifeMax;
                    target.GetGlobalNPC<MarkGNPC>().Marked = true;
                }
            }
            DamageData.NPCData[target.type].TotalDamage += hit.Damage;
            DamageData.NPCData[target.type].TotalDamageIncludeSegs += hit.Damage;
            if (!DamageData.NPCData[target.type].MeleeDmg.ContainsKey(item.type))
            {
                DamageData.NPCData[target.type].MeleeDmg.Add(item.type, 0);
            }
            Dictionary<int, int> meleeDmg = DamageData.NPCData[target.type].MeleeDmg;
            int type = item.type;
            meleeDmg[type] += hit.Damage;
        }
    }

    public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (target.friendly)
        {
            return;
        }
        if (DamageData.IsBosses)
        {
            DamageData.TotalHit++;
            if (hit.Crit)
            {
                DamageData.CritHit++;
            }
            DamageData.ProjTotalDmg += hit.Damage;
            string ProjName = Lang.GetProjectileName(proj.type).Value;
            if (!DamageData.NPCData.ContainsKey(target.type))
            {
                DamageData.NPCData.Add(target.type, new NPCDataClass());
                if (target.realLife != -1)
                {
                    DamageData.NPCData[target.type].SegmentType = Main.npc[target.realLife].type;
                    if (!DamageData.NPCData.ContainsKey(Main.npc[target.realLife].type))
                    {
                        DamageData.NPCData.Add(Main.npc[target.realLife].type, new NPCDataClass());
                    }
                    DamageData.NPCData[Main.npc[target.realLife].type].TotalDamageIncludeSegs += hit.Damage;
                    if (!target.GetGlobalNPC<MarkGNPC>().Marked)
                    {
                        DamageData.NPCData[Main.npc[target.realLife].type].TotalLife += target.lifeMax;
                        target.GetGlobalNPC<MarkGNPC>().Marked = true;
                    }
                }
                else if (!target.GetGlobalNPC<MarkGNPC>().Marked)
                {
                    DamageData.NPCData[target.type].TotalLife += target.lifeMax;
                    target.GetGlobalNPC<MarkGNPC>().Marked = true;
                }
            }
            DamageData.NPCData[target.type].TotalDamage += hit.Damage;
            DamageData.NPCData[target.type].TotalDamageIncludeSegs += hit.Damage;
            if (!DamageData.NPCData[target.type].ProjDmg.ContainsKey(ProjName))
            {
                DamageData.NPCData[target.type].ProjDmg.Add(ProjName, 0);
            }
            Dictionary<string, int> projDmg = DamageData.NPCData[target.type].ProjDmg;
            string text = ProjName;
            projDmg[text] += hit.Damage;
        }
    }
}
