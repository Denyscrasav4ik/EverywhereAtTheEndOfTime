using BepInEx;
using HarmonyLib;
using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;
using EverywhereAtTheEndOfTime.Extensions;

namespace EverywhereAtTheEndOfTime;

[BepInPlugin("denyscrasav4ik.thedumbfactory.eateot", "Everywhere at the End of Time", "1.0.1")]
[BepInDependency("mtm101.rulerp.bbplus.baldidevapi", BepInDependency.DependencyFlags.SoftDependency)]
public class EatEoTPlugin : BaseUnityPlugin
{
    private static EatEoTPlugin instance = default!;

    public static Shader greyscaleShader { get; private set; } = default!;
    public static LoopingSoundObject musicBoxSound { get; private set; } = default!;

    public static Sprite menuSprite { get; private set; } = default!;

    public static Texture2D[] posterTextures { get; private set; } = default!;
    public static Texture2D baldiSaysTexture { get; private set; } = default!;

    public static bool disableGreyscale = false;

    public static AudioClip staticNoise { get; private set; } = default!;

    private void Awake()
    {
        instance = this;

        string bundleFileName = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "assets-win.bundle" :
                                RuntimeInformation.IsOSPlatform(OSPlatform.OSX) ? "assets-mac.bundle" :
                                RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ? "assets-linux.bundle" :
                                throw new PlatformNotSupportedException("Unsupported Operating System platform.");

        using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("EverywhereAtTheEndOfTime.Resources." + bundleFileName)!;
        AssetBundle bundle = AssetBundle.LoadFromStream(stream);

        greyscaleShader = bundle.LoadAsset<Shader>("EatEoT_GreyscaleShader");
        musicBoxSound = bundle.LoadAsset<LoopingSoundObject>("EatEoT_MusicBox");

        menuSprite = bundle.LoadAsset<Sprite>("EatEoT_MainMenu");

        posterTextures = new Texture2D[]
        {
            bundle.LoadAsset<Texture2D>("EatEoT_pri_baldi_dementia"),
            bundle.LoadAsset<Texture2D>("EatEoT_pri_beans_dementia"),
            bundle.LoadAsset<Texture2D>("EatEoT_pri_bully_dementia"),
            bundle.LoadAsset<Texture2D>("EatEoT_pri_chalk_dementia"),
            bundle.LoadAsset<Texture2D>("EatEoT_pri_cloud_dementia"),
            bundle.LoadAsset<Texture2D>("EatEoT_pri_crafters_dementia"),
            bundle.LoadAsset<Texture2D>("EatEoT_pri_playtime_dementia"),
            bundle.LoadAsset<Texture2D>("EatEoT_pri_pomp_dementia"),
            bundle.LoadAsset<Texture2D>("EatEoT_pri_principal_dementia"),
            bundle.LoadAsset<Texture2D>("EatEoT_pri_prize_dementia"),
            bundle.LoadAsset<Texture2D>("EatEoT_pri_reflex_dementia"),
            bundle.LoadAsset<Texture2D>("EatEoT_pri_sweep_dementia"),
            bundle.LoadAsset<Texture2D>("EatEoT_pri_test_dementia"),
            bundle.LoadAsset<Texture2D>("EatEoT_pri_nocharacter_dementia"),
        };

        baldiSaysTexture = bundle.LoadAsset<Texture2D>("EatEoT_baldisays_dementia");

        staticNoise = bundle.LoadAsset<AudioClip>("EatEoT_Static");

        bundle.Unload(false);

        new Harmony("denyscrasav4ik.thedumbfactory.eateot").PatchAll();
    }

    public static void ApplyChanges()
    {
        ApplyItemChanges();
        ApplyPosterChanges();
        ApplySoundChanges();
        ApplyNPCChanges();
    }

    private static void ApplyItemChanges()
    {
        foreach (var item in Resources.FindObjectsOfTypeAll<ItemObject>())
        {
            if (!string.IsNullOrEmpty(item.nameKey)) item.nameKey = item.nameKey.FilterText(localizeText: true);
            if (!string.IsNullOrEmpty(item.descKey)) item.descKey = item.descKey.FilterText(localizeText: true);
        }
    }

    private static void ApplyPosterChanges()
    {
        foreach (PosterObject poster in Resources.FindObjectsOfTypeAll<PosterObject>())
        {
            if (poster != null)
            {
                if (poster.baseTexture != null && poster.baseTexture.name != null && poster.baseTexture.name.ToLower().Contains("baldispeaks"))
                {
                    poster.baseTexture = baldiSaysTexture;
                }

                if (poster.textData != null)
                {
                    foreach (PosterTextData text in poster.textData)
                    {
                        if (text != null && text.textKey != null)
                        {
                            text.textKey = text.textKey.FilterText(localizeText: true);
                        }
                    }
                }
            }
        }
    }

    private static void ApplySoundChanges()
    {
        foreach (SoundObject sound in Resources.FindObjectsOfTypeAll<SoundObject>())
        {
            sound.soundKey = sound.soundKey.FilterText(localizeText: true);
            SubtitleTimedKey[] additionalKeys = sound.additionalKeys;
            foreach (SubtitleTimedKey key in additionalKeys)
            {
                key.key = key.key.FilterText(localizeText: true);
            }
        }
    }

    private static void ApplyNPCChanges()
    {
        foreach (NPC npc in Resources.FindObjectsOfTypeAll<NPC>())
        {
            if (npc.Character == Character.Principal)
                npc.Poster!.baseTexture = posterTextures[8];
            else if (npc.Character == Character.Baldi)
                npc.Poster!.baseTexture = posterTextures[0];
            else if (npc.Character == Character.Beans)
                npc.Poster!.baseTexture = posterTextures[1];
            else if (npc.Character == Character.Bully)
                npc.Poster!.baseTexture = posterTextures[2];
            else if (npc.Character == Character.Chalkles)
                npc.Poster!.baseTexture = posterTextures[3];
            else if (npc.Character == Character.Cumulo)
                npc.Poster!.baseTexture = posterTextures[4];
            else if (npc.Character == Character.Crafters)
                npc.Poster!.baseTexture = posterTextures[5];
            else if (npc.Character == Character.Playtime)
                npc.Poster!.baseTexture = posterTextures[6];
            else if (npc.Character == Character.Pomp)
                npc.Poster!.baseTexture = posterTextures[7];
            else if (npc.Character == Character.Prize)
                npc.Poster!.baseTexture = posterTextures[9];
            else if (npc.Character == Character.DrReflex)
                npc.Poster!.baseTexture = posterTextures[10];
            else if (npc.Character == Character.Sweep)
                npc.Poster!.baseTexture = posterTextures[11];
            else if (npc.Character == Character.LookAt)
                npc.Poster!.baseTexture = posterTextures[12];
            else if (npc.Poster != null)
                npc.Poster.baseTexture = posterTextures[13];
        }
    }
}

[HarmonyPatch(typeof(NameManager), "Update")]
internal static class NameManagerPatch
{
    private static bool changesDone = false;

    private static bool isApiChecked = false;
    private static bool hasApi = false;
    private static FieldInfo cachedDoneLoadingField = default!;

    [HarmonyPrefix]
    private static bool Prefix()
    {
        if (changesDone) return true;

        if (!IsDevApiDoneLoading())
        {
            return true;
        }

        EatEoTPlugin.ApplyChanges();
        changesDone = true;

        return true;
    }

    private static bool IsDevApiDoneLoading()
    {
        if (!isApiChecked)
        {
            hasApi = BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("mtm101.rulerp.bbplus.baldidevapi");
            if (hasApi)
            {
                foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    Type t = assembly.GetType("MTM101BaldAPI.ModLoadingScreenManager");
                    if (t != null)
                    {
                        cachedDoneLoadingField = t.GetField("doneLoading", BindingFlags.Public | BindingFlags.Static);
                        break;
                    }
                }
            }
            isApiChecked = true;
        }
        if (!hasApi || cachedDoneLoadingField == null)
            return true;
        return (bool)cachedDoneLoadingField.GetValue(null);
    }
}
