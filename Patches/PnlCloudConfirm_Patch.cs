using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using Il2Cpp;
using Il2CppAssets.Scripts.PeroTools.Managers;
using Il2CppAssets.Scripts.UI.PnlAccount;
using MelonLoader;

namespace IntroSkip.Patches
{
    [HarmonyPatch]
    static class PnlCloud_Patch
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(AccountCanvas), nameof(AccountCanvas.PnlCloud));
            //yield return AccessTools.Method(typeof(PopupPnlCloudAsk), nameof(PopupPnlCloudAsk.Open));
        }
        static void Prefix()
        {
            LemonAction del = ModMain.OnUpdatePrivate_Spam;
            if (MelonEvents.OnUpdate.CheckIfSubscribed(del.Method))
            {
                MelonEvents.OnUpdate.Unsubscribe(del);
            }
        }
    }
}
