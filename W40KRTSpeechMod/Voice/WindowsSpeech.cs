// Decompiled with JetBrains decompiler
// Type: SpeechMod.Voice.WindowsSpeech
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using Kingmaker;
using Kingmaker.Blueprints.Base;
using Kingmaker.Mechanics.Entities;
using SpeechMod.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

#nullable disable
namespace SpeechMod.Voice;

public class WindowsSpeech : ISpeech
{
  private static string SpeakBegin
  {
    get
    {
      return "<speak version=\"1.0\" xmlns=\"http://www.w3.org/2001/10/synthesis\" xmlns:mstts=\"http://www.w3.org/2001/mstts\">";
    }
  }

  private static string SpeakEnd => "</speak>";

  private static string NarratorVoice => $"<voice required=\"Name={Main.NarratorVoice}\">";

  private static string NarratorPitch => $"<pitch absmiddle=\"{Main.Settings?.NarratorPitch}\"/>";

  private static string NarratorRate => $"<rate absspeed=\"{Main.Settings?.NarratorRate}\"/>";

  private static string NarratorVolume => $"<volume level=\"{Main.Settings?.NarratorVolume}\"/>";

  private static string FemaleVoice => $"<voice required=\"Name={Main.FemaleVoice}\">";

  private static string FemaleVolume => $"<volume level=\"{Main.Settings?.FemaleVolume}\"/>";

  private static string FemalePitch => $"<pitch absmiddle=\"{Main.Settings?.FemalePitch}\"/>";

  private static string FemaleRate => $"<rate absspeed=\"{Main.Settings?.FemaleRate}\"/>";

  private static string MaleVoice => $"<voice required=\"Name={Main.MaleVoice}\">";

  private static string MaleVolume => $"<volume level=\"{Main.Settings?.MaleVolume}\"/>";

  private static string MalePitch => $"<pitch absmiddle=\"{Main.Settings?.MalePitch}\"/>";

  private static string MaleRate => $"<rate absspeed=\"{Main.Settings?.MaleRate}\"/>";

  public string CombinedNarratorVoiceStart
  {
    get
    {
      return WindowsSpeech.NarratorVoice + WindowsSpeech.NarratorPitch + WindowsSpeech.NarratorRate + WindowsSpeech.NarratorVolume;
    }
  }

  public string CombinedFemaleVoiceStart
  {
    get
    {
      return WindowsSpeech.FemaleVoice + WindowsSpeech.FemalePitch + WindowsSpeech.FemaleRate + WindowsSpeech.FemaleVolume;
    }
  }

  public string CombinedMaleVoiceStart
  {
    get
    {
      return WindowsSpeech.MaleVoice + WindowsSpeech.MalePitch + WindowsSpeech.MaleRate + WindowsSpeech.MaleVolume;
    }
  }

  public virtual string CombinedDialogVoiceStart
  {
    get
    {
      if (Game.Instance?.DialogController?.CurrentSpeaker == null)
        return this.CombinedNarratorVoiceStart;
      Gender gender = ((AbstractUnitEntity) Game.Instance.DialogController.CurrentSpeaker).Gender;
      return gender == null ? this.CombinedMaleVoiceStart : (gender != 1 ? this.CombinedNarratorVoiceStart : this.CombinedFemaleVoiceStart);
    }
  }

  public static int Length(string text)
  {
    if (string.IsNullOrWhiteSpace(text))
      return 0;
    return ((IEnumerable<string>) new string[3]
    {
      "—",
      "-",
      "\""
    }).Aggregate<string, string>(text, (Func<string, string, string>) ((current, t) => current.Replace(t, ""))).Length;
  }

  private string FormatGenderSpecificVoices(string text)
  {
    text = text.Replace("<i><color=#3c2d0a>", "</voice>" + this.CombinedNarratorVoiceStart);
    text = text.Replace("</color></i>", "</voice>" + this.CombinedDialogVoiceStart);
    text = !text.StartsWith("</voice>") ? this.CombinedDialogVoiceStart + text : text.Remove(0, 8);
    if (text.EndsWith(this.CombinedDialogVoiceStart))
      text = text.Remove(text.Length - this.CombinedDialogVoiceStart.Length, this.CombinedDialogVoiceStart.Length);
    if (!text.EndsWith("</voice>"))
      text += "</voice>";
    return text;
  }

  private void SpeakInternal(string text, float delay = 0.0f)
  {
    text = WindowsSpeech.SpeakBegin + text + WindowsSpeech.SpeakEnd;
    Settings settings = Main.Settings;
    if ((settings != null ? (settings.LogVoicedLines ? 1 : 0) : 0) != 0)
      Debug.Log((object) text);
    WindowsVoiceUnity.Speak(text, WindowsSpeech.Length(text), delay);
  }

  public bool IsSpeaking() => WindowsVoiceUnity.IsSpeaking;

  public void SpeakPreview(string text, VoiceType voiceType)
  {
    if (string.IsNullOrEmpty(text))
    {
      Main.Logger?.Warning("No text to speak!");
    }
    else
    {
      text = text.PrepareText();
      text = new Regex("<[^>]+>").Replace(text, "");
      string str;
      switch (voiceType)
      {
        case VoiceType.Narrator:
          str = $"{this.CombinedNarratorVoiceStart}{text}</voice>";
          break;
        case VoiceType.Female:
          str = $"{this.CombinedFemaleVoiceStart}{text}</voice>";
          break;
        case VoiceType.Male:
          str = $"{this.CombinedMaleVoiceStart}{text}</voice>";
          break;
        default:
          throw new ArgumentOutOfRangeException(nameof (voiceType), (object) voiceType, (string) null);
      }
      text = str;
      this.SpeakInternal(text);
    }
  }

  public string PrepareSpeechText(string text)
  {
    text = new Regex("<[^>]+>").Replace(text, "");
    text = text.PrepareText();
    text = $"{this.CombinedNarratorVoiceStart}{text}</voice>";
    return text;
  }

  public string PrepareDialogText(string text)
  {
    text = text.PrepareText();
    text = new Regex("<b><color[^>]+><link([^>]+)?>([^<>]*)</link></color></b>").Replace(text, "$2");
    text = this.FormatGenderSpecificVoices(text);
    return text;
  }

  public void SpeakDialog(string text, float delay = 0.0f)
  {
    if (string.IsNullOrEmpty(text))
      Main.Logger?.Warning("No text to speak!");
    else if (!Main.Settings.UseGenderSpecificVoices)
    {
      this.Speak(text, delay);
    }
    else
    {
      text = this.PrepareDialogText(text);
      this.SpeakInternal(text, delay);
    }
  }

  public void SpeakAs(string text, VoiceType voiceType, float delay = 0.0f)
  {
    if (string.IsNullOrEmpty(text))
      Main.Logger?.Warning("No text to speak!");
    else if (!Main.Settings.UseGenderSpecificVoices)
    {
      this.Speak(text, delay);
    }
    else
    {
      string str;
      switch (voiceType)
      {
        case VoiceType.Narrator:
          str = $"{this.CombinedNarratorVoiceStart}{text}</voice>";
          break;
        case VoiceType.Female:
          str = $"{this.CombinedFemaleVoiceStart}{text}</voice>";
          break;
        case VoiceType.Male:
          str = $"{this.CombinedMaleVoiceStart}{text}</voice>";
          break;
        default:
          throw new ArgumentOutOfRangeException(nameof (voiceType), (object) voiceType, (string) null);
      }
      text = str;
      this.SpeakInternal(text, delay);
    }
  }

  public void Speak(string text, float delay = 0.0f)
  {
    if (string.IsNullOrEmpty(text))
    {
      Main.Logger?.Warning("No text to speak!");
    }
    else
    {
      text = this.PrepareSpeechText(text);
      this.SpeakInternal(text, delay);
    }
  }

  public void Stop() => WindowsVoiceUnity.Stop();

  public string[] GetAvailableVoices() => WindowsVoiceUnity.GetAvailableVoices();

  public string GetStatusMessage() => WindowsVoiceUnity.GetStatusMessage();
}
