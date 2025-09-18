// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.DialogAnswerBaseView_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Code.UI.MVVM.View.Dialog.Dialog;
using Owlcat.Runtime.UI.Controls.Button;
using Owlcat.Runtime.UI.Controls.Selectable;
using SpeechMod.Unity;
using SpeechMod.Unity.Extensions;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch]
public class DialogAnswerBaseView_Patch
{
  private const string DIALOG_ANSWER_BUTTON_NAME = "SpeechMod_DialogAnswerButton";

  [HarmonyPatch(typeof (DialogAnswerBaseView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void AddHooks(DialogAnswerBaseView __instance)
  {
    if (!Main.Enabled)
      return;
    DialogAnswerBaseView_Patch.TryAddDialogButton(__instance.Text, __instance, new Vector2?(new Vector2(-20f, -2f)));
  }

  private static void TryAddDialogButton(
    TextMeshProUGUI textMeshPro,
    DialogAnswerBaseView instance,
    Vector2? anchoredPosition = null)
  {
    // ISSUE: object of a compiler-generated type is created
    // ISSUE: variable of a compiler-generated type
    DialogAnswerBaseView_Patch.\u003C\u003Ec__DisplayClass2_0 cDisplayClass20 = new DialogAnswerBaseView_Patch.\u003C\u003Ec__DisplayClass2_0();
    // ISSUE: reference to a compiler-generated field
    cDisplayClass20.textMeshPro = textMeshPro;
    // ISSUE: reference to a compiler-generated field
    Transform transform = ((TMP_Text) cDisplayClass20.textMeshPro)?.transform;
    GameObject gameObject = ((Component) transform?.Find("SpeechMod_DialogAnswerButton"))?.gameObject;
    if (!Main.Settings.ShowPlaybackOfDialogAnswers)
    {
      if (!Object.op_Inequality((Object) gameObject, (Object) null))
        return;
      Object.Destroy((Object) gameObject);
    }
    else
    {
      if (Object.op_Inequality((Object) gameObject, (Object) null))
        return;
      // ISSUE: method pointer
      GameObject playButton = ButtonFactory.TryCreatePlayButton(transform, new UnityAction((object) cDisplayClass20, __methodptr(\u003CTryAddDialogButton\u003Eb__0)));
      if (Object.op_Equality((Object) playButton, (Object) null) || Object.op_Equality((Object) playButton.transform, (Object) null))
        return;
      Settings settings = Main.Settings;
      if ((settings != null ? (settings.DialogAnswerColorOnHover ? 1 : 0) : 0) != 0)
        DialogAnswerBaseView_Patch.SetDialogAnswerColorHover(playButton, instance);
      ((Object) playButton).name = "SpeechMod_DialogAnswerButton";
      playButton.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
      playButton.RectAlignTopLeft(anchoredPosition);
      playButton.SetActive(true);
    }
  }

  private static void SetDialogAnswerColorHover(
    GameObject playButtonGameObject,
    DialogAnswerBaseView instance)
  {
    // ISSUE: object of a compiler-generated type is created
    // ISSUE: variable of a compiler-generated type
    DialogAnswerBaseView_Patch.\u003C\u003Ec__DisplayClass3_0 cDisplayClass30 = new DialogAnswerBaseView_Patch.\u003C\u003Ec__DisplayClass3_0();
    Transform transform = instance != null ? ((Component) instance).transform.TryFind("Focus") : (Transform) null;
    if (Object.op_Equality((Object) transform, (Object) null))
      return;
    // ISSUE: reference to a compiler-generated field
    cDisplayClass30.image0 = ((Component) transform.Find("Image"))?.GetComponent<Image>();
    // ISSUE: reference to a compiler-generated field
    cDisplayClass30.image1 = ((Component) transform.Find("Image (1)"))?.GetComponent<Image>();
    // ISSUE: reference to a compiler-generated field
    cDisplayClass30.image2 = ((Component) transform.Find("Image (2)"))?.GetComponent<Image>();
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    if (Object.op_Equality((Object) cDisplayClass30.image0, (Object) null) || Object.op_Equality((Object) cDisplayClass30.image1, (Object) null) || Object.op_Equality((Object) cDisplayClass30.image2, (Object) null))
      return;
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    cDisplayClass30.color0Off = ((Graphic) cDisplayClass30.image0).color;
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    cDisplayClass30.color1Off = ((Graphic) cDisplayClass30.image1).color;
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    cDisplayClass30.color2Off = ((Graphic) cDisplayClass30.image2).color;
    // ISSUE: reference to a compiler-generated field
    cDisplayClass30.button = playButtonGameObject.GetComponent<OwlcatMultiButton>();
    // ISSUE: reference to a compiler-generated field
    if (Object.op_Equality((Object) cDisplayClass30.button, (Object) null))
      return;
    // ISSUE: reference to a compiler-generated field
    ((UnityEventBase) ((OwlcatSelectable) cDisplayClass30.button).OnHover)?.RemoveAllListeners();
    // ISSUE: reference to a compiler-generated field
    // ISSUE: method pointer
    ((UnityEvent<bool>) ((OwlcatSelectable) cDisplayClass30.button).OnHover)?.AddListener(new UnityAction<bool>((object) cDisplayClass30, __methodptr(\u003CSetDialogAnswerColorHover\u003Eb__0)));
  }

  private static IEnumerator ResetColor(
    Image image0,
    Color color0,
    Image image1,
    Color color1,
    Image image2,
    Color color2)
  {
    yield return (object) new WaitForEndOfFrame();
    ((Graphic) image0).color = color0;
    ((Graphic) image1).color = color1;
    ((Graphic) image2).color = color2;
  }
}
