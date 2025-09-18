// Decompiled with JetBrains decompiler
// Type: SpeechMod.Configuration.Settings.ModToggleSettingEntry
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using Kingmaker.Settings;
using Kingmaker.Settings.Entities;
using Kingmaker.Settings.Interfaces;
using Kingmaker.UI.Models.SettingsUI.SettingAssets;
using SpeechMod.Localization;
using System;
using UnityEngine;

#nullable disable
namespace SpeechMod.Configuration.Settings;

public abstract class ModToggleSettingEntry : ModSettingEntry
{
  public readonly SettingsEntityBool SettingEntity;

  public UISettingsEntityBool UiSettingEntity { get; private set; }

  protected ModToggleSettingEntry(string key, string title, string tooltip, bool defaultValue)
    : base(key, title, tooltip)
  {
    this.SettingEntity = new SettingsEntityBool((ISettingsController) SettingsController.Instance, $"{ModConfigurationManager.Instance?.SettingsPrefix}.newcontrols.{this.Key}", defaultValue, false, true);
  }

  public override UISettingsEntityBase GetUISettings()
  {
    return (UISettingsEntityBase) this.UiSettingEntity;
  }

  public override void BuildUIAndLink()
  {
    this.UiSettingEntity = ScriptableObject.CreateInstance<UISettingsEntityBool>();
    ((UISettingsEntityBase) this.UiSettingEntity).m_Description = ModLocalizationManager.CreateString($"{ModConfigurationManager.Instance?.SettingsPrefix}.feature.{this.Key}.description", this.Title);
    ((UISettingsEntityBase) this.UiSettingEntity).m_TooltipDescription = ModLocalizationManager.CreateString($"{ModConfigurationManager.Instance?.SettingsPrefix}.feature.{this.Key}.tooltip-description", this.Tooltip);
    this.UiSettingEntity.DefaultValue = false;
    ((UISettingsEntityWithValueBase<bool>) this.UiSettingEntity).LinkSetting((SettingsEntity<bool>) this.SettingEntity);
    int num;
    ((IReadOnlySettingEntity<bool>) this.SettingEntity).OnValueChanged += (Action<bool>) (_param1 => num = (int) this.TryEnable());
  }

  protected SettingStatus TryEnableAndPatch(Type type)
  {
    if (((SettingsEntity<bool>) this.SettingEntity).GetValue())
      return this.TryPatchInternal(type);
    ModConfigurationManager.Instance?.ModEntry?.Logger?.Log(this.Title + " disabled, setting integration skipped");
    return SettingStatus.NOT_APPLIED;
  }
}
