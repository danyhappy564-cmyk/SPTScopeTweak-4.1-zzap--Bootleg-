using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using SPTScopeTweaks.Helpers;
using SPTScopeTweaks.Patches;

namespace SPTScopeTweaks
{
    [BepInPlugin("com.pein.scopetweak", "Eye Relief Tweak", "2.0.0")]
    public class Plugin : BasePlugin
    {
        internal static ManualLogSource Logger;

        public static ConfigEntry<float> EyeReliefMultiplier { get; private set; }

        public override void Load()
        {
            Logger = Log;

            EyeReliefMultiplier = Config.Bind(
                "General",
                "Eye Relief Multiplier",
                1.4f,
                new ConfigDescription(
                    "Multiplies the eye relief size for all optics.",
                    new AcceptableValueRange<float>(0.1f, 5f)
                )
            );

            EyeReliefMultiplier.SettingChanged += (_, _) => ScopeHelper.UpdateAll();

            new OpticSightAwakePatch().Enable();
        }
    }
}
