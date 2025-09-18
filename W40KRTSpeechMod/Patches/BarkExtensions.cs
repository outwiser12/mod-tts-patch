// Decompiled with JetBrains decompiler
// Type: SpeechMod.Patches.BarkExtensions
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using Kingmaker;
using Kingmaker.Blueprints.Base;
using Kingmaker.EntitySystem.Entities.Base;
using Kingmaker.GameModes;
using Kingmaker.Mechanics.Entities;
using SpeechMod.Voice;
using System;

#nullable disable
namespace SpeechMod.Patches;

public static class BarkExtensions
{
  public static bool PlayBark()
  {
    if (!Main.Enabled || !Main.Settings.PlaybackBarks || Game.Instance == null || Game.Instance.IsModeActive(GameModeType.Dialog))
      return false;
    if (Main.Settings.PlaybackBarkOnlyIfSilence)
    {
      ISpeech speech = Main.Speech;
      if ((speech != null ? (speech.IsSpeaking() ? 1 : 0) : 0) != 0 || Game.Instance.DialogController?.CurrentCue != null)
        return false;
    }
    if (!Main.Settings.PlaybackBarksInVicinity)
    {
      string stackTrace = Environment.StackTrace;
      if (stackTrace.Contains("UnitsProximityController.TickOnUnit") || stackTrace.Contains("Cutscenes.Commands.CommandBark"))
        return false;
    }
    return true;
  }

  public static void DoBark(Entity entity, string text, string voiceOver)
  {
    if (!string.IsNullOrWhiteSpace(voiceOver))
      return;
    BarkExtensions.SpeakBark(text, entity);
  }

  public static void SpeakBark(string text, Entity entity)
  {
    switch (entity)
    {
      case LightweightUnitEntity lightweightUnitEntity:
        BarkExtensions.SpeakBark(text, new Gender?(((AbstractUnitEntity) lightweightUnitEntity).Gender));
        break;
      case AbstractUnitEntity abstractUnitEntity:
        BarkExtensions.SpeakBark(text, new Gender?(abstractUnitEntity.Gender));
        break;
      default:
        BarkExtensions.SpeakBark(text);
        break;
    }
  }

  public static void SpeakBark(string text, Gender? gender = null)
  {
    if (gender.HasValue)
    {
      Gender valueOrDefault = gender.GetValueOrDefault();
      if (valueOrDefault != null)
      {
        if (valueOrDefault == 1)
        {
          Main.Speech?.SpeakAs(text, VoiceType.Female);
          return;
        }
      }
      else
      {
        Main.Speech?.SpeakAs(text, VoiceType.Male);
        return;
      }
    }
    Main.Speech?.SpeakAs(text, VoiceType.Narrator);
  }
}
