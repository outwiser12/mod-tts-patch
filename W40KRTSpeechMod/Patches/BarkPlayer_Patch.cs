// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.BarkPlayer_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker.Code.UI.MVVM.VM.Bark;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.EntitySystem.Entities.Base;
using System;
using UnityEngine;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch]
public class BarkPlayer_Patch
{
  [HarmonyPatch(typeof (BarkPlayer), "Bark", new Type[] {typeof (Entity), typeof (string), typeof (float), typeof (string), typeof (BaseUnitEntity), typeof (bool), typeof (string), typeof (Color)})]
  [HarmonyPostfix]
  public static void Bark(
    Entity entity,
    string text,
    float duration = -1f,
    string voiceOver = null,
    BaseUnitEntity interactUser = null,
    bool synced = true,
    string overrideName = null,
    Color overrideNameColor = default (Color))
  {
    if (!BarkExtensions.PlayBark())
      return;
    BarkExtensions.DoBark(entity, text, voiceOver);
  }

  [HarmonyPatch(typeof (BarkPlayer), "BarkExploration", new Type[] {typeof (Entity), typeof (string), typeof (float), typeof (string)})]
  [HarmonyPostfix]
  public static void BarkExploration_1(
    Entity entity,
    string text,
    float duration = -1f,
    string voiceOver = null)
  {
    if (!BarkExtensions.PlayBark())
      return;
    BarkExtensions.DoBark(entity, text, voiceOver);
  }

  [HarmonyPatch(typeof (BarkPlayer), "BarkExploration", new Type[] {typeof (Entity), typeof (string), typeof (string), typeof (float), typeof (string)})]
  [HarmonyPostfix]
  public static void BarkExploration_2(
    Entity entity,
    string text,
    string encyclopediaLink,
    float duration = -1f,
    string voiceOver = null)
  {
    if (!BarkExtensions.PlayBark())
      return;
    BarkExtensions.DoBark(entity, text, voiceOver);
  }
}
