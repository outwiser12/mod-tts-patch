// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.JounalRumor_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Code.UI.MVVM.View.ServiceWindows.Journal;
using SpeechMod.Unity.Extensions;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch]
public class JounalRumor_Patch
{
  private const string BLOCKING_IMAGE_PATH = "/SurfacePCView(Clone)/SurfaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/JournalView/Device/ContentGroup/Screen_view/ItemView/JournalRumourPCView/BodyGroup/ServiceWindowStandardScrollView";
  private const string BLOCKING_BACKGROUND_PATH = "/SurfacePCView(Clone)/SurfaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/JournalView/Device/ContentGroup/Screen_view/ItemView/JournalRumourPCView/HeaderGroup/TitleGroup/Background";

  [HarmonyPatch(typeof (JournalRumourPCView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void Rumor(JournalRumourPCView __instance)
  {
    if (!Main.Enabled)
      return;
    JounalRumor_Patch.UnblockImage("/SurfacePCView(Clone)/SurfaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/JournalView/Device/ContentGroup/Screen_view/ItemView/JournalRumourPCView/BodyGroup/ServiceWindowStandardScrollView");
    JounalRumor_Patch.UnblockImage("/SurfacePCView(Clone)/SurfaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/JournalView/Device/ContentGroup/Screen_view/ItemView/JournalRumourPCView/HeaderGroup/TitleGroup/Background");
    __instance.m_TitleLabel.m_TextComponent.HookupTextToSpeech();
    __instance.m_CompletionLabel.HookupTextToSpeech();
    __instance.m_NoDataText.HookupTextToSpeech();
    __instance.m_DescriptionLabel.HookupTextToSpeech();
    ((BaseJournalItemPCView) __instance).m_StatusLabel.HookupTextToSpeech();
  }

  private static void UnblockImage(string path)
  {
    Transform transform = UIHelper.TryFind(path);
    if (Object.op_Equality((Object) transform, (Object) null))
      return;
    Image component = ((Component) transform).GetComponent<Image>();
    if (!Object.op_Inequality((Object) component, (Object) null))
      return;
    ((Graphic) component).raycastTarget = false;
  }
}
