// Decompiled with JetBrains decompiler
// Type: SpeechMod.Unity.Extensions.UIHelper
// Assembly: W40KRTSpeechMod, Version=0.9.8.0, Culture=neutral, PublicKeyToken=null
// MVID: CFB426FD-7CE7-4135-9C6D-B88F7F693445
// Assembly location: G:\Games\Warhammer.40000.Rogue.Trader.v1.4.1.229\game\Modding\W40KRTSpeechMod\W40KRTSpeechMod.dll

using System;
using System.Collections;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SpeechMod.Unity.Extensions;

public static class UIHelper
{
  public static Coroutine ExecuteLater(this MonoBehaviour behaviour, float delay, Action action)
  {
    return behaviour.StartCoroutine(UIHelper.InternalExecute(delay, action));
  }

  private static IEnumerator InternalExecute(float delay, Action action)
  {
    yield return (object) new WaitForSeconds(delay);
    Action action1 = action;
    if (action1 != null)
      action1();
  }

  public static bool IsParentClickable(this Transform transform)
  {
    return Object.op_Inequality((Object) transform.GetComponentInParents<ObservablePointerClickTrigger>(), (Object) null);
  }

  public static T GetComponentInParents<T>(this Transform transform) where T : Component
  {
    for (Transform parent = transform?.parent; Object.op_Inequality((Object) parent, (Object) null) && Object.op_Inequality((Object) parent, (Object) transform.root); parent = parent.parent)
    {
      T component = ((Component) parent).GetComponent<T>();
      if (Object.op_Inequality((Object) (object) component, (Object) null))
        return component;
    }
    return default (T);
  }

  public static void SetRaycastTarget(this Graphic graphic, bool enable)
  {
    if (Object.op_Equality((Object) graphic, (Object) null))
      return;
    graphic.raycastTarget = enable;
  }

  public static Transform TryFind(this Transform transform, string n)
  {
    if (!string.IsNullOrWhiteSpace(n))
    {
      if (!Object.op_Equality((Object) transform, (Object) null))
      {
        try
        {
          return transform.Find(n);
        }
        catch
        {
          Debug.Log((object) "TryFind found nothing!");
        }
        return (Transform) null;
      }
    }
    return (Transform) null;
  }

  public static Transform TryFind(string n)
  {
    if (string.IsNullOrWhiteSpace(n))
      return (Transform) null;
    try
    {
      return GameObject.Find(n)?.transform;
    }
    catch
    {
      Debug.Log((object) "TryFind found nothing!");
    }
    return (Transform) null;
  }

  public static string GetGameObjectPath(this Transform transform)
  {
    string gameObjectPath = ((Object) transform)?.name;
    while (Object.op_Inequality((Object) transform?.parent, (Object) null))
    {
      transform = transform.parent;
      gameObjectPath = $"{((Object) transform).name}/{gameObjectPath}";
    }
    return gameObjectPath;
  }
}
