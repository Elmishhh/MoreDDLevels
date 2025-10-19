using BepInEx;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DDTestmod
{
    [BepInPlugin(PluginInfo.GUID, PluginInfo.Name, PluginInfo.Version)]
    public class Plugin : BaseUnityPlugin
    {
        public GameObject Volume;

        public static List<LevelDefinitionSO.LevelEntry> queuedEntries = new List<LevelDefinitionSO.LevelEntry>();
        public static bool definitionsAdded;

        GameObject attention; // used for updating the UI

        public static LevelManager LMInstance;
        public void Start()
        {

        }

        public void OnEnable()
        {
            HarmonyPatches.ApplyHarmonyPatches();
        }

        public void OnDisable()
        {
            HarmonyPatches.RemoveHarmonyPatches();
        }

        public void Update()
        {
            if (Volume == null)
            {
                Volume = GameObject.Find("Volume");
                return;
            }
            else if (Volume.activeSelf)
            {
                Volume.SetActive(false);
            }
        }

        public void LateUpdate()
        {
            if (attention == null)
            {
                attention = GameObject.Find("Main Camera/Canvas/HUD/Other Buttons/Levels/Attention");
                LevelRewardChecker checker = attention.GetComponent<LevelRewardChecker>();
                checker.Check();
                return;
            }
        }

        internal static LevelDefinitionSO.LevelEntry CreateNewLevelEntry(int requiredLevel, string description, int returnWaveOnDeath, float moneyMultiplier, float damageMultiplier, float ascendMultiplier, bool unlockAscension = false, List<string> unlockWeapons = null)
        {
            LevelDefinitionSO.LevelEntry entry = new LevelDefinitionSO.LevelEntry();
            entry.requiredLevel = requiredLevel;
            entry.description = description;
            entry.returnWaveOnDeath = returnWaveOnDeath;
            entry.moneyMultiplier = moneyMultiplier;
            entry.damageMultiplier = damageMultiplier;
            entry.ascendiumMultiplier = ascendMultiplier;
            entry.unlockAscension = unlockAscension;
            entry.unlockWeapons = unlockWeapons;
            return entry;
        }

        public static LevelUtil CreateNewLevel(int requiredLevel, string description, int returnWaveOnDeath, float moneyMultiplier, float damageMultiplier, float ascendMultiplier, bool unlockAscension = false, List<string> unlockWeapons = null)
        {
            //                                                                                                                                                                                Debug.Log("duplicating level object");
            GameObject duplicateLevel = GameObject.Instantiate(LMInstance.transform.GetChild(0).gameObject);
            //                                                                                                                                                                                Debug.Log("getting levelutil component");
            LevelUtil levelUtil = duplicateLevel.GetComponent<LevelUtil>();

            //                                                                                                                                                                                Debug.Log("creating new levelentry");
            if (unlockWeapons == null)
            {
                Debug.LogWarning("unlockWeapons is null, creating an empty list");
                unlockWeapons = new List<string>();
            }
            levelUtil.entry = CreateNewLevelEntry(requiredLevel, description, returnWaveOnDeath, moneyMultiplier, damageMultiplier, ascendMultiplier, unlockAscension, unlockWeapons);
            //                                                                                                                                                                                Debug.Log("adding new entry to level definitions");
            queuedEntries.Add(levelUtil.entry);
            //                                                                                                                                                                                Debug.Log("changing level name");
            duplicateLevel.transform.name = $"Level Unlock ({levelUtil.entry.requiredLevel})";
            //                                                                                                                                                                                Debug.Log("changing level parent");
            duplicateLevel.transform.SetParent(LMInstance.transform);
            //                                                                                                                                                                                Debug.Log("changing level tmpro stuff");
            levelUtil.levelText.text = $"Lv. {levelUtil.entry.requiredLevel}";
            levelUtil.unlockDesc.text = description;
            //                                                                                                                                                                                Debug.Log("level created successfully");
            return levelUtil;
        }

        public static void AddLocalizationDefinition(string key, string value)
        {
            LocSO.Cell LocalizationCell = new()
            {
                key = key,
                value = new() { english = value }
            };
            GameManager.I.loc.cells.Add(LocalizationCell);
        }
    }
}
