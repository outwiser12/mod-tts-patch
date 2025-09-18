// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.CharGenCareerPhaseDetailedPCView_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.UI.MVVM.View.CharGen.PC.Phases.Career;
using SpeechMod.Unity.Extensions;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch(typeof (CharGenCareerPhaseDetailedPCView), "BindViewImplementation")]
public class CharGenCareerPhaseDetailedPCView_Patch
{
  private const string CHARGEN_DESCRIPTION_PATH = "/MainMenuPCView(Clone)/UICanvas/CharGenContextPCView/CharGenPCView/Content/PhaseDetailedViews/CharGenCareerPhaseDetailedPCView/CharGenDescription/LevelupDescriptionView/Viewport";
  private const string CHARGEN_ABILITY_HEADER_PATH = "/MainMenuPCView(Clone)/UICanvas/CharGenContextPCView/CharGenPCView/Content/PhaseDetailedViews/CharGenCareerPhaseDetailedPCView/Device/Content/UnitProgressionPCView/CareerPathProgressionPCView/Content/RightContainer/CareerPathSelectionPartPCView/TooltipBrickTitleView/Title-H0/Title-H0";
  private const string CHARGEN_ABILITY_FEATURE_TEXT_PATH = "/MainMenuPCView(Clone)/UICanvas/CharGenContextPCView/CharGenPCView/Content/PhaseDetailedViews/CharGenCareerPhaseDetailedPCView/Device/Content/UnitProgressionPCView/CareerPathProgressionPCView/Content/RightContainer/CareerPathSelectionPartPCView/Content/ContentPanel/RankEntryFeatureSelectionPCView/FeaturesContainer/Viewport/NoFeaturesText";
  private const string CHARGEN_ABILITY_TEXT_PATH = "/MainMenuPCView(Clone)/UICanvas/CharGenContextPCView/CharGenPCView/Content/PhaseDetailedViews/CharGenCareerPhaseDetailedPCView/Device/Content/UnitProgressionPCView/CareerPathProgressionPCView/Content/RightContainer/CareerPathSelectionPartPCView/Content/ContentPanel/RankEntryFeatureDescriptionPCView/ChargenDescriptionView/Header/TooltipBrickFeatureHeaderView(Clone)/TextBlock/Title-H1";

  public static void Postfix()
  {
    if (!Main.Enabled)
      return;
    Transform transform = UIHelper.TryFind("/MainMenuPCView(Clone)/UICanvas/CharGenContextPCView/CharGenPCView/Content/PhaseDetailedViews/CharGenCareerPhaseDetailedPCView/CharGenDescription/LevelupDescriptionView/Viewport");
    if (transform != null)
    {
      Image component = ((Component) transform).GetComponent<Image>();
      if (component != null)
        ((Graphic) component).SetRaycastTarget(false);
    }
    Hooks.HookUpTextToSpeechOnTransformWithPath("/MainMenuPCView(Clone)/UICanvas/CharGenContextPCView/CharGenPCView/Content/PhaseDetailedViews/CharGenCareerPhaseDetailedPCView/Device/Content/UnitProgressionPCView/CareerPathProgressionPCView/Content/RightContainer/CareerPathSelectionPartPCView/TooltipBrickTitleView/Title-H0/Title-H0");
    Hooks.HookUpTextToSpeechOnTransformWithPath("/MainMenuPCView(Clone)/UICanvas/CharGenContextPCView/CharGenPCView/Content/PhaseDetailedViews/CharGenCareerPhaseDetailedPCView/Device/Content/UnitProgressionPCView/CareerPathProgressionPCView/Content/RightContainer/CareerPathSelectionPartPCView/Content/ContentPanel/RankEntryFeatureSelectionPCView/FeaturesContainer/Viewport/NoFeaturesText");
    Hooks.HookUpTextToSpeechOnTransformWithPath("/MainMenuPCView(Clone)/UICanvas/CharGenContextPCView/CharGenPCView/Content/PhaseDetailedViews/CharGenCareerPhaseDetailedPCView/Device/Content/UnitProgressionPCView/CareerPathProgressionPCView/Content/RightContainer/CareerPathSelectionPartPCView/Content/ContentPanel/RankEntryFeatureDescriptionPCView/ChargenDescriptionView/Header/TooltipBrickFeatureHeaderView(Clone)/TextBlock/Title-H1", true);
  }
}
