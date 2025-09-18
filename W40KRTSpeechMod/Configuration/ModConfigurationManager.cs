// Decompiled with JetBrains decompiler
// Type: SpeechMod.Configuration.ModConfigurationManager
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Settings;
using SpeechMod.Configuration.Settings;
using SpeechMod.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityModManagerNet;

#nullable disable
namespace SpeechMod.Configuration;

public class ModConfigurationManager
{
  public Dictionary<string, List<ModSettingEntry>> GroupedSettings = new Dictionary<string, List<ModSettingEntry>>();
  public string SettingsPrefix = Guid.NewGuid().ToString();
  private bool Initialized;

  public Harmony HarmonyInstance { get; protected set; }

  public UnityModManager.ModEntry ModEntry { get; protected set; }

  private ModConfigurationManager()
  {
  }

  public static void Build(
    Harmony harmonyInstance,
    UnityModManager.ModEntry modEntry,
    string settingsPrefix)
  {
    ModConfigurationManager.Instance.HarmonyInstance = harmonyInstance;
    ModConfigurationManager.Instance.ModEntry = modEntry;
    ModConfigurationManager.Instance.SettingsPrefix = settingsPrefix;
    ModLocalizationManager.Init();
  }

  public void Initialize()
  {
    if (this.Initialized)
      return;
    this.Initialized = true;
    foreach (ModSettingEntry modSettingEntry in this.GroupedSettings.SelectMany<KeyValuePair<string, List<ModSettingEntry>>, ModSettingEntry>((Func<KeyValuePair<string, List<ModSettingEntry>>, IEnumerable<ModSettingEntry>>) (settings => (IEnumerable<ModSettingEntry>) settings.Value)))
    {
      modSettingEntry.BuildUIAndLink();
      int num = (int) modSettingEntry.TryEnable();
    }
    if (!ModHotkeySettingEntry.ReSavingRequired)
      return;
    SettingsController.Instance.SaveAll();
    ModConfigurationManager.Instance.ModEntry.Logger.Log("Hotkey settings were migrated");
  }

  public static ModConfigurationManager Instance { get; } = new ModConfigurationManager();
}
