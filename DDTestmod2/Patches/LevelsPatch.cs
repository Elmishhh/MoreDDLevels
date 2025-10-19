using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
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
                "RPP",  // description
                1,      // return wave on death
                2,      // money multiplier
                1,      // damage multiplier
                5);     // ascention multiplier

            CreateNewLevel(
                32,     // required level
                "RPP",  // description
                1,      // return wave on death
                2,      // money multiplier
                1,      // damage multiplier
                1);     // ascention multiplier

            Debug.Log("added new levels");

            RectTransform levelBarRC = __instance.transform.GetComponent<RectTransform>();
            levelBarRC.sizeDelta = new Vector2(levelBarRC.sizeDelta.x, (float)(3.294 * __instance.transform.childCount)); // extends the yellow line that connects between level upgrades down, default: 98.8 with 30 items

            RectTransform mainHolderRC = __instance.transform.parent.GetComponent<RectTransform>();
            mainHolderRC.sizeDelta = new Vector2(mainHolderRC.sizeDelta.x, (float)(3.5 * __instance.transform.childCount)); // extends the size of the scrollable menu, original is 105 with 30 items
        }
    }
    [HarmonyPatch(typeof(GameManager))]
    [HarmonyPatch("Initialise", MethodType.Normal)]
    public static class TestPatch
    {
        public static List<LocSO.Cell> keys = new()
        {
            new LocSO.Cell() { key = "RPP", value = new() { english = "Increase starting round by 1"} } // temporary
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
