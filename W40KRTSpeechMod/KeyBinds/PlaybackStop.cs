// Decompiled with JetBrains decompiler
// Type: SpeechMod.KeyBinds.PlaybackStop
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker;
using Kingmaker.Code.UI.MVVM.View.Common.PC;
using Kingmaker.Code.UI.MVVM.VM.Common;
using Kingmaker.Code.UI.MVVM.VM.WarningNotification;
using Kingmaker.Localization;
using Kingmaker.UI.InputSystems;
using Owlcat.Runtime.UI.MVVM;
using SpeechMod.Configuration.Settings;
using SpeechMod.Voice;
using System;
using UnityEngine;

#nullable disable
namespace SpeechMod.KeyBinds;

public class PlaybackStop : ModHotkeySettingEntry
{
  private const string KEY = "playback.stop";
  private const string TITLE = "Stop playback";
  private const string TOOLTIP = "Stops playback of SpeechMod TTS.";
  private const string DEFAULT_VALUE = "%S;;All;false";
  private const string BIND_NAME = "osmodium.speechmod.newcontrols.ui.playback.stop";

  public PlaybackStop()
    : base("playback.stop", "Stop playback", "Stops playback of SpeechMod TTS.", "%S;;All;false")
  {
  }

  public override SettingStatus TryEnable()
  {
    return this.TryEnableAndPatch(typeof (PlaybackStop.Patches));
  }

  [HarmonyPatch]
  private static class Patches
  {
    private static string _playbackStoppedText = "SpeechMod: Playback stopped!";
    private static IDisposable _disposableBinding;

    [HarmonyPatch(typeof (CommonPCView), "BindViewImplementation")]
    [HarmonyPostfix]
    private static void AddStopPlaybackHotkey(CommonPCView __instance)
    {
      string str;
      if (!LocalizationManager.Instance.CurrentPack.TryGetText("osmodium.speechmod.feature.playback.stop.notification", ref str, false))
        PlaybackStop.Patches._playbackStoppedText = str;
      if (Game.Instance.Keyboard.m_Bindings.Exists((Predicate<KeyboardAccess.Binding>) (binding => binding.Name.Equals("osmodium.speechmod.newcontrols.ui.playback.stop"))))
        PlaybackStop.Patches._disposableBinding.Dispose();
      PlaybackStop.Patches._disposableBinding = Game.Instance.Keyboard.Bind("osmodium.speechmod.newcontrols.ui.playback.stop", (Action) (() => PlaybackStop.Patches.StopPlayback(__instance)));
      ((ViewBase<CommonVM>) __instance)?.AddDisposable(PlaybackStop.Patches._disposableBinding);
    }

    private static void StopPlayback(CommonPCView instance)
    {
      ISpeech speech = Main.Speech;
      if ((speech != null ? (!speech.IsSpeaking() ? 1 : 0) : 0) != 0)
        return;
      if (Object.op_Inequality((Object) instance.m_WarningsTextView, (Object) null) && Main.Settings.ShowNotificationOnPlaybackStop)
        instance.m_WarningsTextView?.Show(PlaybackStop.Patches._playbackStoppedText, (WarningNotificationFormat) 0);
      Main.Speech?.Stop();
    }
  }
}
