// Decompiled with JetBrains decompiler
// Type: SpeechMod.KeyBinds.ToggleBarks
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker;
using Kingmaker.Code.UI.MVVM.View.Common.PC;
using Kingmaker.Code.UI.MVVM.VM.Common;
using Kingmaker.Code.UI.MVVM.VM.WarningNotification;
using Kingmaker.Localization;
using Kingmaker.Localization.Shared;
using Kingmaker.UI.InputSystems;
using Owlcat.Runtime.UI.MVVM;
using SpeechMod.Configuration.Settings;
using System;
using UnityEngine;

#nullable disable
namespace SpeechMod.KeyBinds;

public class ToggleBarks : ModHotkeySettingEntry
{
  private const string KEY = "barks.toggle";
  private const string TITLE = "Toggle Barks";
  private const string TOOLTIP = "Toggles playback of Barks";
  private const string DEFAULT_VALUE = "%B;;All;false";
  private const string BIND_NAME = "osmodium.speechmod.newcontrols.ui.barks.toggle";

  public ToggleBarks()
    : base("barks.toggle", "Toggle Barks", "Toggles playback of Barks", "%B;;All;false")
  {
  }

  public override SettingStatus TryEnable() => this.TryEnableAndPatch(typeof (ToggleBarks.Patches));

  [HarmonyPatch]
  private static class Patches
  {
    private static string _barksTurnedOnText = "SpeechMod: Barks turned ON!";
    private static string _barksTurnedOffText = "SpeechMod: Barks turned OFF!";
    private static IDisposable _disposableBinding;

    [HarmonyPatch(typeof (CommonPCView), "BindViewImplementation")]
    [HarmonyPostfix]
    private static void AddToggleBarksHotkey(CommonPCView __instance)
    {
      LocalizationPack currentPack1 = LocalizationManager.Instance.CurrentPack;
      string str1;
      if ((currentPack1 != null ? (currentPack1.TryGetText("osmodium.speechmod.feature.barks.toggle.on.notification", ref str1, false) ? 1 : 0) : 0) != 0)
        ToggleBarks.Patches._barksTurnedOnText = str1;
      LocalizationPack currentPack2 = LocalizationManager.Instance.CurrentPack;
      string str2;
      if ((currentPack2 != null ? (currentPack2.TryGetText("osmodium.speechmod.feature.barks.toggle.off.notification", ref str2, false) ? 1 : 0) : 0) != 0)
        ToggleBarks.Patches._barksTurnedOffText = str2;
      if (Game.Instance.Keyboard.m_Bindings.Exists((Predicate<KeyboardAccess.Binding>) (binding => binding.Name.Equals("osmodium.speechmod.newcontrols.ui.barks.toggle"))))
        ToggleBarks.Patches._disposableBinding.Dispose();
      ToggleBarks.Patches._disposableBinding = Game.Instance.Keyboard.Bind("osmodium.speechmod.newcontrols.ui.barks.toggle", (Action) (() => ToggleBarks.Patches.ToggleBarks(__instance)));
      ((ViewBase<CommonVM>) __instance)?.AddDisposable(ToggleBarks.Patches._disposableBinding);
    }

    private static void ToggleBarks(CommonPCView instance)
    {
      Main.Settings.PlaybackBarks = !Main.Settings.PlaybackBarks;
      if (Object.op_Equality((Object) instance, (Object) null) || Object.op_Equality((Object) instance.m_WarningsTextView, (Object) null))
        return;
      string str = Main.Settings.PlaybackBarks ? ToggleBarks.Patches._barksTurnedOnText : ToggleBarks.Patches._barksTurnedOffText;
      if (!Main.Settings.ShowNotificationOnPlaybackStop)
        return;
      instance.m_WarningsTextView?.Show(str, (WarningNotificationFormat) 0);
    }
  }
}
