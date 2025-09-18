// Decompiled with JetBrains decompiler
// Type: SpeechMod.Voice.ISpeech
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

#nullable disable
namespace SpeechMod.Voice;

public interface ISpeech
{
  string GetStatusMessage();

  string[] GetAvailableVoices();

  bool IsSpeaking();

  void SpeakPreview(string text, VoiceType voiceType);

  void SpeakDialog(string text, float delay = 0.0f);

  void SpeakAs(string text, VoiceType type, float delay = 0.0f);

  void Speak(string text, float delay = 0.0f);

  void Stop();
}
