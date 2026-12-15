using System;
using HarmonyLib;
using UnityEditor;
using UnityEngine;

namespace Nyako.DeleteDialogFix
{
    [InitializeOnLoad]
    internal static class DeleteDialogFix
    {
        private const string HarmonyId = "cat.nyako.delete-dialog-fix";

        static DeleteDialogFix()
        {
            var harmony = new Harmony(HarmonyId);
            try
            {
                var target = AccessTools.DeclaredMethod(typeof(ProjectWindowUtil), "AnyTargetMaterialHasChildren", new[] { typeof(string[]) })
                             ?? throw new MissingMethodException(nameof(ProjectWindowUtil), "AnyTargetMaterialHasChildren");
                harmony.Patch(target, prefix: new HarmonyMethod(typeof(DeleteDialogFix), nameof(SkipUnlessMaterial)));
                AssemblyReloadEvents.beforeAssemblyReload += () => harmony.UnpatchAll(HarmonyId);
            }
            catch (Exception ex)
            {
                harmony.UnpatchAll(HarmonyId);
                Debug.LogWarning("[nkcat] Delete fix unavailable: " + ex.Message);
            }
        }

        // Material deletes still run the original scan so variant children get re-parented
        private static bool SkipUnlessMaterial(string[] targetPaths, ref bool __result)
        {
            foreach (var path in targetPaths)
            {
                if (path.EndsWith(".mat", StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            __result = false;
            return false;
        }
    }
}
