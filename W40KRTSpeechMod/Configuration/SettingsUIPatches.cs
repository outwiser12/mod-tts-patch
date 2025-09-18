// Decompiled with JetBrains decompiler
// Type: SpeechMod.Configuration.SettingsUIPatches
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker;
using Kingmaker.UI.InputSystems;
using Kingmaker.UI.Models.SettingsUI;
using Kingmaker.UI.Models.SettingsUI.SettingAssets;
using SpeechMod.Configuration.Settings;
using SpeechMod.Configuration.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace SpeechMod.Configuration;

[HarmonyPatch]
public static class SettingsUIPatches
{
  [HarmonyPatch(typeof (UISettingsManager), "Initialize")]
  [HarmonyPostfix]
  private static void AddSettingsGroup()
  {
    if (Game.Instance.UISettingsManager.m_SoundSettingsList.Any<UISettingsGroup>((Func<UISettingsGroup, bool>) (group =>
    {
      string name = ((Object) group).name;
      return name != null && name.StartsWith(ModConfigurationManager.Instance.SettingsPrefix);
    })))
      return;
    ModConfigurationManager.Instance?.Initialize();
    foreach (KeyValuePair<string, List<ModSettingEntry>> groupedSetting in ModConfigurationManager.Instance.GroupedSettings)
    {
      List<UISettingsGroup> soundSettingsList = Game.Instance.UISettingsManager.m_SoundSettingsList;
      if (soundSettingsList != null)
      {
        string key = $"{ModConfigurationManager.Instance.SettingsPrefix}.group.{groupedSetting.Key}";
        List<ModSettingEntry> source = groupedSetting.Value;
        UISettingsEntityBase[] array = source != null ? source.Select<ModSettingEntry, UISettingsEntityBase>((Func<ModSettingEntry, UISettingsEntityBase>) (x => x.GetUISettings())).ToArray<UISettingsEntityBase>() : (UISettingsEntityBase[]) null;
        // ISSUE: explicit non-virtual call
        __nonvirtual (soundSettingsList.Add(OwlcatUITools.MakeSettingsGroup(key, "Speech Mod", array)));
      }
    }
  }

  [HarmonyPatch(typeof (KeyboardAccess), "CanBeRegistered")]
  [HarmonyPrefix]
  public static bool CanRegisterAnything(ref bool __result, string name)
  {
    if (name == null || !name.StartsWith(ModConfigurationManager.Instance.SettingsPrefix))
      return true;
    __result = true;
    return false;
  }
}
