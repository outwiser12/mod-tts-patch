// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.BookEventView_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Code.UI.MVVM.View.Dialog.BookEvent;
using SpeechMod.Unity.Extensions;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch(typeof (BookEventCueView), "SetText")]
public static class BookEventView_Patch
{
  public static void Postfix(BookEventCueView __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.Text.HookupTextToSpeech();
  }
}
