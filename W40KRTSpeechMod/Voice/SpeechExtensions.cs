// Decompiled with JetBrains decompiler
// Type: SpeechMod.Voice.SpeechExtensions
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using UnityEngine;

#nullable disable
namespace SpeechMod.Voice;

public static class SpeechExtensions
{
  public static void AddUiElements<T>(string name) where T : MonoBehaviour
  {
    GameObject gameObject1 = (GameObject) null;
    try
    {
      gameObject1 = ((Component) (object) Object.FindObjectOfType<T>())?.gameObject;
    }
    catch
    {
    }
    if (Object.op_Inequality((Object) gameObject1, (Object) null))
    {
      Debug.Log((object) (typeof (T).Name + " found, returning!"));
    }
    else
    {
      Debug.Log((object) $"Adding {typeof (T).Name} SpeechMod UI elements.");
      GameObject gameObject2 = new GameObject(name);
      gameObject2.AddComponent<T>();
      Object.DontDestroyOnLoad((Object) gameObject2);
    }
  }
}
