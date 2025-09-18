// Decompiled with JetBrains decompiler
// Type: SpeechMod.Settings
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using UnityModManagerNet;

#nullable disable
namespace SpeechMod;

public class Settings : UnityModManager.ModSettings
{
  public bool LogVoicedLines;
  public int NarratorRate;
  public int NarratorVolume = 100;
  public int NarratorPitch;
  public int FemaleRate;
  public int FemaleVolume = 100;
  public int FemalePitch;
  public int MaleRate;
  public int MaleVolume = 100;
  public int MalePitch;
  public bool AutoPlay;
  public bool AutoPlayIgnoreVoice;
  public string[] AvailableVoices;
  public int NarratorVoice;
  public bool UseGenderSpecificVoices;
  public int FemaleVoice;
  public int MaleVoice;
  public bool ColorOnHover;
  public float HoverColorR;
  public float HoverColorG;
  public float HoverColorB;
  public float HoverColorA = 1f;
  public bool FontStyleOnHover = true;
  public bool[] FontStyles = new bool[11]
  {
    false,
    false,
    false,
    true,
    false,
    false,
    false,
    false,
    false,
    false,
    false
  };
  public bool InterruptPlaybackOnPlay = true;
  public bool PlaybackBarks = true;
  public bool PlaybackBarkOnlyIfSilence = true;
  public bool PlaybackBarksInVicinity;
  public bool ShowNotificationOnPlaybackStop = true;
  public bool ShowPlaybackOfDialogAnswers = true;
  public bool SayDialogAnswerNumber;
  public bool DialogAnswerColorOnHover = true;
  public float DialogAnswerHoverColorR = 0.15f;
  public float DialogAnswerHoverColorG = 0.75f;
  public float DialogAnswerHoverColorB = 0.75f;
  public bool AutoStopPlaybackOnLoading;

  public virtual void Save(UnityModManager.ModEntry modEntry)
  {
    UnityModManager.ModSettings.Save<Settings>(this, modEntry);
  }
}
