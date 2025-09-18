// Decompiled with JetBrains decompiler
// Type: SpeechMod.Voice.PhoneticDictionary
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

#nullable disable
namespace SpeechMod.Voice;

public static class PhoneticDictionary
{
  private static Dictionary<string, string> s_PhoneticDictionary;

  private static string SpaceOutDate(string text)
  {
    string pattern = "([0-9]{2})\\/([0-9]{2})\\/([0-9]{4})";
    return Regex.Replace(text, pattern, "$1 / $2 / $3");
  }

  public static string PrepareText(this string text)
  {
    if (PhoneticDictionary.s_PhoneticDictionary == null || !PhoneticDictionary.s_PhoneticDictionary.Any<KeyValuePair<string, string>>())
      PhoneticDictionary.LoadDictionary();
    text = text.ToLower();
    text = text.Replace("\"", "");
    text = text.Replace("\r\n", ". ");
    text = text.Replace("\n", ". ");
    text = text.Replace("\r", ". ");
    text = text.Trim();
    text = PhoneticDictionary.SpaceOutDate(text);
    Dictionary<string, string> phoneticDictionary = PhoneticDictionary.s_PhoneticDictionary;
    return phoneticDictionary == null ? (string) null : phoneticDictionary.Aggregate<KeyValuePair<string, string>, string>(text, (Func<string, KeyValuePair<string, string>, string>) ((current, entry) => Regex.Replace(current, entry.Key, entry.Value)));
  }

  public static void LoadDictionary()
  {
    Main.Logger?.Log("Loading phonetic dictionary...");
    try
    {
      PhoneticDictionary.s_PhoneticDictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(Path.Combine(Constants.LOCAL_LOW_PATH, "Owlcat Games", "Warhammer 40000 Rogue Trader", "UnityModManager", "W40KSpeechMod", "PhoneticDictionary.json"), Encoding.UTF8));
    }
    catch (Exception ex)
    {
      Main.Logger?.LogException(ex);
      Main.Logger?.Warning("Loading backup dictionary!");
      PhoneticDictionary.LoadBackupDictionary();
    }
  }

  private static void LoadBackupDictionary()
  {
    PhoneticDictionary.s_PhoneticDictionary = new Dictionary<string, string>()
    {
      {
        "servitor",
        "servitur"
      }
    };
  }
}
