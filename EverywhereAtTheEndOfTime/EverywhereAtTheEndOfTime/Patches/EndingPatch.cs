using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using HarmonyLib;
using EverywhereAtTheEndOfTime.Components;

namespace EverywhereAtTheEndOfTime.Patches
{
    [HarmonyPatch(typeof(Elevator), "OpenForExitStateUpdate")]
    public static class FinalElevatorEndingPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(Elevator __instance, ElevatorManager ___manager)
        {
            if (__instance.ColliderGroup.HasPlayer)
            {
                if (___manager.ShouldFail(__instance))
                {
                    return true;
                }

                MainGameManager? mgm = Singleton<BaseGameManager>.Instance as MainGameManager;
                if (mgm != null && mgm.levelObject.finalLevel)
                {
                    MethodInfo breakMethod = AccessTools.Method(typeof(Elevator), "BreakElevator");
                    breakMethod.Invoke(__instance, null);

                    __instance.StartCoroutine(EndingSequence());

                    return false;
                }
            }
            return true;
        }

        private static IEnumerator EndingSequence()
        {
            AudioReverbZone reverb = Object.FindObjectOfType<AudioReverbZone>();
            if (reverb != null)
            {
                Object.Destroy(reverb.gameObject);
            }

            Singleton<MusicManager>.Instance.StopFile();

            GameObject canvasObj = new GameObject("StaticCanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999;

            GameObject imageObj = new GameObject("StaticImage");
            imageObj.transform.SetParent(canvasObj.transform, false);
            RawImage staticImage = imageObj.AddComponent<RawImage>();
            staticImage.color = new Color(1f, 1f, 1f, 0f);

            imageObj.AddComponent<Static>();

            RectTransform rect = staticImage.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;

            GameObject audioObj = new GameObject("StaticAudio");
            AudioSource staticSource = audioObj.AddComponent<AudioSource>();
            staticSource.clip = EatEoTPlugin.staticNoise;
            staticSource.loop = true;
            staticSource.volume = 0f;
            staticSource.ignoreListenerPause = true;
            staticSource.Play();

            float fadeTime = 2.5f;
            float timer = 0f;
            while (timer < fadeTime)
            {
                timer += Time.unscaledDeltaTime;
                float alpha = Mathf.Clamp01(timer / fadeTime);
                staticImage.color = new Color(1f, 1f, 1f, alpha);
                staticSource.volume = alpha;
                yield return null;
            }

            yield return new WaitForSecondsRealtime(5f);
            Singleton<CoreGameManager>.Instance.ReturnToMenu();
        }
    }
}
