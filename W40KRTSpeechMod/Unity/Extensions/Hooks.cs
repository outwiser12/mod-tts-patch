// Decompiled with JetBrains decompiler
// Type: SpeechMod.Unity.Extensions.Hooks
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using Owlcat.Runtime.UniRx;
using System;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace SpeechMod.Unity.Extensions;

public static class Hooks
{
  private static Color m_HoverColor = Color.blue;

  public static void UpdateHoverColor()
  {
    Hooks.m_HoverColor = new Color(Main.Settings.HoverColorR, Main.Settings.HoverColorG, Main.Settings.HoverColorB, Main.Settings.HoverColorA);
  }

  public static void HookUpTextToSpeechOnTransformWithPath(string path, bool force = false)
  {
    Transform transform = UIHelper.TryFind(path);
    if (Object.op_Equality((Object) transform, (Object) null))
      Debug.LogWarning((object) $"GameObject on '{path}' was not found!");
    else
      transform.HookupTextToSpeechOnTransform(force);
  }

  public static void HookupTextToSpeechOnTransform(this Transform transform, bool force = false)
  {
    if (Object.op_Equality((Object) transform, (Object) null))
    {
      Debug.LogWarning((object) "Can't hook up text to speech on null transform!");
    }
    else
    {
      string gameObjectPath = transform.GetGameObjectPath();
      TextMeshProUGUI[] componentsInChildren = ((Component) transform).GetComponentsInChildren<TextMeshProUGUI>(true);
      if (componentsInChildren != null && componentsInChildren.Length == 0)
        Debug.LogWarning((object) $"No TextMeshProUGUI found in children on '{gameObjectPath}'!");
      else
        componentsInChildren.HookupTextToSpeech(force);
    }
  }

  public static void HookupTextToSpeech(this TextMeshProUGUI[] textMeshPros, bool force = false)
  {
    if (textMeshPros == null)
    {
      Debug.LogWarning((object) "No TextMeshProUGUIs to hook up!");
    }
    else
    {
      foreach (TextMeshProUGUI textMeshPro in textMeshPros)
        textMeshPro.HookupTextToSpeech(force);
    }
  }

  public static void HookupTextToSpeech(this TextMeshProUGUI textMeshPro, bool force = false)
  {
    if (Object.op_Equality((Object) textMeshPro, (Object) null))
    {
      Debug.LogWarning((object) "No TextMeshProUGUI!");
    }
    else
    {
      Transform textMeshProTransform = ((TMP_Text) textMeshPro).transform;
      if (Object.op_Equality((Object) textMeshProTransform, (Object) null))
      {
        Debug.LogWarning((object) "Transform on TextMeshProUGUI is null!");
      }
      else
      {
        if (!force && textMeshProTransform.IsParentClickable())
          return;
        TextMeshProValues defaultValues = ((Component) textMeshProTransform).GetComponent<TextMeshProValues>();
        if (!Object.op_Equality((Object) defaultValues, (Object) null))
          return;
        defaultValues = ((Component) textMeshProTransform).gameObject?.AddComponent<TextMeshProValues>();
        ((Graphic) textMeshPro).raycastTarget = true;
        ObservableExtensions.Subscribe<PointerEventData>(UniRxExtensionMethods.OnPointerEnterAsObservable((MonoBehaviour) textMeshPro), (Action<PointerEventData>) (_ =>
        {
          defaultValues = ((Component) textMeshProTransform).gameObject?.AddComponent<TextMeshProValues>();
          defaultValues.FontStyles = ((TMP_Text) textMeshPro).fontStyle;
          defaultValues.Color = ((Graphic) textMeshPro).color;
          defaultValues.ExtraPadding = ((TMP_Text) textMeshPro).extraPadding;
          if (Main.Settings.FontStyleOnHover)
          {
            for (int index = 0; index < Main.Settings.FontStyles.Length; ++index)
            {
              if (Main.Settings.FontStyles[index])
              {
                TextMeshProUGUI textMeshProUgui = textMeshPro;
                ((TMP_Text) textMeshProUgui).fontStyle = ((TMP_Text) textMeshProUgui).fontStyle ^ (FontStyles) Enum.Parse(typeof (FontStyles), Main.FontStyleNames[index], true);
              }
            }
            ((TMP_Text) textMeshPro).extraPadding = false;
          }
          if (!Main.Settings.ColorOnHover)
            return;
          ((Graphic) textMeshPro).color = Hooks.m_HoverColor;
        }));
        ObservableExtensions.Subscribe<PointerEventData>(UniRxExtensionMethods.OnPointerExitAsObservable((MonoBehaviour) textMeshPro), (Action<PointerEventData>) (_ =>
        {
          ((TMP_Text) textMeshPro).fontStyle = defaultValues.FontStyles;
          ((Graphic) textMeshPro).color = defaultValues.Color;
          ((TMP_Text) textMeshPro).extraPadding = defaultValues.ExtraPadding;
        }));
        ObservableExtensions.Subscribe<PointerEventData>(UniRxExtensionMethods.OnPointerClickAsObservable((MonoBehaviour) textMeshPro), (Action<PointerEventData>) (clickEvent =>
        {
          if (clickEvent == null || clickEvent.button != null)
            return;
          Main.Speech?.Speak(((TMP_Text) textMeshPro).text);
        }));
      }
    }
  }
}
