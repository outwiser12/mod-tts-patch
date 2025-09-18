// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.MessageBoxPCView_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Code.UI.MVVM.View.MessageBox;
using Kingmaker.Code.UI.MVVM.View.MessageBox.PC;
using SpeechMod.Unity.Extensions;
using UnityEngine.EventSystems;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch(typeof (MessageBoxPCView), "BindViewImplementation")]
public class MessageBoxPCView_Patch
{
  private const string INPUT_BOX_TEXT_PATH = "/MainMenuPCView(Clone)/UICanvas/CharGenContextPCView/CharGenPCView/Content/PhaseDetailedViews/CharGenShipPhaseDetailedPCView/CharGenChangeNameMessageBoxPCView/CommonModalWindow/Panel/Content/Layout/Label_Message";

  public static void Postfix(MessageBoxPCView __instance)
  {
    if (!Main.Enabled)
      return;
    ((MessageBoxBaseView) __instance).m_MessageText.HookupTextToSpeech();
    if (!((UIBehaviour) __instance.m_InputField).IsActive())
      return;
    Hooks.HookUpTextToSpeechOnTransformWithPath("/MainMenuPCView(Clone)/UICanvas/CharGenContextPCView/CharGenPCView/Content/PhaseDetailedViews/CharGenShipPhaseDetailedPCView/CharGenChangeNameMessageBoxPCView/CommonModalWindow/Panel/Content/Layout/Label_Message");
  }
}
