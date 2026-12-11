using Fgo.Scripts.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Screens.Settings;
using STS2RitsuLib.Patching.Models;

namespace Fgo.Scripts.Patches;

public sealed class FgoInputSettingsReadyPatch : IPatchMethod
{
    public static string PatchId => "fgo.input_settings.ready";

    public static string Description => "Register the FGO Noble Deck hotkey in the vanilla input settings panel";

    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets()
    {
        return [PatchTarget.Method<NInputSettingsPanel>(nameof(NInputSettingsPanel._Ready))];
    }

    [HarmonyPrefix]
    public static void Prefix()
    {
        FgoNobleDeckHotkey.EnableRebinding();
    }
}

public sealed class FgoInputSettingsResetPatch : IPatchMethod
{
    public static string PatchId => "fgo.input_settings.reset";

    public static string Description => "Restore the FGO Noble Deck hotkey after vanilla input settings reset";

    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets()
    {
        return [PatchTarget.Method<NInputManager>(nameof(NInputManager.ResetToDefaults))];
    }

    [HarmonyPostfix]
    public static void Postfix(NInputManager __instance)
    {
        FgoNobleDeckHotkey.RestoreDefaults(__instance);
    }
}
