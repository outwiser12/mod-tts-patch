// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.ShipPostsView_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.UI.MVVM.View.ShipCustomization.ShipPosts;
using SpeechMod.Unity.Extensions;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch(typeof (PostsBaseView), "BindViewImplementation")]
public class ShipPostsView_Patch
{
  public static void Postfix(PostsBaseView __instance)
  {
    if (!Main.Enabled)
      return;
    __instance.m_PostDescriptionSkill.HookupTextToSpeech();
    __instance.m_PostDescriptionSkillHeader.HookupTextToSpeech();
    __instance.m_PostDescription.HookupTextToSpeech();
    __instance.m_PostHeader.HookupTextToSpeech();
    __instance.m_PostHeaderName.HookupTextToSpeech();
    __instance.m_PostOfficerHeader.HookupTextToSpeech();
    __instance.m_PostOfficerHeaderName.HookupTextToSpeech();
    __instance.m_PostOfficerHeaderSkillName.HookupTextToSpeech();
    __instance.m_PostOfficerHeaderSkillValue.HookupTextToSpeech();
  }
}
