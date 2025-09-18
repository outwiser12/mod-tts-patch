// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.Encyclopedia_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Code.UI.MVVM.View.ServiceWindows.Encyclopedia.Base;
using Kingmaker.Code.UI.MVVM.View.ServiceWindows.Encyclopedia.Blocks;
using SpeechMod.Unity;
using SpeechMod.Unity.Extensions;
using UnityEngine;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch]
public static class Encyclopedia_Patch
{
  private const string PAGE_VIEW_ADDITION_BUTTON_NAME = "SpeechMod_AdditionButton_EncyclopediaPageBaseView";
  private const string PAGE_VIEW_GLOSSARY_BUTTON_NAME = "SpeechMod_GlossaryButton_EncyclopediaPageBaseView";
  private const string TEXT_VIEW_GLOSSARY_BUTTON_NAME = "SpeechMod_GlossaryButton_EncyclopediaPageBlockTextPCView";
  private const string BLOCK_VIEW_GLOSSARY_BUTTON_NAME = "SpeechMod_GlossaryButton_EncyclopediaPageBlockGlossaryEntryPCView";

  [HarmonyPatch(typeof (EncyclopediaPageBaseView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void AddTitleHook(EncyclopediaPageBaseView __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.m_Title.HookupTextToSpeech();
    __instance.m_PageAdditionText.TryAddButtonToTextMeshPro("SpeechMod_AdditionButton_EncyclopediaPageBaseView", new Vector2?(new Vector2(24f, -4f)), new Vector3?(new Vector3(0.8f, 0.8f, 1f)));
    EncyclopediaPageBlockGlossaryEntryPCView entryBlockPrefab = __instance.m_GlossaryEntryBlockPrefab;
    if (entryBlockPrefab == null)
      return;
    entryBlockPrefab.m_Description.TryAddButtonToTextMeshPro("SpeechMod_GlossaryButton_EncyclopediaPageBaseView", new Vector2?(new Vector2(0.0f, -4f)), new Vector3?(new Vector3(0.8f, 0.8f, 1f)));
  }

  [HarmonyPatch(typeof (EncyclopediaPageBlockTextPCView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void AddPageBlockTextHook(EncyclopediaPageBlockTextPCView __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.m_Text.TryAddButtonToTextMeshPro("SpeechMod_GlossaryButton_EncyclopediaPageBlockTextPCView", new Vector2?(new Vector2(-1f, -4f)), new Vector3?(new Vector3(0.8f, 0.8f, 1f)));
  }

  [HarmonyPatch(typeof (EncyclopediaPageBlockGlossaryEntryPCView), "BindViewImplementation")]
  [HarmonyPostfix]
  public static void AddPageBlockGlossaryHooks(
    EncyclopediaPageBlockGlossaryEntryPCView __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.m_Title.HookupTextToSpeech();
    __instance.m_Description.TryAddButtonToTextMeshPro("SpeechMod_GlossaryButton_EncyclopediaPageBlockGlossaryEntryPCView", new Vector2?(new Vector2(-2f, -4f)), new Vector3?(new Vector3(0.8f, 0.8f, 1f)));
  }
}
