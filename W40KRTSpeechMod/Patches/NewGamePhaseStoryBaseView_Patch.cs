// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.NewGamePhaseStoryBaseView_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Code.UI.MVVM.View.NewGame.Base;
using SpeechMod.Unity.Extensions;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch]
public class NewGamePhaseStoryBaseView_Patch
{
  private const string NEWGAME_STORY_FRAME_PATH = "/MainMenuPCView(Clone)/UICanvas/NewGamePCView/Device/Background (1)/Background/ContentGroup/NewGameTabGameModePCView/Screen_view/ItemView (1)/Description/ServiceWindowStandartScrollVew/Viewport/Content/Frame";

  [HarmonyPatch(typeof (NewGamePhaseStoryBaseView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void Postfix(NewGamePhaseStoryBaseView __instance)
  {
    if (!Main.Enabled)
      return;
    Transform transform = UIHelper.TryFind("/MainMenuPCView(Clone)/UICanvas/NewGamePCView/Device/Background (1)/Background/ContentGroup/NewGameTabGameModePCView/Screen_view/ItemView (1)/Description/ServiceWindowStandartScrollVew/Viewport/Content/Frame");
    if (transform != null)
    {
      Image component = ((Component) transform).GetComponent<Image>();
      if (component != null)
        ((Graphic) component).SetRaycastTarget(false);
    }
    __instance.m_StoryDescription.HookupTextToSpeech();
  }
}
