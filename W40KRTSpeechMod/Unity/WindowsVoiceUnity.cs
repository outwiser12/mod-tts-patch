// Decompiled with JetBrains decompiler
// Type: SpeechMod.Unity.WindowsVoiceUnity
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using SpeechMod.Unity.Extensions;
using System;
using System.Runtime.InteropServices;
using UnityEngine;

#nullable disable
namespace SpeechMod.Unity;

public class WindowsVoiceUnity : MonoBehaviour
{
  private static WindowsVoiceUnity m_TheVoice;
  private static int m_CurrentWordCount;

  [DllImport("WindowsVoice")]
  private static extern void initSpeech(int rate, int volume);

  [DllImport("WindowsVoice")]
  private static extern void destroySpeech();

  [DllImport("WindowsVoice")]
  private static extern void addToSpeechQueue(string s);

  [DllImport("WindowsVoice")]
  private static extern void clearSpeechQueue();

  [DllImport("WindowsVoice")]
  [return: MarshalAs(UnmanagedType.BStr)]
  private static extern string getStatusMessage();

  [DllImport("WindowsVoice")]
  [return: MarshalAs(UnmanagedType.BStr)]
  private static extern string getVoicesAvailable();

  [DllImport("WindowsVoice")]
  private static extern int getWordLength();

  [DllImport("WindowsVoice")]
  private static extern int getWordPosition();

  [DllImport("WindowsVoice")]
  private static extern WindowsVoiceUnity.WindowsVoiceStatus getSpeechState();

  public static bool IsSpeaking
  {
    get => WindowsVoiceUnity.getSpeechState() == WindowsVoiceUnity.WindowsVoiceStatus.Speaking;
  }

  public static WindowsVoiceUnity.WindowsVoiceStatus VoiceStatus
  {
    get => WindowsVoiceUnity.getSpeechState();
  }

  private static void Init() => WindowsVoiceUnity.initSpeech(1, 100);

  private static bool IsVoiceInitialized()
  {
    if (Object.op_Inequality((Object) WindowsVoiceUnity.m_TheVoice, (Object) null))
      return true;
    Main.Logger.Critical("No voice initialized!");
    return false;
  }

  private void Start()
  {
    WindowsVoiceUnity.m_CurrentWordCount = 0;
    if (Object.op_Inequality((Object) WindowsVoiceUnity.m_TheVoice, (Object) null))
    {
      Object.Destroy((Object) ((Component) this).gameObject);
    }
    else
    {
      WindowsVoiceUnity.m_TheVoice = this;
      WindowsVoiceUnity.Init();
    }
  }

  public static string[] GetAvailableVoices()
  {
    string voicesAvailable = WindowsVoiceUnity.getVoicesAvailable();
    if (string.IsNullOrWhiteSpace(voicesAvailable))
      return Array.Empty<string>();
    return voicesAvailable.Split(new char[1]{ '\n' }, StringSplitOptions.RemoveEmptyEntries);
  }

  public static void Speak(string text, int length, float delay = 0.0f)
  {
    if (!WindowsVoiceUnity.IsVoiceInitialized())
      return;
    if (Main.Settings.InterruptPlaybackOnPlay && WindowsVoiceUnity.IsSpeaking)
      WindowsVoiceUnity.Stop();
    WindowsVoiceUnity.m_CurrentWordCount = length;
    if ((double) delay <= 0.0)
      WindowsVoiceUnity.addToSpeechQueue(text);
    else
      WindowsVoiceUnity.m_TheVoice.ExecuteLater(delay, (Action) (() => WindowsVoiceUnity.Speak(text, length)));
  }

  public static string GetStatusMessage() => WindowsVoiceUnity.getStatusMessage();

  public static int WordPosition => WindowsVoiceUnity.getWordPosition();

  public static int WordCount => WindowsVoiceUnity.m_CurrentWordCount;

  public static int WordLength => WindowsVoiceUnity.getWordLength();

  public static float GetNormalizedProgress()
  {
    return (float) (1.0 - (double) (WindowsVoiceUnity.m_CurrentWordCount - WindowsVoiceUnity.getWordPosition()) / (double) WindowsVoiceUnity.m_CurrentWordCount);
  }

  public static void Stop()
  {
    if (!WindowsVoiceUnity.IsVoiceInitialized() || !WindowsVoiceUnity.IsSpeaking)
      return;
    WindowsVoiceUnity.destroySpeech();
    WindowsVoiceUnity.Init();
  }

  public static void ClearQueue() => WindowsVoiceUnity.clearSpeechQueue();

  private void OnDestroy()
  {
    if (Object.op_Inequality((Object) WindowsVoiceUnity.m_TheVoice, (Object) this))
      return;
    Debug.Log((object) "Destroying speech");
    WindowsVoiceUnity.destroySpeech();
    Debug.Log((object) "Speech destroyed");
    WindowsVoiceUnity.m_TheVoice = (WindowsVoiceUnity) null;
  }

  public enum WindowsVoiceStatus
  {
    Uninitialized,
    Ready,
    Speaking,
    Terminated,
    Error,
  }
}
