// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.CharInfoSummaryPCView_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Code.UI.MVVM.View.ServiceWindows.CharacterInfo.Sections.Abilities;
using Kingmaker.Code.UI.MVVM.View.ServiceWindows.CharacterInfo.Sections.BuffsAndConditions;
using Kingmaker.Code.UI.MVVM.View.ServiceWindows.CharacterInfo.Sections.FactionsReputation;
using Kingmaker.Code.UI.MVVM.View.ServiceWindows.CharacterInfo.Sections.Summary;
using SpeechMod.Unity.Extensions;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch]
public class CharInfoSummaryPCView_Patch
{
  [HarmonyPatch(typeof (CharInfoSummaryPCView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void HookLabels(CharInfoSummaryPCView __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.m_ActionPoints.HookupTextToSpeech();
    __instance.m_ActionPointsLabel.HookupTextToSpeech();
    __instance.m_MovePoints.HookupTextToSpeech();
    __instance.m_MovePointsLabel.HookupTextToSpeech();
  }

  [HarmonyPatch(typeof (CharInfoStatusEffectsView), "RefreshView")]
  [HarmonyPostfix]
  public static void HookStatusEffects(CharInfoStatusEffectsView __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.m_StatusEffectsTitle.HookupTextToSpeech();
    __instance.m_NoStatusEffectsLabel.HookupTextToSpeech();
    StatusEffectBaseView widgetEntityView = __instance.m_WidgetEntityView;
    if (widgetEntityView == null)
      return;
    ((CharInfoFeatureSimpleBaseView) widgetEntityView).m_DisplayName.HookupTextToSpeech();
  }

  [HarmonyPatch(typeof (CharInfoProfitFactorItemPCView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void HookFator(CharInfoProfitFactorItemPCView __instance)
  {
    if (!Main.Enabled)
      return;
    ((CharInfoProfitFactorItemBaseView) __instance).m_Title.HookupTextToSpeech();
  }
}
