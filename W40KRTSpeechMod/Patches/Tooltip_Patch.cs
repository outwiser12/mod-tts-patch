// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.Tooltip_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Code.UI.MVVM.View.InfoWindow;
using Kingmaker.Code.UI.MVVM.View.Tooltip.Bricks;
using Kingmaker.Code.UI.MVVM.VM.InfoWindow;
using Owlcat.Runtime.UI.Controls.Button;
using Owlcat.Runtime.UI.Tooltips;
using SpeechMod.Unity.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch]
public static class Tooltip_Patch
{
  [HarmonyPatch(typeof (InfoBaseView<InfoBaseVM>), "SetPart")]
  [HarmonyPostfix]
  public static void SetPart(IEnumerable<TooltipBaseBrickVM> bricks, RectTransform container)
  {
    if (!Main.Enabled || Object.op_Equality((Object) container, (Object) null))
      return;
    Tooltip_Patch.HookBricksByContainer(container);
  }

  [HarmonyPatch(typeof (TooltipBrickIconStatValueView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void BrickIconStatValue(TooltipBrickIconStatValueView __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.m_AddValue.HookupTextToSpeech();
    __instance.m_IconText.HookupTextToSpeech();
    __instance.m_Label.HookupTextToSpeech();
    __instance.m_Value.HookupTextToSpeech();
  }

  private static void HookBricksByContainer(RectTransform container)
  {
    TextMeshProUGUI[] textMeshPros;
    if (container == null)
    {
      textMeshPros = (TextMeshProUGUI[]) null;
    }
    else
    {
      Transform transform = ((Component) container).transform;
      if (transform == null)
      {
        textMeshPros = (TextMeshProUGUI[]) null;
      }
      else
      {
        Transform parent = transform.parent;
        if (parent == null)
        {
          textMeshPros = (TextMeshProUGUI[]) null;
        }
        else
        {
          TextMeshProUGUI[] componentsInChildren = ((Component) parent).GetComponentsInChildren<TextMeshProUGUI>(true);
          textMeshPros = componentsInChildren != null ? ((IEnumerable<TextMeshProUGUI>) componentsInChildren).Where<TextMeshProUGUI>((Func<TextMeshProUGUI, bool>) (t => Tooltip_Patch.ApplyFilter(((TMP_Text) t)?.transform))).ToArray<TextMeshProUGUI>() : (TextMeshProUGUI[]) null;
        }
      }
    }
    textMeshPros.HookupTextToSpeech();
  }

  private static bool ApplyFilter(Transform transform)
  {
    return !Object.op_Equality((Object) transform, (Object) null) && !string.IsNullOrWhiteSpace(((Object) transform).name) && !transform.GetGameObjectPath().Contains("ComparativeTooltipPCView") && !((Object) transform).name.Trim().Equals("bracket", StringComparison.InvariantCultureIgnoreCase) && !((Object) transform).name.Trim().Equals("Acronim", StringComparison.InvariantCultureIgnoreCase) && !((Object) transform).name.Trim().Equals("decortext", StringComparison.InvariantCultureIgnoreCase) && !((Object) transform).name.Trim().Equals("Text (TMP) (1)", StringComparison.InvariantCultureIgnoreCase) && !((Object) transform).name.Trim().Equals("Text (TMP) (2)", StringComparison.InvariantCultureIgnoreCase) && !transform.GetGameObjectPath().Contains("/LeftBlock (1)/Empty/Text (TMP)") && !Object.op_Inequality((Object) ((Component) transform.parent)?.GetComponent<OwlcatButton>(), (Object) null);
  }
}
