// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.ShipNameAndPortraitPCView_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker;
using Kingmaker.Code.UI.MVVM.View.ServiceWindows.CharacterInfo.Sections.NameAndPortrait;
using Kingmaker.GameModes;
using SpeechMod.Unity.Extensions;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch(typeof (ShipNameAndPortraitPCView), "BindViewImplementation")]
public static class ShipNameAndPortraitPCView_Patch
{
  private const string SPACE_INFORMATION_LABEL_PATH = "/SpacePCView(Clone)/SpaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/InventoryLeftCanvas/Background/ShipPart/InformationLabel";
  private const string SPACE_DESCRIPTION_PATH = "/SpacePCView(Clone)/SpaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/InventoryLeftCanvas/Background/ShipPart/StarShipDescription";
  private const string SURFACE_INFORMATION_LABEL_PATH = "/SurfacePCView(Clone)/SurfaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/InventoryLeftCanvas/Background/ShipPart/InformationLabel";
  private const string SURFACE_DESCRIPTION_PATH = "/SurfacePCView(Clone)/SurfaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/InventoryLeftCanvas/Background/ShipPart/StarShipDescription";

  public static void Postfix()
  {
    if (!Main.Enabled)
      return;
    if (Game.Instance.IsModeActive(GameModeType.StarSystem))
    {
      Hooks.HookUpTextToSpeechOnTransformWithPath("/SpacePCView(Clone)/SpaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/InventoryLeftCanvas/Background/ShipPart/InformationLabel");
      Hooks.HookUpTextToSpeechOnTransformWithPath("/SpacePCView(Clone)/SpaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/InventoryLeftCanvas/Background/ShipPart/StarShipDescription");
    }
    else
    {
      Hooks.HookUpTextToSpeechOnTransformWithPath("/SurfacePCView(Clone)/SurfaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/InventoryLeftCanvas/Background/ShipPart/InformationLabel");
      Hooks.HookUpTextToSpeechOnTransformWithPath("/SurfacePCView(Clone)/SurfaceStaticPartPCView/StaticCanvas/ServiceWindowsPCView/InventoryLeftCanvas/Background/ShipPart/StarShipDescription");
    }
  }
}
