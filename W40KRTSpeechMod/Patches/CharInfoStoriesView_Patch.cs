// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.CharInfoStoriesView_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Code.UI.MVVM.View.ServiceWindows.CharacterInfo.Sections.Alignment.AlignmentHistory;
using Kingmaker.Code.UI.MVVM.View.ServiceWindows.CharacterInfo.Sections.Stories;
using SpeechMod.Unity.Extensions;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch]
public static class CharInfoStoriesView_Patch
{
  [HarmonyPatch(typeof (CharInfoStoriesView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void AddBiography(CharInfoStoriesView __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.m_BiographyTitle.HookupTextToSpeech();
    __instance.m_BiographyText.HookupTextToSpeech();
    __instance.m_EmptyBiographyText.HookupTextToSpeech();
  }

  [HarmonyPatch(typeof (CharInfoSoulMarkShiftRecordPCView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void AddSoulMarks(CharInfoSoulMarkShiftRecordPCView __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.m_Description.HookupTextToSpeech();
  }

  [HarmonyPatch(typeof (CharInfoChoicesMadeView), "Initialize")]
  [HarmonyPostfix]
  public static void AddHistoryLabel(CharInfoChoicesMadeView __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.m_Label.HookupTextToSpeech();
  }
}
