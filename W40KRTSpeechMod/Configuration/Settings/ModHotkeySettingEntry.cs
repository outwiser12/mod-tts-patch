// Decompiled with JetBrains decompiler
// Type: SpeechMod.Configuration.Settings.ModHotkeySettingEntry
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using Kingmaker;
using Kingmaker.Blueprints;
using Kingmaker.Settings;
using Kingmaker.Settings.Entities;
using Kingmaker.Settings.Interfaces;
using Kingmaker.UI.InputSystems.Enums;
using Kingmaker.UI.Models.SettingsUI.SettingAssets;
using SpeechMod.Localization;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SpeechMod.Configuration.Settings;

public abstract class ModHotkeySettingEntry : ModSettingEntry
{
  public readonly SettingsEntityKeyBindingPair SettingEntity;

  public UISettingsEntityKeyBinding UiSettingEntity { get; private set; }

  public static bool ReSavingRequired { get; private set; }

  protected ModHotkeySettingEntry(
    string key,
    string title,
    string tooltip,
    string defaultKeyPairString)
    : base(key, title, tooltip)
  {
    try
    {
      this.SettingEntity = new SettingsEntityKeyBindingPair((ISettingsController) SettingsController.Instance, $"{ModConfigurationManager.Instance?.SettingsPrefix}.newcontrols.{this.Key}", new KeyBindingPair(defaultKeyPairString), false, true);
    }
    catch (Exception ex)
    {
      ModConfigurationManager.Instance?.ModEntry?.Logger?.Error($"Failed to create {this.Key} setting entity: {ex}");
    }
  }

  public override UISettingsEntityBase GetUISettings()
  {
    return (UISettingsEntityBase) this.UiSettingEntity;
  }

  public string GetBindName()
  {
    return $"{ModConfigurationManager.Instance?.SettingsPrefix}.newcontrols.ui.{this.Key}";
  }

  public override void BuildUIAndLink()
  {
    this.UiSettingEntity = this.MakeKeyBind();
    ((UISettingsEntityWithValueBase<KeyBindingPair>) this.UiSettingEntity).LinkSetting((SettingsEntity<KeyBindingPair>) this.SettingEntity);
    int num;
    ((IReadOnlySettingEntity<KeyBindingPair>) this.SettingEntity).OnValueChanged += (Action<KeyBindingPair>) (_param1 => num = (int) this.TryEnable());
  }

  private UISettingsEntityKeyBinding MakeKeyBind()
  {
    UISettingsEntityKeyBinding instance = ScriptableObject.CreateInstance<UISettingsEntityKeyBinding>();
    ((UISettingsEntityBase) instance).m_Description = ModLocalizationManager.CreateString($"{ModConfigurationManager.Instance?.SettingsPrefix}.feature.{this.Key}.description", this.Title);
    ((UISettingsEntityBase) instance).m_TooltipDescription = ModLocalizationManager.CreateString($"{ModConfigurationManager.Instance?.SettingsPrefix}.feature.{this.Key}.tooltip-description", this.Tooltip);
    ((Object) instance).name = $"{ModConfigurationManager.Instance?.SettingsPrefix}.newcontrols.ui.{this.Key}";
    ((UISettingsEntityBase) instance).m_EncyclopediaDescription = new List<BlueprintEncyclopediaPageReference>();
    return instance;
  }

  protected void RegisterKeybind()
  {
    if (this.Status != SettingStatus.NOT_APPLIED)
      return;
    KeyBindingPair keyBindingPair = ((SettingsEntity<KeyBindingPair>) this.SettingEntity).GetValue();
    if (keyBindingPair.Binding1.Key != null)
    {
      Game.Instance.Keyboard.RegisterBinding(this.GetBindName(), keyBindingPair.Binding1, keyBindingPair.GameModesGroup, keyBindingPair.TriggerOnHold, false);
      ModConfigurationManager.Instance?.ModEntry?.Logger?.Log($"{this.Title} binding 1 registered: {keyBindingPair.Binding1}");
    }
    else
      ModConfigurationManager.Instance?.ModEntry?.Logger?.Log(this.Title + " binding 1 empty");
    if (keyBindingPair.Binding2.Key != null)
    {
      Game.Instance.Keyboard.RegisterBinding(this.GetBindName(), keyBindingPair.Binding2, keyBindingPair.GameModesGroup, keyBindingPair.TriggerOnHold, false);
      ModConfigurationManager.Instance?.ModEntry?.Logger?.Log($"{this.Title} binding 2 registered: {keyBindingPair.Binding2}");
    }
    else
      ModConfigurationManager.Instance?.ModEntry?.Logger?.Log(this.Title + " binding 2 empty");
  }

  protected SettingStatus TryEnableAndPatch(Type type)
  {
    this.TryFix();
    if (this.Status != SettingStatus.NOT_APPLIED)
      return this.Status;
    this.RegisterKeybind();
    KeyBindingPair keyBindingPair = ((SettingsEntity<KeyBindingPair>) this.SettingEntity).GetValue();
    if (keyBindingPair.Binding1.Key != null || keyBindingPair.Binding2.Key != null)
      return this.TryPatchInternal(type);
    ModConfigurationManager.Instance?.ModEntry?.Logger?.Log(this.Title + " binding 1 and binding 2 empty, setting integration skipped");
    return SettingStatus.NOT_APPLIED;
  }

  private void TryFix()
  {
    KeyBindingPair keyBindingPair = ((SettingsEntity<KeyBindingPair>) this.SettingEntity).GetValue();
    GameModesGroup gameModesGroup = ((SettingsEntity<KeyBindingPair>) this.SettingEntity).DefaultValue.GameModesGroup;
    bool triggerOnHold = ((SettingsEntity<KeyBindingPair>) this.SettingEntity).DefaultValue.TriggerOnHold;
    if (keyBindingPair.GameModesGroup == gameModesGroup && keyBindingPair.TriggerOnHold == triggerOnHold)
      return;
    keyBindingPair.GameModesGroup = gameModesGroup;
    keyBindingPair.TriggerOnHold = triggerOnHold;
    ((SettingsEntity<KeyBindingPair>) this.SettingEntity).SetValueAndConfirm(keyBindingPair);
    ModHotkeySettingEntry.ReSavingRequired = true;
    ModConfigurationManager.Instance?.ModEntry?.Logger?.Log(this.Title + " had outdated hotkey settings, migrated.");
  }
}
