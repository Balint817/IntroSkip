using HarmonyLib;
using Il2CppAssets.Scripts.PeroTools.Managers;
using Il2CppSystem.Resources;
using System.Reflection;
using UnityEngine;

namespace IntroSkip.Patches
{
    [HarmonyPatch(typeof(SceneManager), nameof(SceneManager.Init))]
    static class Patch_SceneManagerInit
    {
        static void Postfix(SceneManager __instance)
        {
            __instance.leastLoadingTime = 0;
        }
    }
}
