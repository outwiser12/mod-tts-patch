// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.LoadingScreenBaseView_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Code.UI.MVVM.View.LoadingScreen;
using SpeechMod.Unity.Extensions;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch]
public static class LoadingScreenBaseView_Patch
{
  [HarmonyPatch(typeof (LoadingScreenBaseView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void BindViewImplementation(LoadingScreenBaseView __instance)
  {
    if (!Main.Enabled)
      return;
    if (__instance != null)
      __instance.m_BottomDescriptionText.HookupTextToSpeech();
    if (__instance != null)
      __instance.m_BottomTitleText.HookupTextToSpeech();
    if (__instance != null)
      __instance.m_CharacterDescriptionText.HookupTextToSpeech();
    if (__instance != null)
      __instance.m_CharacterNameText.HookupTextToSpeech();
    if (__instance == null)
      return;
    __instance.m_LocationName.HookupTextToSpeech();
  }

  [HarmonyPatch(typeof (LoadingScreenBaseView), "Show")]
  [HarmonyPostfix]
  public static void Show(LoadingScreenBaseView __instance)
  {
    if (!Main.Enabled)
      return;
    Settings settings = Main.Settings;
    if ((settings != null ? (!settings.AutoStopPlaybackOnLoading ? 1 : 0) : 0) != 0)
      return;
    Main.Speech?.Stop();
  }
}
