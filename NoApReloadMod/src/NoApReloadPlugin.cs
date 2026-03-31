using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace NoApReloadMod;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public class NoApReloadPlugin : BasePlugin
{
    public const string PluginGuid = "com.example.wasteland3.noapreload";
    public const string PluginName = "No AP Reload";
    public const string PluginVersion = "0.1.0";

    internal static ManualLogSource LogSource = null!;

    public override void Load()
    {
        LogSource = Log;
        var harmony = new Harmony(PluginGuid);
        harmony.PatchAll();
        LogSource.LogInfo("No AP Reload loaded. Harmony patches applied.");
    }
}

internal static class PatchUtils
{
    internal static MethodBase? FindFirstExisting(params (string typeName, string methodName)[] candidates)
    {
        foreach (var (typeName, methodName) in candidates)
        {
            var t = AccessTools.TypeByName(typeName);
            if (t == null)
                continue;

            var m = AccessTools.Method(t, methodName);
            if (m != null)
            {
                NoApReloadPlugin.LogSource.LogInfo($"Patching: {typeName}.{methodName}");
                return m;
            }
        }

        NoApReloadPlugin.LogSource.LogWarning("No candidate method found for reload AP patch.");
        return null;
    }
}

/// <summary>
/// Patch 1: si le jeu expose directement un coût de reload, on force à 0.
/// </summary>
[HarmonyPatch]
internal static class ReloadCostPatch
{
    static MethodBase? TargetMethod() => PatchUtils.FindFirstExisting(
        ("Weapon", "GetReloadAPCost"),
        ("Weapon", "GetReloadActionPointCost"),
        ("WeaponItem", "GetReloadAPCost"),
        ("WeaponItem", "GetReloadActionPointCost")
    );

    static void Postfix(ref int __result)
    {
        __result = 0;
    }
}

/// <summary>
/// Patch 2: fallback - si la vérification de reload prend un coût en argument,
/// on le met à 0 avant exécution.
/// </summary>
[HarmonyPatch]
internal static class CanReloadPatch
{
    static MethodBase? TargetMethod() => PatchUtils.FindFirstExisting(
        ("Weapon", "CanReload"),
        ("WeaponItem", "CanReload"),
        ("AttackAction_Reload", "CanExecute")
    );

    static void Prefix(ref int apCost)
    {
        apCost = 0;
    }
}
