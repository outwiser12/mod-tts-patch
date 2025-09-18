// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.TutorialWindowView_Patch_Small
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.UI.MVVM.View.Tutorial.PC;
using SpeechMod.Unity.Extensions;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch(typeof (TutorialHintWindowPCView), "SetContent")]
public class TutorialWindowView_Patch_Small
{
  private const string TUTORIAL_SMALL_TITLE_PATH = "/CommonPCView(Clone)/CommonCanvas/TutorialPCView/SmallWindowpPCView(Clone)/Window/Content/Header/Title";
  private const string TUTORIAL_SMALL_TEXT_PATH = "/CommonPCView(Clone)/CommonCanvas/TutorialPCView/SmallWindowPCView(Clone)/Window/Content/Body/ScrollView/Viewport/Content/TutorialText";

  public static void Postfix()
  {
    if (!Main.Enabled)
      return;
    Hooks.HookUpTextToSpeechOnTransformWithPath("/CommonPCView(Clone)/CommonCanvas/TutorialPCView/SmallWindowpPCView(Clone)/Window/Content/Header/Title");
    Hooks.HookUpTextToSpeechOnTransformWithPath("/CommonPCView(Clone)/CommonCanvas/TutorialPCView/SmallWindowPCView(Clone)/Window/Content/Body/ScrollView/Viewport/Content/TutorialText");
  }
}
