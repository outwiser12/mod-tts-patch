// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.MainMenuPCView_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Code.UI.MVVM.View.MainMenu.PC;
using SpeechMod.Unity.Extensions;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch(typeof (MainMenuPCView), "BindViewImplementation")]
public class MainMenuPCView_Patch
{
  private const string MAIN_MENU_WELCOME_TEXT_PATH = "/MainMenuPCView(Clone)/UICanvas/WelcomeWindowPCView/Background/ScrollContainer/ServiceWindowStandardScrollView/Viewport/Content/text";

  public static void Postfix()
  {
    if (!Main.Enabled)
      return;
    Hooks.HookUpTextToSpeechOnTransformWithPath("/MainMenuPCView(Clone)/UICanvas/WelcomeWindowPCView/Background/ScrollContainer/ServiceWindowStandardScrollView/Viewport/Content/text");
  }
}
