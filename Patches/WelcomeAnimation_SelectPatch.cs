using HarmonyLib;
using Il2CppAssets.Scripts.UI.Panels;

namespace IntroSkip.Patches
{
    [HarmonyPatch(typeof(WelcomeSelect), "Start")]
    static class WelcomeAnimation_SelectPatch
    {
        static void Postfix(WelcomeSelect __instance)
        {
            ModMain.welcomeSelect = __instance;
        }
    }
}