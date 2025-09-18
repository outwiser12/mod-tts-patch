// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.TermsOfUsePCView_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Code.UI.MVVM.View.TermOfUse;
using SpeechMod.Unity.Extensions;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch(typeof (TermsOfUsePCView), "BindViewImplementation")]
public class TermsOfUsePCView_Patch
{
  private const string TERMS_OF_USE_TITLE_PATH = "/MainMenuPCView(Clone)/UICanvas/TermsOfUsePCView/Body/Device/ContentGroup/TabsGroup/Title";
  private const string TERMS_OF_USE_LICENCE_PATH = "/MainMenuPCView(Clone)/UICanvas/TermsOfUsePCView/Body/Device/ContentGroup/Screen_view/ItemView/MainContent/Scroll View/Viewport/Content/Licence";

  public static void Postfix()
  {
    if (!Main.Enabled)
      return;
    Hooks.HookUpTextToSpeechOnTransformWithPath("/MainMenuPCView(Clone)/UICanvas/TermsOfUsePCView/Body/Device/ContentGroup/TabsGroup/Title");
    Hooks.HookUpTextToSpeechOnTransformWithPath("/MainMenuPCView(Clone)/UICanvas/TermsOfUsePCView/Body/Device/ContentGroup/Screen_view/ItemView/MainContent/Scroll View/Viewport/Content/Licence");
  }
}
