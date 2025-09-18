// Decompiled with JetBrains decompiler
// Type: SpeechMod.Unity.MenuGUI
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using SpeechMod.Voice;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace SpeechMod.Unity;

public static class MenuGUI
{
  private static string m_NarratorPreviewText = "Speech Mod for Warhammer 40K: Rogue Trader - Narrator voice speech test";
  private static string m_FemalePreviewText = "Speech Mod for Warhammer 40K: Rogue Trader - Female voice speech test";
  private static string m_MalePreviewText = "Speech Mod for Warhammer 40K: Rogue Trader - Male voice speech test";

  public static void OnGui()
  {
    MenuGUI.AddVoiceSelector("Narrator Voice - See nationality below", ref Main.Settings.NarratorVoice, ref MenuGUI.m_NarratorPreviewText, ref Main.Settings.NarratorRate, ref Main.Settings.NarratorVolume, ref Main.Settings.NarratorPitch, VoiceType.Narrator);
    GUILayout.BeginVertical("Playback voices", GUI.skin.box, Array.Empty<GUILayoutOption>());
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Label("Use gender specific voices", new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    Main.Settings.UseGenderSpecificVoices = GUILayout.Toggle(Main.Settings.UseGenderSpecificVoices, "Enabled", Array.Empty<GUILayoutOption>());
    GUILayout.EndHorizontal();
    GUILayout.EndVertical();
    if (Main.Settings.UseGenderSpecificVoices)
    {
      MenuGUI.AddVoiceSelector("Female Voice - See nationality below", ref Main.Settings.FemaleVoice, ref MenuGUI.m_FemalePreviewText, ref Main.Settings.FemaleRate, ref Main.Settings.FemaleVolume, ref Main.Settings.FemalePitch, VoiceType.Female);
      MenuGUI.AddVoiceSelector("Male Voice - See nationality below", ref Main.Settings.MaleVoice, ref MenuGUI.m_MalePreviewText, ref Main.Settings.MaleRate, ref Main.Settings.MaleVolume, ref Main.Settings.MalePitch, VoiceType.Male);
    }
    GUILayout.BeginVertical("", GUI.skin.box, Array.Empty<GUILayoutOption>());
    if (Main.Speech is WindowsSpeech)
    {
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      GUILayout.Label("Interrupt speech on play", new GUILayoutOption[1]
      {
        GUILayout.ExpandWidth(false)
      });
      GUILayout.Space(10f);
      Main.Settings.InterruptPlaybackOnPlay = GUILayout.Toggle(Main.Settings.InterruptPlaybackOnPlay, Main.Settings.InterruptPlaybackOnPlay ? "Interrupt and play" : "Add to queue", Array.Empty<GUILayoutOption>());
      GUILayout.EndHorizontal();
    }
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Label("Auto stop playback on loading", new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    GUILayout.Space(10f);
    Main.Settings.AutoStopPlaybackOnLoading = GUILayout.Toggle(Main.Settings.AutoStopPlaybackOnLoading, "Enabled", Array.Empty<GUILayoutOption>());
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Label("Auto play dialog", new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    GUILayout.Space(10f);
    Main.Settings.AutoPlay = GUILayout.Toggle(Main.Settings.AutoPlay, "Enabled", Array.Empty<GUILayoutOption>());
    GUILayout.EndHorizontal();
    GUI.enabled = Main.Settings.AutoPlay;
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Label("Auto play ignores voiced dialog lines", new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    GUILayout.Space(10f);
    Main.Settings.AutoPlayIgnoreVoice = GUILayout.Toggle(Main.Settings.AutoPlayIgnoreVoice, "Enabled", Array.Empty<GUILayoutOption>());
    GUILayout.EndHorizontal();
    GUI.enabled = true;
    GUILayout.EndVertical();
    GUILayout.BeginVertical("", GUI.skin.box, Array.Empty<GUILayoutOption>());
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Label("Show playback button of dialog answers", new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    GUILayout.Space(10f);
    Main.Settings.ShowPlaybackOfDialogAnswers = GUILayout.Toggle(Main.Settings.ShowPlaybackOfDialogAnswers, "Enabled", Array.Empty<GUILayoutOption>());
    GUILayout.EndHorizontal();
    if (Main.Settings.ShowPlaybackOfDialogAnswers)
    {
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      GUILayout.Label("Include dialog answer number in playback", new GUILayoutOption[1]
      {
        GUILayout.ExpandWidth(false)
      });
      GUILayout.Space(10f);
      Main.Settings.SayDialogAnswerNumber = GUILayout.Toggle(Main.Settings.SayDialogAnswerNumber, "Enabled", Array.Empty<GUILayoutOption>());
      GUILayout.EndHorizontal();
      GUILayout.EndVertical();
      MenuGUI.AddColorPicker("Color answer on hover", ref Main.Settings.DialogAnswerColorOnHover, "Hover color", ref Main.Settings.DialogAnswerHoverColorR, ref Main.Settings.DialogAnswerHoverColorG, ref Main.Settings.DialogAnswerHoverColorB);
    }
    else
      GUILayout.EndVertical();
    GUILayout.BeginVertical("", GUI.skin.box, Array.Empty<GUILayoutOption>());
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Label("Playback barks", new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    GUILayout.Space(10f);
    Main.Settings.PlaybackBarks = GUILayout.Toggle(Main.Settings.PlaybackBarks, "Enabled", Array.Empty<GUILayoutOption>());
    GUILayout.EndHorizontal();
    if (Main.Settings.PlaybackBarks)
    {
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      GUILayout.Label("Only playback barks if there's silence", new GUILayoutOption[1]
      {
        GUILayout.ExpandWidth(false)
      });
      GUILayout.Space(10f);
      Main.Settings.PlaybackBarkOnlyIfSilence = GUILayout.Toggle(Main.Settings.PlaybackBarkOnlyIfSilence, "Enabled", Array.Empty<GUILayoutOption>());
      GUILayout.EndHorizontal();
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      GUILayout.Label("Playback vicinity and cutscene triggered barks", new GUILayoutOption[1]
      {
        GUILayout.ExpandWidth(false)
      });
      GUILayout.Space(10f);
      Main.Settings.PlaybackBarksInVicinity = GUILayout.Toggle(Main.Settings.PlaybackBarksInVicinity, "Enabled", Array.Empty<GUILayoutOption>());
      GUILayout.EndHorizontal();
    }
    GUILayout.EndVertical();
    GUILayout.BeginVertical("", GUI.skin.box, Array.Empty<GUILayoutOption>());
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Label("Show notification on playback stop (set the keybind in the game menu under sound).", new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    GUILayout.Space(10f);
    Main.Settings.ShowNotificationOnPlaybackStop = GUILayout.Toggle(Main.Settings.ShowNotificationOnPlaybackStop, "Enabled", Array.Empty<GUILayoutOption>());
    GUILayout.EndHorizontal();
    GUILayout.EndVertical();
    MenuGUI.AddColorPicker("Color on text hover", ref Main.Settings.ColorOnHover, "Hover color", ref Main.Settings.HoverColorR, ref Main.Settings.HoverColorG, ref Main.Settings.HoverColorB, ref Main.Settings.HoverColorA);
    GUILayout.BeginVertical("", GUI.skin.box, Array.Empty<GUILayoutOption>());
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Label("Font style on text hover", new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    Main.Settings.FontStyleOnHover = GUILayout.Toggle(Main.Settings.FontStyleOnHover, "Enabled", Array.Empty<GUILayoutOption>());
    GUILayout.EndHorizontal();
    if (Main.Settings.FontStyleOnHover)
    {
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      for (int index = 0; index < Main.Settings.FontStyles.Length; ++index)
        Main.Settings.FontStyles[index] = (GUILayout.Toggle((Main.Settings.FontStyles[index] ? 1 : 0) != 0, Main.FontStyleNames[index], new GUILayoutOption[1]
        {
          GUILayout.ExpandWidth(true)
        }) ? 1 : 0) != 0;
      GUILayout.EndHorizontal();
    }
    GUILayout.EndVertical();
    GUILayout.BeginVertical("", GUI.skin.box, Array.Empty<GUILayoutOption>());
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Label("Phonetic dictionary", new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    GUILayout.Space(10f);
    if (GUILayout.Button("Reload", new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    }))
      PhoneticDictionary.LoadDictionary();
    GUILayout.EndHorizontal();
    GUILayout.EndVertical();
  }

  private static void AddVoiceSelector(
    string label,
    ref int voice,
    ref string previewString,
    ref int rate,
    ref int volume,
    ref int pitch,
    VoiceType type)
  {
    GUILayout.BeginVertical("", GUI.skin.box, Array.Empty<GUILayoutOption>());
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Label(label, new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    voice = GUILayout.SelectionGrid(voice, Main.VoicesDict.Select<KeyValuePair<string, string>, GUIContent>((Func<KeyValuePair<string, string>, GUIContent>) (v => new GUIContent(v.Key, v.Value))).ToArray<GUIContent>(), Main.Speech is WindowsSpeech ? 4 : 5, Array.Empty<GUILayoutOption>());
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Label("Nationality", new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    GUILayout.Space(10f);
    GUILayout.Label(Main.VoicesDict.ElementAt<KeyValuePair<string, string>>(voice).Value, new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Label("Speech rate", new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    GUILayout.Space(10f);
    int num;
    switch (Main.Speech)
    {
      case WindowsSpeech _:
        num = (int) GUILayout.HorizontalSlider((float) rate, -10f, 10f, new GUILayoutOption[1]
        {
          GUILayout.Width(300f)
        });
        break;
      case AppleSpeech _:
        num = (int) GUILayout.HorizontalSlider((float) rate, 150f, 300f, new GUILayoutOption[1]
        {
          GUILayout.Width(300f)
        });
        break;
      default:
        num = rate;
        break;
    }
    rate = num;
    GUILayout.Label($" {rate}", new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    GUILayout.EndHorizontal();
    if (Main.Speech is WindowsSpeech)
    {
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      GUILayout.Label("Speech volume", new GUILayoutOption[1]
      {
        GUILayout.ExpandWidth(false)
      });
      GUILayout.Space(10f);
      volume = (int) GUILayout.HorizontalSlider((float) volume, 0.0f, 100f, new GUILayoutOption[1]
      {
        GUILayout.Width(300f)
      });
      GUILayout.Label($" {volume}", new GUILayoutOption[1]
      {
        GUILayout.ExpandWidth(false)
      });
      GUILayout.EndHorizontal();
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      GUILayout.Label("Speech pitch", new GUILayoutOption[1]
      {
        GUILayout.ExpandWidth(false)
      });
      pitch = (int) GUILayout.HorizontalSlider((float) pitch, -10f, 10f, new GUILayoutOption[1]
      {
        GUILayout.Width(300f)
      });
      GUILayout.Label($" {pitch}", new GUILayoutOption[1]
      {
        GUILayout.ExpandWidth(false)
      });
      GUILayout.EndHorizontal();
    }
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Label("Preivew voice", new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    GUILayout.Space(10f);
    previewString = GUILayout.TextField(previewString, new GUILayoutOption[1]
    {
      GUILayout.Width(700f)
    });
    if (GUILayout.Button("Play", new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(true)
    }))
      Main.Speech.SpeakPreview(previewString, type);
    GUILayout.EndHorizontal();
    GUILayout.EndVertical();
  }

  private static void AddColorPicker(
    string enableLabel,
    ref bool enabledBool,
    string colorLabel,
    ref float r,
    ref float g,
    ref float b)
  {
    float a = 1f;
    MenuGUI.AddColorPicker(enableLabel, ref enabledBool, colorLabel, ref r, ref g, ref b, ref a, false);
  }

  private static void AddColorPicker(
    string enableLabel,
    ref bool enabledBool,
    string colorLabel,
    ref float r,
    ref float g,
    ref float b,
    ref float a,
    bool useAlpha = true)
  {
    GUILayout.BeginVertical("", GUI.skin.box, Array.Empty<GUILayoutOption>());
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Label(enableLabel, new GUILayoutOption[1]
    {
      GUILayout.ExpandWidth(false)
    });
    enabledBool = GUILayout.Toggle(enabledBool, "Enabled", Array.Empty<GUILayoutOption>());
    GUILayout.EndHorizontal();
    if (enabledBool)
    {
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      GUILayout.Label(colorLabel, new GUILayoutOption[1]
      {
        GUILayout.ExpandWidth(false)
      });
      GUILayout.Space(10f);
      GUILayout.Label("R ", new GUILayoutOption[1]
      {
        GUILayout.ExpandWidth(false)
      });
      r = GUILayout.HorizontalSlider(r, 0.0f, 1f, Array.Empty<GUILayoutOption>());
      GUILayout.Space(10f);
      GUILayout.Label("G", new GUILayoutOption[1]
      {
        GUILayout.ExpandWidth(false)
      });
      g = GUILayout.HorizontalSlider(g, 0.0f, 1f, Array.Empty<GUILayoutOption>());
      GUILayout.Space(10f);
      GUILayout.Label("B", new GUILayoutOption[1]
      {
        GUILayout.ExpandWidth(false)
      });
      b = GUILayout.HorizontalSlider(b, 0.0f, 1f, Array.Empty<GUILayoutOption>());
      GUILayout.Space(10f);
      if (useAlpha)
      {
        GUILayout.Label("A", new GUILayoutOption[1]
        {
          GUILayout.ExpandWidth(false)
        });
        a = GUILayout.HorizontalSlider(a, 0.0f, 1f, Array.Empty<GUILayoutOption>());
        GUILayout.Space(10f);
      }
      else
        a = 1f;
      GUILayout.Box((Texture) MenuGUI.GetColorPreview(ref r, ref g, ref b, ref a), new GUILayoutOption[1]
      {
        GUILayout.Width(20f)
      });
      GUILayout.EndHorizontal();
    }
    GUILayout.EndVertical();
  }

  private static Texture2D GetColorPreview(ref float r, ref float g, ref float b, ref float a)
  {
    Texture2D colorPreview = new Texture2D(20, 20);
    for (int index1 = 0; index1 < ((Texture) colorPreview).height; ++index1)
    {
      for (int index2 = 0; index2 < ((Texture) colorPreview).width; ++index2)
        colorPreview.SetPixel(index2, index1, new Color(r, g, b, a));
    }
    colorPreview.Apply();
    return colorPreview;
  }
}
