// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.JournalQuest_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Code.UI.MVVM.View.ServiceWindows.Journal;
using Kingmaker.Code.UI.MVVM.View.ServiceWindows.Journal.Base;
using Kingmaker.UI.TMPExtention.ScrambledTextMeshPro;
using SpeechMod.Unity;
using SpeechMod.Unity.Extensions;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch]
public static class JournalQuest_Patch
{
  private const string BUTTON_NAME = "SpeechMod_JQButton";
  private const string SURFACE_BLOCKING_IMAGE_PATH = "/SurfacePCView(Clone)/SurfaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/JournalView/Device/ContentGroup/Screen_view/ItemView/JournalQuestPCView/BodyGroup/ContentGroup/ObjectivesGroup/ServiceWindowStandardScrollView";
  private const string SPACE_BLOCKING_IMAGE_PATH = "/SpacePCView(Clone)/SpaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/JournalView/Device/ContentGroup/Screen_view/ItemView/JournalQuestPCView/BodyGroup/ContentGroup/ObjectivesGroup/ServiceWindowStandardScrollView";

  [HarmonyPatch(typeof (JournalQuestPCView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void AddDescription(JournalQuestPCView __instance)
  {
    if (!Main.Enabled)
      return;
    JournalQuest_Patch.FixBlockingUi("/SurfacePCView(Clone)/SurfaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/JournalView/Device/ContentGroup/Screen_view/ItemView/JournalQuestPCView/BodyGroup/ContentGroup/ObjectivesGroup/ServiceWindowStandardScrollView");
    JournalQuest_Patch.FixBlockingUi("/SpacePCView(Clone)/SpaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/JournalView/Device/ContentGroup/Screen_view/ItemView/JournalQuestPCView/BodyGroup/ContentGroup/ObjectivesGroup/ServiceWindowStandardScrollView");
    ScrambledTMP scrambledTmp1;
    if (__instance == null)
    {
      scrambledTmp1 = (ScrambledTMP) null;
    }
    else
    {
      ScrambledTMP[] componentsInChildren = ((Component) __instance).GetComponentsInChildren<ScrambledTMP>();
      scrambledTmp1 = componentsInChildren != null ? ((IEnumerable<ScrambledTMP>) componentsInChildren).FirstOrDefault<ScrambledTMP>() : (ScrambledTMP) null;
    }
    ScrambledTMP scrambledTmp2 = scrambledTmp1;
    if (Object.op_Inequality((Object) scrambledTmp2, (Object) null))
      scrambledTmp2.m_TextComponent.HookupTextToSpeech();
    __instance.m_DescriptionLabel.HookupTextToSpeech();
    __instance.m_PlaceLabel.HookupTextToSpeech();
    __instance.m_CompletionLabel.HookupTextToSpeech();
    __instance.m_ServiceMessageLabel.HookupTextToSpeech();
    ((BaseJournalItemPCView) __instance).m_StatusLabel.HookupTextToSpeech();
  }

  private static void FixBlockingUi(string path)
  {
    Transform transform = UIHelper.TryFind(path);
    if (!Object.op_Inequality((Object) transform, (Object) null))
      return;
    Image component = ((Component) transform).GetComponent<Image>();
    if (!Object.op_Inequality((Object) component, (Object) null))
      return;
    ((Graphic) component).raycastTarget = false;
  }

  [HarmonyPatch(typeof (JournalQuestObjectiveBaseView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void AddButtonsToParts(JournalQuestObjectiveBaseView __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.m_Title.TryAddButtonToTextMeshPro("SpeechMod_JQButton", new Vector2?(new Vector2(18f, -11f)), new Vector3?(new Vector3(0.8f, 0.8f, 1f)));
    __instance.m_Description.HookupTextToSpeech();
    __instance.m_Destination.HookupTextToSpeech();
    __instance.m_EtudeCounter.HookupTextToSpeech();
  }

  [HarmonyPatch(typeof (JournalQuestObjectiveAddendumBaseView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void AddAddendums(JournalQuestObjectiveAddendumBaseView __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.m_Description.HookupTextToSpeech();
    __instance.m_EtudeCounter.HookupTextToSpeech();
  }
}
