// Decompiled with JetBrains decompiler
// Type: SpeechMod.Main
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using SpeechMod.Configuration;
using SpeechMod.Configuration.Settings;
using SpeechMod.KeyBinds;
using SpeechMod.Unity;
using SpeechMod.Unity.Extensions;
using SpeechMod.Voice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityModManagerNet;

#nullable disable
namespace SpeechMod;

public static class Main
{
  public static UnityModManager.ModEntry.ModLogger Logger;
  public static SpeechMod.Settings Settings;
  public static bool Enabled;
  public static string[] FontStyleNames = Enum.GetNames(typeof (FontStyles));
  public static ISpeech Speech;
  private static bool m_Loaded = false;

  public static string NarratorVoice
  {
    get
    {
      Dictionary<string, string> voicesDict = Main.VoicesDict;
      return voicesDict == null ? (string) null : voicesDict.ElementAtOrDefault<KeyValuePair<string, string>>(Main.Settings.NarratorVoice).Key;
    }
  }

  public static string FemaleVoice
  {
    get
    {
      Dictionary<string, string> voicesDict = Main.VoicesDict;
      return voicesDict == null ? (string) null : voicesDict.ElementAtOrDefault<KeyValuePair<string, string>>(Main.Settings.FemaleVoice).Key;
    }
  }

  public static string MaleVoice
  {
    get
    {
      Dictionary<string, string> voicesDict = Main.VoicesDict;
      return voicesDict == null ? (string) null : voicesDict.ElementAtOrDefault<KeyValuePair<string, string>>(Main.Settings.MaleVoice).Key;
    }
  }

  public static Dictionary<string, string> VoicesDict
  {
    get
    {
      SpeechMod.Settings settings = Main.Settings;
      if (settings == null)
        return (Dictionary<string, string>) null;
      string[] availableVoices = settings.AvailableVoices;
      return availableVoices == null ? (Dictionary<string, string>) null : ((IEnumerable<string>) availableVoices).Select(v =>
      {
        string[] strArray1;
        if (v == null)
          strArray1 = (string[]) null;
        else
          strArray1 = v.Split('#');
        string[] strArray2 = strArray1;
        return (strArray2 != null ? (strArray2.Length != 2 ? 1 : 0) : 1) == 0 ? new
        {
          Key = strArray2[0],
          Value = strArray2[1]
        } : new{ Key = v, Value = "Unknown" };
      }).ToDictionary(p => p.Key, p => p.Value);
    }
  }

  private static bool Load(UnityModManager.ModEntry modEntry)
  {
    Debug.Log((object) "Warhammer 40K: Rogue Trader Speech Mod Initializing...");
    Main.Logger = modEntry?.Logger;
    if (!Main.SetSpeech())
      return false;
    Main.Settings = UnityModManager.ModSettings.Load<SpeechMod.Settings>(modEntry);
    Hooks.UpdateHoverColor();
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    modEntry.OnToggle = Main.\u003C\u003EO.\u003C0\u003E__OnToggle ?? (Main.\u003C\u003EO.\u003C0\u003E__OnToggle = new Func<UnityModManager.ModEntry, bool, bool>(Main.OnToggle));
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    modEntry.OnGUI = Main.\u003C\u003EO.\u003C1\u003E__OnGui ?? (Main.\u003C\u003EO.\u003C1\u003E__OnGui = new Action<UnityModManager.ModEntry>(Main.OnGui));
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    modEntry.OnSaveGUI = Main.\u003C\u003EO.\u003C2\u003E__OnSaveGui ?? (Main.\u003C\u003EO.\u003C2\u003E__OnSaveGui = new Action<UnityModManager.ModEntry>(Main.OnSaveGui));
    Harmony harmonyInstance = new Harmony(modEntry.Info?.Id);
    harmonyInstance.PatchAll(Assembly.GetExecutingAssembly());
    ModConfigurationManager.Build(harmonyInstance, modEntry, "osmodium.speechmod");
    Main.SetUpSettings();
    harmonyInstance.CreateClassProcessor(typeof (SettingsUIPatches)).Patch();
    Main.Logger?.Log(Main.Speech?.GetStatusMessage());
    if (!Main.SetAvailableVoices())
      return false;
    PhoneticDictionary.LoadDictionary();
    Debug.Log((object) "Warhammer 40K: Rogue Trader Speech Mod Initialized!");
    Main.m_Loaded = true;
    return true;
  }

  private static void SetUpSettings()
  {
    if (ModConfigurationManager.Instance.GroupedSettings.TryGetValue("main", out List<ModSettingEntry> _))
      return;
    ModConfigurationManager.Instance.GroupedSettings.Add("main", new List<ModSettingEntry>(2)
    {
      (ModSettingEntry) new PlaybackStop(),
      (ModSettingEntry) new ToggleBarks()
    });
  }

  private static bool SetAvailableVoices()
  {
    string[] availableVoices = Main.Speech?.GetAvailableVoices();
    if (availableVoices == null || availableVoices.Length == 0)
    {
      Main.Logger?.Warning("No available voices found! Disabling mod!");
      return false;
    }
    Main.Logger?.Log("Available voices:");
    foreach (string str in availableVoices)
      Main.Logger?.Log(str);
    Main.Logger?.Log("Setting available voices list...");
    for (int index = 0; index < availableVoices.Length; ++index)
    {
      string str = availableVoices[index];
      string[] strArray1;
      if (str == null)
        strArray1 = (string[]) null;
      else
        strArray1 = str.Split('#');
      string[] strArray2 = strArray1;
      if ((strArray2 != null ? (strArray2.Length != 2 ? 1 : 0) : 1) != 0 || string.IsNullOrEmpty(strArray2[1]))
        availableVoices[index] = availableVoices[index]?.Replace("#", "").Trim() + "#Unknown";
    }
    int? narratorVoice = Main.Settings?.NarratorVoice;
    int length1 = availableVoices.Length;
    if (narratorVoice.GetValueOrDefault() >= length1 & narratorVoice.HasValue)
    {
      Main.Logger?.Log("NarratorVoice was out of range, resetting to first voice available.");
      Main.Settings.NarratorVoice = 0;
    }
    int? femaleVoice = Main.Settings?.FemaleVoice;
    int length2 = availableVoices.Length;
    if (femaleVoice.GetValueOrDefault() >= length2 & femaleVoice.HasValue)
    {
      Main.Logger?.Log("FemaleVoice was out of range, resetting to first voice available.");
      Main.Settings.FemaleVoice = 0;
    }
    int? maleVoice = Main.Settings?.MaleVoice;
    int length3 = availableVoices.Length;
    if (maleVoice.GetValueOrDefault() >= length3 & maleVoice.HasValue)
    {
      Main.Logger?.Log("MaleVoice was out of range, resetting to first voice available.");
      Main.Settings.MaleVoice = 0;
    }
    Main.Settings.AvailableVoices = ((IEnumerable<string>) availableVoices).OrderBy<string, string>((Func<string, string>) (v => ((IEnumerable<string>) v.Split('#')).ElementAtOrDefault<string>(1))).ToArray<string>();
    return true;
  }

  private static bool SetSpeech()
  {
    RuntimePlatform platform = Application.platform;
    if (platform != 1)
    {
      if (platform == 2)
      {
        Main.Speech = (ISpeech) new WindowsSpeech();
        SpeechExtensions.AddUiElements<WindowsVoiceUnity>("WindowsVoice");
      }
      else
      {
        Main.Logger?.Critical($"Warhammer 40K: Rogue Trader SpeechMod is not supported on {Application.platform}!");
        return false;
      }
    }
    else
    {
      Main.Speech = (ISpeech) new AppleSpeech();
      SpeechExtensions.AddUiElements<AppleVoiceUnity>("AppleVoice");
    }
    return true;
  }

  private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
  {
    Main.Enabled = value;
    return true;
  }

  private static void OnGui(UnityModManager.ModEntry modEntry)
  {
    if (!Main.m_Loaded)
      return;
    MenuGUI.OnGui();
  }

  private static void OnSaveGui(UnityModManager.ModEntry modEntry)
  {
    Hooks.UpdateHoverColor();
    ((UnityModManager.ModSettings) Main.Settings)?.Save(modEntry);
  }
}
