// Decompiled with JetBrains decompiler
// Type: SpeechMod.Configuration.Settings.ModSettingEntry
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using Kingmaker.UI.Models.SettingsUI.SettingAssets;
using System;

#nullable disable
namespace SpeechMod.Configuration.Settings;

public abstract class ModSettingEntry
{
  public readonly string Key;
  public readonly string Title;
  public readonly string Tooltip;

  public SettingStatus Status { get; private set; }

  protected ModSettingEntry(string key, string title, string tooltip)
  {
    this.Key = key;
    this.Title = title;
    this.Tooltip = tooltip;
  }

  public abstract SettingStatus TryEnable();

  public abstract void BuildUIAndLink();

  public abstract UISettingsEntityBase GetUISettings();

  protected SettingStatus TryPatchInternal(params Type[] type)
  {
    if (this.Status != SettingStatus.NOT_APPLIED)
      return this.Status;
    try
    {
      foreach (Type type1 in type)
        ModConfigurationManager.Instance?.HarmonyInstance?.CreateClassProcessor(type1)?.Patch();
      this.Status = SettingStatus.WORKING;
      ModConfigurationManager.Instance?.ModEntry?.Logger?.Log(this.Title + " patch succeeded");
    }
    catch (Exception ex)
    {
      ModConfigurationManager.Instance?.ModEntry?.Logger?.Error($"{this.Title} patch exception: {ex.Message}");
      this.Status = SettingStatus.ERROR;
    }
    return this.Status;
  }
}
