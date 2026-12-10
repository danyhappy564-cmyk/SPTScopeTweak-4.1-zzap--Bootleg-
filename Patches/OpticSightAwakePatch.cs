using EFT.CameraControl;
using HarmonyLib;
using SPTScopeTweaks.Helpers;
using System.Reflection;

namespace SPTScopeTweaks.Patches
{
    public class OpticSightAwakePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(OpticSight), nameof(OpticSight.Awake));
        }

        [PatchPostfix]
        private static void PatchPostfix(OpticSight __instance)
        {
            ScopeHelper.Register(__instance);
        }
    }
}
