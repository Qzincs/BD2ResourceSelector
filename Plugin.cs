using System;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace BD2ResourceSelector
{
    [BepInPlugin(Plugin.Id, "BD2 Resource Selector", "1.0.0")]
    public sealed class Plugin : BaseUnityPlugin
    {
        private const string Id = "qzink.bd2.resourceselector";
        private static ManualLogSource log;
        private static VersionPolicy policy;
        private static bool reportedPolicy;
        private static Func<CensorshipManager> getManager;

        private void Awake()
        {
            var harmony = new Harmony(Id);
            try
            {
                log = Logger;
                var manager = typeof(CensorshipManager);
                policy = new VersionPolicy(manager);
                // Use the same singleton that SoundManager reads just before it caches the voice suffix.
                var getter = AccessTools.DeclaredMethod(manager.BaseType, "get_Instance", Type.EmptyTypes);
                getManager = (Func<CensorshipManager>)Delegate.CreateDelegate(typeof(Func<CensorshipManager>), getter);

                harmony.Patch(policy.LoadVersion, postfix: Patch(nameof(AfterLoadVersion)));
                harmony.Patch(AccessTools.DeclaredMethod(typeof(SoundManager), "LoadLocalizeSound", Type.EmptyTypes),
                    prefix: Patch(nameof(BeforeVoiceBanks)));
                harmony.Patch(AccessTools.DeclaredMethod(manager, "GetTitleCallVoicePostFix", new[] { typeof(string) }),
                    prefix: Patch(nameof(BeforeVoiceAddress)));
                harmony.Patch(AccessTools.DeclaredMethod(manager, "GetVisualNovelVoiceBankAddress"),
                    prefix: Patch(nameof(BeforeVoiceAddress)));
                Logger.LogInfo($"Resource and voice hooks ready (service = {ReadService()}).");
            }
            catch (Exception error)
            {
                harmony.UnpatchSelf();
                Logger.LogError($"Could not install the resource selector: {error}");
            }
        }

        // The callbacks belong to the game session, including scenes loaded after the plugin host is destroyed.
        private static HarmonyMethod Patch(string method) => new HarmonyMethod(typeof(Plugin), method);

        private static void AfterLoadVersion(CensorshipManager __instance)
        {
            ApplyPolicy(__instance);
        }

        private static void BeforeVoiceBanks()
        {
            var manager = getManager();
            if (manager != null)
                ApplyPolicy(manager);
        }

        private static void BeforeVoiceAddress(CensorshipManager __instance)
        {
            ApplyPolicy(__instance);
        }

        private static void ApplyPolicy(CensorshipManager manager)
        {
            policy.Apply(manager);
            if (!reportedPolicy)
            {
                reportedPolicy = true;
                log.LogInfo("Policy applied (art = V3, voice = Default).");
            }
        }

        [Serializable]
        private class LauncherSettings
        {
            public string service = "";
        }

        private static string ReadService()
        {
            try
            {
                string path = Path.Combine(Paths.GameRootPath, "launcher.settings");
                return JsonUtility.FromJson<LauncherSettings>(File.ReadAllText(path))?.service ?? "unknown";
            }
            catch (Exception)
            {
                return "unknown";
            }
        }
    }
}
