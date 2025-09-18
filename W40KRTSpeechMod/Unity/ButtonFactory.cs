// Decompiled with JetBrains decompiler
// Type: SpeechMod.Unity.ButtonFactory
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using Kingmaker.Blueprints;
using Kingmaker.Code.UI.MVVM.VM.Tooltip.Templates;
using Kingmaker.Code.UI.MVVM.VM.Tooltip.Utils;
using Owlcat.Runtime.UI.Controls.Button;
using Owlcat.Runtime.UI.Controls.Selectable;
using Owlcat.Runtime.UI.Tooltips;
using SpeechMod.Unity.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SpeechMod.Unity;

public static class ButtonFactory
{
  private const string ARROW_BUTTON_PATH = "/SurfacePCView(Clone)/SurfaceStaticPartPCView/StaticCanvas/SurfaceHUD/SurfaceActionBarPCView/MainContainer/ActionBarContainer/LeftSide/BackgroundContainer/Mask/Container/SurfaceActionBarPatyWeaponsView/CurrentSet/Layout/WeaponSlotsContainer/ConvertButton";
  private const string ARROW_BUTTON_PREFAB_NAME = "SpeechMod_ArrowButtonPrefab";
  private const string TEMP_ARROW_BUTTON_PATH = "SurfaceStaticPartPCView/StaticCanvas/SurfaceHUD/SurfaceActionBarPCView/MainContainer/ActionBarContainer/LeftSide/BackgroundContainer/Mask/Container/SurfaceActionBarPatyWeaponsView/CurrentSet/Layout/WeaponSlotsContainer/ConvertButton";
  private const string TEMP_ARROW_BUTTON_PREFAB_NAME = "SpeechMod_Temporary_ArrowButtonPrefab";

  private static GameObject ArrowButton
  {
    get
    {
      return ((Component) UIHelper.TryFind("/SurfacePCView(Clone)/SurfaceStaticPartPCView/StaticCanvas/SurfaceHUD/SurfaceActionBarPCView/MainContainer/ActionBarContainer/LeftSide/BackgroundContainer/Mask/Container/SurfaceActionBarPatyWeaponsView/CurrentSet/Layout/WeaponSlotsContainer/ConvertButton"))?.gameObject;
    }
  }

  private static GameObject CreatePlayButton(
    Transform parent,
    UnityAction action,
    string text,
    string toolTip)
  {
    GameObject buttonGameObject;
    if (Object.op_Inequality((Object) ButtonFactory.ArrowButton, (Object) null))
    {
      buttonGameObject = Object.Instantiate<GameObject>(ButtonFactory.ArrowButton, parent);
      ((Object) buttonGameObject).name = "SpeechMod_ArrowButtonPrefab";
    }
    else
    {
      GameObject resource = ResourcesLibrary.TryGetResource<GameObject>("6dda9b696601b7847996fe3926c42b50", false, false);
      buttonGameObject = Object.Instantiate<GameObject>(resource != null ? ((Component) resource.transform.TryFind("SurfaceStaticPartPCView/StaticCanvas/SurfaceHUD/SurfaceActionBarPCView/MainContainer/ActionBarContainer/LeftSide/BackgroundContainer/Mask/Container/SurfaceActionBarPatyWeaponsView/CurrentSet/Layout/WeaponSlotsContainer/ConvertButton"))?.gameObject : (GameObject) null, parent);
      ((Object) buttonGameObject).name = "SpeechMod_Temporary_ArrowButtonPrefab";
    }
    buttonGameObject.transform.localRotation = Quaternion.Euler(0.0f, 0.0f, 270f);
    ButtonFactory.SetupOwlcatMultiButton(buttonGameObject, action, text, toolTip);
    return buttonGameObject;
  }

  private static void SetupOwlcatMultiButton(
    GameObject buttonGameObject,
    UnityAction action,
    string text,
    string toolTip)
  {
    if (Object.op_Equality((Object) buttonGameObject, (Object) null))
      return;
    OwlcatMultiButton owlcatMultiButton = buttonGameObject.GetComponent<OwlcatMultiButton>();
    if (Object.op_Equality((Object) owlcatMultiButton, (Object) null))
      owlcatMultiButton = buttonGameObject.AddComponent<OwlcatMultiButton>();
    ((UnityEventBase) owlcatMultiButton.OnLeftClick).RemoveAllListeners();
    ((UnityEvent) owlcatMultiButton.OnLeftClick).AddListener(action);
    if (!string.IsNullOrWhiteSpace(text))
      TooltipHelper.SetTooltip((MonoBehaviour) owlcatMultiButton, (TooltipBaseTemplate) new TooltipTemplateSimple(text, toolTip), new TooltipConfig());
    ((OwlcatSelectable) owlcatMultiButton).SetInteractable(true);
  }

  public static GameObject TryCreatePlayButton(
    Transform parent,
    UnityAction action,
    string text = null,
    string tooltip = null)
  {
    return ButtonFactory.CreatePlayButton(parent, action, text, tooltip);
  }

  public static GameObject TryAddButtonToTextMeshPro(
    this TextMeshProUGUI textMeshPro,
    string buttonName,
    Vector2? anchoredPosition = null,
    Vector3? scale = null,
    TextMeshProUGUI[] textMeshProUguis = null)
  {
    // ISSUE: object of a compiler-generated type is created
    // ISSUE: variable of a compiler-generated type
    ButtonFactory.\u003C\u003Ec__DisplayClass9_0 cDisplayClass90 = new ButtonFactory.\u003C\u003Ec__DisplayClass9_0();
    // ISSUE: reference to a compiler-generated field
    cDisplayClass90.textMeshPro = textMeshPro;
    // ISSUE: reference to a compiler-generated field
    cDisplayClass90.textMeshProUguis = textMeshProUguis;
    // ISSUE: reference to a compiler-generated field
    Transform transform = ((TMP_Text) cDisplayClass90.textMeshPro)?.transform;
    if (Object.op_Inequality((Object) ((Component) transform.TryFind(buttonName))?.gameObject, (Object) null))
      return (GameObject) null;
    // ISSUE: method pointer
    GameObject playButton = ButtonFactory.TryCreatePlayButton(transform, new UnityAction((object) cDisplayClass90, __methodptr(\u003CTryAddButtonToTextMeshPro\u003Eb__0)));
    if (Object.op_Equality((Object) playButton, (Object) null) || Object.op_Equality((Object) playButton.transform, (Object) null))
      return (GameObject) null;
    ((Object) playButton).name = buttonName;
    playButton.RectAlignTopLeft(anchoredPosition);
    if (scale.HasValue)
      playButton.transform.localScale = scale.Value;
    playButton.SetActive(true);
    return playButton;
  }
}
