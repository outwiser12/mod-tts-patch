// Decompiled with JetBrains decompiler
// Type: SpeechMod.Localization.ModLocalizationPack
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

#nullable enable
namespace SpeechMod.Localization;

public record ModLocalizationPack()
{
  [JsonProperty]
  public 
  #nullable disable
  Dictionary<string, ModLocalizationEntry> Strings;

  [CompilerGenerated]
  protected virtual bool PrintMembers(
  #nullable enable
  StringBuilder builder)
  {
    RuntimeHelpers.EnsureSufficientExecutionStack();
    builder.Append("Strings = ");
    builder.Append((object) this.Strings);
    return true;
  }

  [CompilerGenerated]
  public override int GetHashCode()
  {
    return EqualityComparer<Type>.Default.GetHashCode(this.EqualityContract) * -1521134295 + EqualityComparer<Dictionary<string, ModLocalizationEntry>>.Default.GetHashCode(this.Strings);
  }

  [CompilerGenerated]
  public virtual bool Equals(ModLocalizationPack? other)
  {
    if ((object) this == (object) other)
      return true;
    return (object) other != null && this.EqualityContract == other.EqualityContract && EqualityComparer<Dictionary<string, ModLocalizationEntry>>.Default.Equals(this.Strings, other.Strings);
  }

  [CompilerGenerated]
  protected ModLocalizationPack(ModLocalizationPack original) => this.Strings = original.Strings;
}
