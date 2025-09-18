// Decompiled with JetBrains decompiler
// Type: SpeechMod.Localization.ModLocalizationManager
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using Kingmaker.Localization;
using Kingmaker.Localization.Enums;
using Kingmaker.Localization.Shared;
using Newtonsoft.Json;
using SpeechMod.Configuration;
using System;
using System.Collections.Generic;
using System.IO;

#nullable disable
namespace SpeechMod.Localization;

internal class ModLocalizationManager
{
  private static ModLocalizationPack _enPack;

  public static void Init()
  {
    ModLocalizationManager._enPack = ModLocalizationManager.LoadPack((Locale) 0);
    ModLocalizationManager.ApplyLocalization(LocalizationManager.Instance.CurrentLocale);
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    ((ILocalizationProvider) LocalizationManager.Instance).LocaleChanged += ModLocalizationManager.\u003C\u003EO.\u003C0\u003E__ApplyLocalization ?? (ModLocalizationManager.\u003C\u003EO.\u003C0\u003E__ApplyLocalization = new Action<Locale>(ModLocalizationManager.ApplyLocalization));
  }

  public static void ApplyLocalization(Locale currentLocale)
  {
    LocalizationPack currentPack = LocalizationManager.Instance.CurrentPack;
    if (currentPack == null)
      return;
    foreach (KeyValuePair<string, ModLocalizationEntry> keyValuePair in ModLocalizationManager._enPack.Strings)
      currentPack.PutString(keyValuePair.Key, keyValuePair.Value.Text);
    if (currentLocale == null)
      return;
    foreach (KeyValuePair<string, ModLocalizationEntry> keyValuePair in ModLocalizationManager.LoadPack(currentLocale).Strings)
      currentPack.PutString(keyValuePair.Key, keyValuePair.Value.Text);
  }

  private static ModLocalizationPack LoadPack(Locale locale)
  {
    string path = Path.Combine(Path.Combine(ModConfigurationManager.Instance?.ModEntry?.Path, "Localization"), locale.ToString() + ".json");
    if (File.Exists(path))
    {
      try
      {
        using (StreamReader streamReader = File.OpenText(path))
        {
          using (JsonReader jsonReader = (JsonReader) new JsonTextReader((TextReader) streamReader))
            return new JsonSerializer().Deserialize<ModLocalizationPack>(jsonReader);
        }
      }
      catch (Exception ex)
      {
        ModConfigurationManager.Instance?.ModEntry?.Logger?.Error($"Failed to read or parse {locale} mod localization pack: {ex.Message}");
      }
    }
    else
      ModConfigurationManager.Instance?.ModEntry?.Logger?.Log($"Missing localization pack for {locale}");
    return new ModLocalizationPack()
    {
      Strings = new Dictionary<string, ModLocalizationEntry>()
    };
  }

  public static LocalizedString CreateString(string key, string value)
  {
    if (ModLocalizationManager._enPack.Strings.ContainsKey(key))
      return new LocalizedString()
      {
        m_ShouldProcess = new bool?(false),
        m_Key = key
      };
    ModConfigurationManager.Instance?.ModEntry?.Logger?.Log("Missing localization string " + key);
    return new LocalizedString()
    {
      m_ShouldProcess = new bool?(false),
      m_Key = key
    };
  }
}
