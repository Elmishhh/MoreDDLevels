using HarmonyLib;
using MoreMountains.Feedbacks;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using UnityEngine;

namespace DDTestmod2.Patches
{
    [HarmonyPatch(typeof(XPSystem))]
    [HarmonyPatch("AddXP", MethodType.Normal)]
    public static class MaxLevelPatch
    {
        public static bool Prefix(ref XPSystem __instance, ref int amt)
        {
            var data = GameManager.I.data;

            amt = Mathf.RoundToInt((float)amt * GameManager.I.data.currentAscensionXPMult);
            GameManager.I.data.totalXPGained += amt;
            GameManager.I.data.totalXPGainedEver += amt;
            data.currentXP += Mathf.Max(0, amt);
            int level = data.level;
            while (data.currentXP >= __instance.XPNeeded(data.level))
            {
                data.currentXP -= __instance.XPNeeded(data.level);
                data.level++;
                __instance.OnLevelUp();
            }
            if (data.level >= 3)
            {
                AchievementManager.Instance.Unlock("levels3");
            }
            if (data.level >= 5)
            {
                AchievementManager.Instance.Unlock("levels5");
            }
            if (data.level >= 10)
            {
                AchievementManager.Instance.Unlock("levels10");
            }
            if (data.level == level)
            {
                __instance.onXPGain?.Invoke();
            }
            __instance.UpdateUI();
            return false;
        }
    }

    [HarmonyPatch(typeof(XPSystem))]
    [HarmonyPatch("GrantWaveXP", MethodType.Normal)]
    public static class XpAddPatch
    {
        public static bool Prefix(ref XPSystem __instance, ref int waveIdx)
        {
            int num = Mathf.RoundToInt((float)Mathf.RoundToInt(__instance.locationXPFactor * ((float)__instance.waveBase + __instance.waveScale * (float)waveIdx)) * (1f + __instance.upgrades.xpMultiplier));
            if (!GameManager.I.settings.burstMode)
            {
                num = Mathf.RoundToInt((float)num * 0.34f);
            }
            __instance.AddXP(num);
            __instance.xpBar.ShowGainPopup(num);
            return false;
        }
    }
}
