// Decompiled with JetBrains decompiler
// Type: SpeechMod.Unity.AppleVoiceUnity
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using Kingmaker;
using Kingmaker.Mechanics.Entities;
using SpeechMod.Unity.Extensions;
using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using UnityEngine;

#nullable disable
namespace SpeechMod.Unity;

public class AppleVoiceUnity : MonoBehaviour
{
  private static AppleVoiceUnity m_TheVoice;

  private static string GenderVoice
  {
    get
    {
      Game instance = Game.Instance;
      return (instance != null ? (((AbstractUnitEntity) instance.DialogController?.CurrentSpeaker)?.Gender.GetValueOrDefault() == 1 ? 1 : 0) : 0) == 0 ? Main.MaleVoice : Main.FemaleVoice;
    }
  }

  private static int GenderRate
  {
    get
    {
      Game instance = Game.Instance;
      return (instance != null ? (((AbstractUnitEntity) instance.DialogController?.CurrentSpeaker)?.Gender.GetValueOrDefault() == 1 ? 1 : 0) : 0) == 0 ? Main.Settings.MaleRate : Main.Settings.FemaleRate;
    }
  }

  private static bool IsVoiceInitialized()
  {
    if (Object.op_Inequality((Object) AppleVoiceUnity.m_TheVoice, (Object) null))
      return true;
    Main.Logger.Critical("No voice initialized!");
    return false;
  }

  private void Start()
  {
    if (Object.op_Inequality((Object) AppleVoiceUnity.m_TheVoice, (Object) null))
      Object.Destroy((Object) ((Component) this).gameObject);
    else
      AppleVoiceUnity.m_TheVoice = this;
  }

  public static void Speak(string text, float delay = 0.0f)
  {
    if (!AppleVoiceUnity.IsVoiceInitialized())
      return;
    if ((double) delay > 0.0)
    {
      AppleVoiceUnity.m_TheVoice.ExecuteLater(delay, (Action) (() => AppleVoiceUnity.Speak(text)));
    }
    else
    {
      AppleVoiceUnity.Stop();
      Process.Start("/usr/bin/say", text);
    }
  }

  public static void SpeakDialog(string text, float delay = 0.0f)
  {
    if (!AppleVoiceUnity.IsVoiceInitialized())
      return;
    if ((double) delay > 0.0)
    {
      AppleVoiceUnity.m_TheVoice.ExecuteLater(delay, (Action) (() => AppleVoiceUnity.SpeakDialog(text)));
    }
    else
    {
      string input = "";
      text = new Regex("<b><color[^>]+><link([^>]+)?>([^<>]*)</link></color></b>").Replace(text, "$2");
      text = text.Replace("\\n", "  ");
      text = text.Replace("\n", " ");
      text = text.Replace(";", "");
      while (text.IndexOf("<color=#3c2d0a>", StringComparison.InvariantCultureIgnoreCase) != -1)
      {
        int num1 = text.IndexOf("<color=#3c2d0a>", StringComparison.InvariantCultureIgnoreCase);
        if (num1 != 0)
        {
          string str = text.Substring(0, num1);
          text = text.Substring(num1);
          input = $"{input}say -v  {AppleVoiceUnity.GenderVoice} -r {AppleVoiceUnity.GenderRate} {str.Replace("\"", "")};";
        }
        else
        {
          int num2 = text.IndexOf("</color>", StringComparison.InvariantCultureIgnoreCase);
          string str = text.Substring(0, num2);
          text = text.Substring(num2);
          input = $"{input}say -v {Main.NarratorVoice} -r {Main.Settings.NarratorRate} {str.Replace("\"", "")};";
        }
      }
      text = text.Replace("\"", "");
      if (!string.IsNullOrWhiteSpace(text) && text != "</color>")
        input = $"{input}say -v {AppleVoiceUnity.GenderVoice} -r {AppleVoiceUnity.GenderRate} {text};";
      string str1 = new Regex("<[^>]+>").Replace(input, "");
      AppleVoiceUnity.KillAll();
      Process.Start("/bin/bash", $"-c \"{str1}\"");
    }
  }

  public static void Stop()
  {
    if (!AppleVoiceUnity.IsVoiceInitialized())
      return;
    AppleVoiceUnity.KillAll();
  }

  private static void KillAll()
  {
    Process.Start("/usr/bin/killall", "bash -kill");
    Process.Start("/usr/bin/killall", "say -kill");
  }
}
