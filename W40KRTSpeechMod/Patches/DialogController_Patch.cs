// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.DialogController_Patch
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using HarmonyLib;
using Kingmaker;
using Kingmaker.Controllers.Dialog;
using Kingmaker.DialogSystem.Blueprints;
using Kingmaker.EntitySystem.Entities;
using System;

#nullable disable
namespace SpeechMod.Patches;

[HarmonyPatch(typeof (DialogController), "SelectAnswer", new Type[] {typeof (BlueprintAnswer), typeof (BaseUnitEntity)})]
public class DialogController_Patch
{
  public static void Prefix(BlueprintAnswer answer)
  {
    if (!Main.Enabled || !Main.Settings.AutoPlay || Game.Instance?.DialogController?.Dialog?.GetExitAnswer() == null || Game.Instance.DialogController.Dialog.GetExitAnswer().Equals((object) answer) || Game.Instance.DialogController.Dialog.Type != null)
      return;
    Main.Speech?.Stop();
  }
}
