// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.DialogPCView_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker;
using Kingmaker.Code.UI.MVVM.View.Dialog.Dialog;
using Kingmaker.Code.UI.MVVM.View.Dialog.SurfaceDialog;
using Kingmaker.GameModes;
using SpeechMod.Unity;
using SpeechMod.Unity.Extensions;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch]
public static class DialogPCView_Patch
{
  private const string SPEECHMOD_DIALOGBUTTON_NAME = "SpeechMod_DialogButton";
  private const string SURFACE_SCROLL_VIEW_PATH = "/SurfacePCView(Clone)/SurfaceStaticPartPCView/StaticCanvas/SurfaceDialogPCView(Clone)/LeftSide/CueAndHistoryPlace/ScrollView";
  private const string SPACE_SCROLL_VIEW_PATH = "/SpacePCView(Clone)/SpaceStaticPartPCView/StaticCanvas/SurfaceDialogPCView(Clone)/LeftSide/CueAndHistoryPlace/ScrollView";

  [HarmonyPatch(typeof (SurfaceDialogBaseView<DialogAnswerPCView>), "Initialize")]
  [HarmonyPostfix]
  public static void AddDialogButton()
  {
    if (!Main.Enabled)
      return;
    DialogPCView_Patch.AddDialogButtonByPath(Game.Instance.IsModeActive(GameModeType.StarSystem) ? "/SpacePCView(Clone)/SpaceStaticPartPCView/StaticCanvas/SurfaceDialogPCView(Clone)/LeftSide/CueAndHistoryPlace/ScrollView" : "/SurfacePCView(Clone)/SurfaceStaticPartPCView/StaticCanvas/SurfaceDialogPCView(Clone)/LeftSide/CueAndHistoryPlace/ScrollView");
  }

  private static void AddDialogButtonByPath(string path)
  {
    Transform transform = UIHelper.TryFind(path);
    if (Object.op_Equality((Object) transform, (Object) null))
      Debug.LogWarning((object) "Parent not found!");
    else if (Object.op_Inequality((Object) transform.TryFind("SpeechMod_DialogButton"), (Object) null))
    {
      Debug.LogWarning((object) "Button already exists!");
    }
    else
    {
      // ISSUE: reference to a compiler-generated field
      // ISSUE: reference to a compiler-generated field
      // ISSUE: reference to a compiler-generated field
      // ISSUE: method pointer
      GameObject playButton = ButtonFactory.TryCreatePlayButton(transform, DialogPCView_Patch.\u003C\u003Ec.\u003C\u003E9__4_0 ?? (DialogPCView_Patch.\u003C\u003Ec.\u003C\u003E9__4_0 = new UnityAction((object) DialogPCView_Patch.\u003C\u003Ec.\u003C\u003E9, __methodptr(\u003CAddDialogButtonByPath\u003Eb__4_0))));
      if (Object.op_Equality((Object) playButton, (Object) null))
        return;
      ((Object) playButton).name = "SpeechMod_DialogButton";
      playButton.RectAlignTopLeft(new Vector2?(new Vector2(40f, 10f)));
      playButton.SetActive(true);
    }
  }
}
