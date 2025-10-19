using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using static DDTestmod.Plugin;

namespace DDTestmod.Patches
{

    [HarmonyPatch(typeof(LevelManager))]
    [HarmonyPatch("Awake", MethodType.Normal)]
    public static class NewLevelsPatch
    {
        public static void Prefix(ref LevelManager __instance)
        {
            LMInstance = __instance;

            CreateNewLevel(
                31,     // required level
                "DB10",  // description
                1,      // return wave on death
                1,      // money multiplier
                1.1f,      // damage multiplier
                1);     // ascention multiplier
            CreateNewLevel(32, "DB10", 1, 1, 1.1f, 1); // x1.1 damage multipliers
            CreateNewLevel(33, "DB10", 1, 1, 1.1f, 1);
            CreateNewLevel(34, "DB10", 1, 1, 1.1f, 1);
            CreateNewLevel(35, "RS30", 30, 1, 1, 1); // start at round 30
            CreateNewLevel(36, "DB10", 1, 1, 1.1f, 1);
            CreateNewLevel(37, "DB10", 1, 1, 1.1f, 1);
            CreateNewLevel(38, "DB10", 1, 1, 1.1f, 1);
            CreateNewLevel(39, "DB10", 1, 1, 1.1f, 1);
            CreateNewLevel(40, "DB10", 1, 1, 1.1f, 1);
            for (int i = 41; i < 151; i++)
            {
                CreateNewLevel(i, "DB10", 1, 1, 1.1f, 1);
            }

            Debug.Log("added new levels");


            RectTransform levelBarRC = __instance.transform.GetComponent<RectTransform>();
            float connectorSizeY = 3.3786f * (__instance.transform.childCount); //
            Debug.Log($"{connectorSizeY}, {__instance.transform.childCount}");
            levelBarRC.sizeDelta = new Vector2(levelBarRC.sizeDelta.x, connectorSizeY); // extends the yellow line that connects between level upgrades down, default: 98.8 with 30 items

            RectTransform mainHolderRC = __instance.transform.parent.GetComponent<RectTransform>();
            mainHolderRC.sizeDelta = new Vector2(mainHolderRC.sizeDelta.x, (float)(3.4333 * __instance.transform.childCount)); // extends the size of the scrollable menu, original is 105 with 30 items

            ScrollRect scrollbar = __instance.transform.parent.parent.parent.GetComponent<ScrollRect>(); // (Main Camera/Canvas/Levels/BG/Scroll Area)
            scrollbar.normalizedPosition = new Vector2(1, 1);
        }
    }
    [HarmonyPatch(typeof(GameManager))]
    [HarmonyPatch("Initialise", MethodType.Normal)]
    public static class TestPatch
    {
        public static List<LocSO.Cell> keys = new()
        {
            new LocSO.Cell() { key = "RS30", value = new() { english = "Start at up to wave 30 upon death"} },
            new LocSO.Cell() { key = "DB10", value = new() { english = "Damage multiplier x1.1"} }
        };
        public static void Prefix(ref GameManager __instance)
        {
            foreach (var entry in queuedEntries)
            {
                __instance.levelDefinitions.levels.Add(entry);
            }
            foreach (var cell in keys)
            {
                __instance.loc.cells.Add(cell);
            }
        }
    }
}
