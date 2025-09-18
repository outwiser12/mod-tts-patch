// Decompiled with JetBrains decompiler
// Type: SpeechMod.Voice.AppleSpeech
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using SpeechMod.Unity;
using System;
using System.Diagnostics;
using System.Text.RegularExpressions;

#nullable disable
namespace SpeechMod.Voice;

public class AppleSpeech : ISpeech
{
  public bool IsSpeaking() => false;

  public void SpeakPreview(string text, VoiceType type)
  {
    if (string.IsNullOrEmpty(text))
    {
      Main.Logger?.Warning("No text to speak!");
    }
    else
    {
      string str;
      switch (type)
      {
        case VoiceType.Narrator:
          str = $"-v {Main.Settings?.NarratorVoice} -r {Main.Settings?.NarratorRate} {text.Replace("\"", "")}";
          break;
        case VoiceType.Female:
          str = $"-v {Main.Settings?.FemaleVoice} -r {Main.Settings?.FemaleRate} {text.Replace("\"", "")}";
          break;
        case VoiceType.Male:
          str = $"-v {Main.Settings?.MaleVoice} -r {Main.Settings?.MaleRate} {text.Replace("\"", "")}";
          break;
        default:
          throw new ArgumentOutOfRangeException(nameof (type), (object) type, (string) null);
      }
      text = str;
      AppleVoiceUnity.Speak(text);
    }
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
      text = text.PrepareText();
      AppleVoiceUnity.SpeakDialog(text, delay);
    }
  }

  public void SpeakAs(string text, VoiceType type, float delay = 0.0f)
  {
    throw new NotImplementedException();
  }

  public void Speak(string text, float delay)
  {
    if (string.IsNullOrEmpty(text))
    {
      Main.Logger?.Warning("No text to speak!");
    }
    else
    {
      text = text.PrepareText();
      text = new Regex("<[^>]+>").Replace(text, "");
      text = $"-v {Main.NarratorVoice} -r {Main.Settings.NarratorRate} {text.Replace("\"", "")}";
      AppleVoiceUnity.Speak(text, delay);
    }
  }

  public void Stop() => AppleVoiceUnity.Stop();

  public string[] GetAvailableVoices()
  {
    string str = "say -v '?' | awk '{\\$3=\\\"\\\"; printf \\\"%s;\\\", \\$1\\\"#\\\"\\$2}' | rev | cut -c 2- | rev";
    Process process = new Process();
    process.StartInfo = new ProcessStartInfo()
    {
      FileName = "/bin/bash",
      Arguments = $"-c \"{str}\"",
      UseShellExecute = false,
      RedirectStandardOutput = true,
      RedirectStandardError = true,
      CreateNoWindow = true
    };
    process.Start();
    string end1 = process.StandardError.ReadToEnd();
    if (!string.IsNullOrWhiteSpace(end1))
      Main.Logger.Error(end1);
    string end2 = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    process.Dispose();
    if (string.IsNullOrWhiteSpace(end2))
      return (string[]) null;
    return end2.Split(new string[1]{ ";" }, StringSplitOptions.RemoveEmptyEntries);
  }

  public string GetStatusMessage() => "AppleSpeech ready!";
}
