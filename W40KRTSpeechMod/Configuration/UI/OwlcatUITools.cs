// Decompiled with JetBrains decompiler
// Type: SpeechMod.Configuration.UI.OwlcatUITools
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using Kingmaker.UI.Models.SettingsUI;
using Kingmaker.UI.Models.SettingsUI.SettingAssets;
using SpeechMod.Localization;
using UnityEngine;

#nullable disable
namespace SpeechMod.Configuration.UI;

public static class OwlcatUITools
{
  public static UISettingsGroup MakeSettingsGroup(
    string key,
    string name,
    params UISettingsEntityBase[] settings)
  {
    UISettingsGroup instance = ScriptableObject.CreateInstance<UISettingsGroup>();
    ((Object) instance).name = key;
    instance.Title = ModLocalizationManager.CreateString(key, name);
    instance.SettingsList = settings;
    return instance;
  }
}
