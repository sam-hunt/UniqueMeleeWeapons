using System;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace UniqueMeleeWeapons;

// Mod entry point. Wires up settings and applies all Harmony patches at startup.
// Add patch classes under the UniqueMeleeWeapons.Patches namespace; the patch pass below
// discovers them automatically via their [HarmonyPatch] attributes. Three groups carry no
// attribute and are applied conditionally (each header has the rationale):
// ShaderDatabase_LoadShader_Fallback_Patch, applied here only while VFE Pirates is active,
// PawnRenderUtility_DrawCarriedWeapon_Patch, applied from UMW_Startup.Run only if a def consumes
// its extension, and the Combat Extended hooks, applied from UMW_Startup.Run only while CE is
// active. All need the instance, hence Harmony.
//
// THE PATCH PASS is class by class, each class in its own try/catch, and not Harmony.PatchAll.
// PatchAll is this same loop without the catch (decompile-verified in the Harmony mod's own
// 0Harmony.dll, 2.4 for RimWorld 1.6 and 3.0 for 1.7: the assembly's attributed types, each
// through CreateClassProcessor(type).Patch(), which rethrows any failure). One class whose
// target has drifted would therefore end the pass, and the exception would leave this
// constructor, which costs far more than the classes after it:
//   - the game catches it in LoadedModManager.CreateModClasses and never registers the Mod
//     instance, so the settings window entry is gone;
//   - the shader guard below is never applied;
//   - if the failing class sorts ahead of StaticConstructorOnStartupUtility_CallAll_Patch,
//     UMW_Startup.Run never runs: no settings def-writes, no trait effect lines (which also
//     empties Unique Weapons Unbound's tooltip) and no Combat Extended hooks.
// With the catch a failure costs the one class its patch and an error in the log, which the
// startup smoke test gates on. The conditional patches follow the same rule in their own Apply
// methods, so nothing a patch can throw leaves this constructor or UMW_Startup.Run.
//
// What the pass cannot see: a patch class that resolves a private vanilla member in a static
// initialiser fails when the patch first RUNS, not when it is applied. Those lookups are made
// null-safe and reported at startup through Core/ReflectionVerification.cs.
public class UniqueMeleeWeaponsMod : Mod
{
    public static UniqueMeleeWeaponsSettings Settings { get; private set; }

    // This mod's own content pack, so code can ask whether a def is ours without a defName
    // convention. Used by TraitEffectSummary to scope its description publishing to our traits.
    public static ModContentPack ContentPack { get; private set; }

    public static Harmony Harmony { get; private set; }

    public UniqueMeleeWeaponsMod(ModContentPack content) : base(content)
    {
        ContentPack = content;
        Settings = GetSettings<UniqueMeleeWeaponsSettings>();
        Harmony = new Harmony("shunter.uniquemeleeweapons");
        int failedClasses = ApplyAttributedPatches();
        Patches.ShaderDatabase_LoadShader_Fallback_Patch.Apply(Harmony);
        string failures = failedClasses == 0
            ? ""
            : $" {failedClasses} patch class(es) failed and were skipped; see the errors above.";
        Log.Message($"[Unique Melee Weapons] Initialized with {Harmony.GetPatchedMethods().EnumerableCount()} patches.{failures}");
    }

    // The patch pass (rationale in the header). Returns how many classes failed.
    private static int ApplyAttributedPatches()
    {
        int failed = 0;
        // The assembly is named through a type of ours: Assembly.GetExecutingAssembly() has
        // returned Harmony's own assembly from a constructor another mod patched
        // (HarmonyRimWorld #52). Only attributed types go to the class processor, as in
        // PatchAll: it would take a static method named Prefix or Postfix on any type it is
        // handed for a patch method.
        foreach (Type type in AccessTools.GetTypesFromAssembly(typeof(UniqueMeleeWeaponsMod).Assembly))
        {
            if (!type.IsDefined(typeof(HarmonyAttribute), true))
            {
                continue;
            }
            try
            {
                Harmony.CreateClassProcessor(type).Patch();
            }
            catch (Exception e)
            {
                failed++;
                Log.Error($"[Unique Melee Weapons] Patch class {type.FullName} failed and was skipped: {e}");
            }
        }
        return failed;
    }

    public override void DoSettingsWindowContents(Rect inRect)
    {
        Settings.DoWindowContents(inRect);
    }

    // Called when the settings window closes. Settings that override def fields
    // re-apply here so a change takes effect without a restart.
    public override void WriteSettings()
    {
        base.WriteSettings();
        Settings.ApplyWeaponAvailability();
        Settings.ApplyTraitAvailability();
        Settings.ApplyWarbandQuestWeight();
        Settings.ApplyAbilityTuning();
        Settings.ApplyTraderStock();
    }

    public override string SettingsCategory() => "UMW_SettingsCategory".Translate();
}
