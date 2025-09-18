// Decompiled with JetBrains decompiler
// Type: SpeechMod.Constants
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using System;
using System.IO;

#nullable disable
namespace SpeechMod;

public static class Constants
{
  public const string WINDOWS_VOICE_DLL = "WindowsVoice";
  public const string WINDOWS_VOICE_NAME = "WindowsVoice";
  public const string APPLE_VOICE_NAME = "AppleVoice";
  public const string SETTINGS_PREFIX = "osmodium.speechmod";
  public const string NARRATOR_COLOR_CODE = "3c2d0a";
  public static readonly string LOCAL_LOW_PATH = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)) + "Low";
}
