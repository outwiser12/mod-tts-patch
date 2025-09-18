// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.SaveSlotBaseView_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.UI.MVVM.View.SaveLoad.Base;
using SpeechMod.Unity.Extensions;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch]
public class SaveSlotBaseView_Patch
{
  [HarmonyPatch(typeof (SaveLoadBaseView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void HookupLoadText(SaveLoadBaseView __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.m_DetailedSaveSlotView.m_NameLabel.HookupTextToSpeech();
    __instance.m_DetailedSaveSlotView.m_LocationLabel.HookupTextToSpeech();
    __instance.m_DetailedSaveSlotView.m_TimeInGameLabel.HookupTextToSpeech();
    __instance.m_DetailedSaveSlotView.m_DlcRequiredLabel.HookupTextToSpeech();
    __instance.m_DetailedSaveSlotView.m_DlcRequiredDescription.HookupTextToSpeech();
  }
}
