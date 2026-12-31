using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Timberborn.GameSceneLoading;
using Timberborn.InputSystem;
using Timberborn.ModManagerScene;
using UnityEngine;

namespace Aoernis.Boom
{
    public class ModStarter : IModStarter
    {
        internal static string ModPath { get; private set; }

        public void StartMod(IModEnvironment modEnvironment)
        {
            ModPath = modEnvironment.ModPath;
            var harmony = new Harmony("aoernis.boom");
            harmony.PatchAll(typeof(ModStarter).Assembly);
            Debug.Log("[Boom] Patched: " + string.Join(", ", harmony.GetPatchedMethods().Select(m => m.Name)));
        }
    }

    /// <summary>Every way into a settlement leads to BOOM instead.</summary>
    [HarmonyPatch]
    internal static class GameSceneLoaderPatch
    {
        // Stacking [HarmonyPatch(name)] attributes on one method only patches the last one.
        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(GameSceneLoader), nameof(GameSceneLoader.StartNewGame));
            yield return AccessTools.Method(typeof(GameSceneLoader), nameof(GameSceneLoader.StartSaveGame));
            yield return AccessTools.Method(typeof(GameSceneLoader), nameof(GameSceneLoader.StartNewGameInstantly));
            yield return AccessTools.Method(typeof(GameSceneLoader), nameof(GameSceneLoader.StartSaveGameInstantly));
        }

        private static bool Prefix(GameSceneLoader __instance)
        {
            BoomGame.Launch(__instance);
            return false;
        }
    }

    /// <summary>Keeps the menu underneath from reacting to Escape, Enter and the like.</summary>
    [HarmonyPatch(typeof(InputService), "CallInputProcessors")]
    internal static class InputServicePatch
    {
        private static bool Prefix() => !BoomGame.IsRunning;
    }
}
