using System.Reflection;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace EverywhereAtTheEndOfTime.Extensions;

public static class Extensions
{
    public static string FilterText(this string _text, bool localizeText)
    {
        string text = _text;
        if (localizeText)
        {
            text = Singleton<LocalizationManager>.Instance.GetLocalizedText(_text);
        }
        string text2 = "";
        bool flag = false;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            switch (c)
            {
                case '<':
                    flag = true;
                    break;
                case '>':
                    flag = false;
                    break;
            }
            text2 = ((flag || !char.IsLetterOrDigit(c)) ? (text2 + c) : (text2 + "?"));
        }
        return text2;
    }

    public static void FilterGameObjectText(this GameObject go)
    {
        if (go != null && go.TryGetComponent<TMP_Text>(out var tmp) && !string.IsNullOrEmpty(tmp.text))
        {
            tmp.text = tmp.text.FilterText(localizeText: false);
        }
    }

    public static object ReflectionGetVariable(this object me, string name)
    {
        return AccessTools.Field(me.GetType(), name).GetValue(me);
    }
}
