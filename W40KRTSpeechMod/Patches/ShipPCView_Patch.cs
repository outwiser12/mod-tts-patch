// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.ShipPCView_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Code.UI.MVVM.View.Slots;
using Kingmaker.Code.UI.MVVM.View.Space.PC;
using Kingmaker.Code.UI.MVVM.VM.ShipCustomization;
using Kingmaker.UI.MVVM.View.ShipCustomization;
using SpeechMod.Unity;
using SpeechMod.Unity.Extensions;
using TMPro;
using UnityEngine;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch]
public class ShipPCView_Patch
{
  [HarmonyPatch(typeof (ShipPCView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void AddHoks(ShipPCView __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.m_ShipName.HookupTextToSpeech();
    TextMeshProUGUI[] textMeshProUguis = new TextMeshProUGUI[4]
    {
      __instance.m_ExperienceText,
      __instance.m_Experience,
      __instance.m_LevelText,
      __instance.m_Level
    };
    __instance.m_ExperienceText.TryAddButtonToTextMeshPro("SpeechMod_ExpButton", new Vector2?(new Vector2(0.0f, 0.0f)), new Vector3?(new Vector3(0.8f, 0.8f, 1f)), textMeshProUguis);
  }

  [HarmonyPatch(typeof (ShipComponentSlotBaseView<ItemSlotBaseView>), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void AddLabelHooks(
    ShipComponentSlotBaseView<ItemSlotBaseView> __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.m_ShortDescription.HookupTextToSpeech();
    ((ItemSlotView<ShipComponentSlotVM>) __instance).m_Count.HookupTextToSpeech();
  }
}
