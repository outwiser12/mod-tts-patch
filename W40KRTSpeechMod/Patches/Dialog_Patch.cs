// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.Dialog_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker;
using Kingmaker.Code.UI.MVVM.VM.Dialog.Dialog;
using Kingmaker.Localization;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch(typeof (DialogVM), "HandleOnCueShow")]
public static class Dialog_Patch
{
  public static void Postfix()
  {
    if (!Main.Enabled || !Main.Settings.AutoPlay)
      return;
    string key = Game.Instance?.DialogController?.CurrentCue?.Text?.Key;
    if (string.IsNullOrWhiteSpace(key))
      key = Game.Instance?.DialogController?.CurrentCue?.Text?.Shared?.String?.Key;
    if (string.IsNullOrWhiteSpace(key))
      return;
    if (!Main.Settings.AutoPlayIgnoreVoice && !string.IsNullOrWhiteSpace(LocalizationManager.Instance.SoundPack?.GetText(key, false)))
      Main.Speech?.Stop();
    else
      Main.Speech?.SpeakDialog(Game.Instance?.DialogController?.CurrentCue?.DisplayText, 0.5f);
  }
}
