using System;
using System.Reflection;
using HarmonyLib;

namespace UniqueMeleeWeapons;

// The single startup trigger for the mod's private-member self-checks, the family's pattern
// (~/dev/BetterTradersGuild/Source/1.6/Core/ReflectionVerification.cs, first written for
// Unique Weapons Unbound). Each class that reaches a private vanilla member by name owns and
// caches it in a way that cannot throw, guards every use against the cache being null, and
// exposes a VerifyReflection() that logs an error naming the member and what the player loses.
// This is a trigger, not a registry: every member name still lives in exactly one owner.
//
// WHY IT EXISTS. A private member is resolved by string, so a vanilla rename compiles clean.
// Resolved the short way, AccessTools.FieldRefAccess<T, F>("name") in a static initialiser, it
// throws on a miss, and the initialiser runs when the class is first USED, which for a patch
// class is the first call of the patched vanilla method in play. The Mod constructor's guarded
// patch pass never sees that: the failure would be a TypeInitializationException out of the
// vanilla method on every call (every vanilla melee hit, for the parry patch). Inferred from
// the Harmony decompile, 2.4 and 3.0, not reproduced in game.
//
// UMW_Startup.Run calls VerifyAll on every play-data load. The first call also forces each
// owner's type initialiser, so drift shows in the startup log, where the smoke test gates on
// it, and no initialiser is left to run mid-combat. The caches are reflection objects, which
// survive an in-process reload, so later calls are a few null checks (and repeat the error
// if something drifted, which is wanted).
//
// Not covered here: patch TARGETS named by string (the patch pass reports those) and the
// Combat Extended members (CombatExtendedCompat owns its own resolve, warn and veto).
public static class ReflectionVerification
{
    public static void VerifyAll()
    {
        Patches.Verb_MeleeAttackDamage_Parry_Patch.VerifyReflection();
        Patches.StatPart_GearStatOffset_WeaponRelevantGear_Patch.VerifyReflection();
        ForcedArtUtility.VerifyReflection();
        Patches.ShaderDatabase_LoadShader_Fallback_Patch.VerifyReflection();
    }

    // A ref accessor for an instance field of T (or a base type) named fieldName, or null
    // when the game has no field of that name and type. Never throws, so it is safe in a
    // static initialiser; the owner's VerifyReflection reports the null. The explicit type
    // test is the expected miss; the catch covers whatever else Harmony rejects.
    public static AccessTools.FieldRef<T, F> FieldRefOrNull<T, F>(string fieldName) where T : class
    {
        try
        {
            FieldInfo field = AccessTools.Field(typeof(T), fieldName);
            if (field == null || field.IsStatic || field.FieldType != typeof(F))
            {
                return null;
            }
            return AccessTools.FieldRefAccess<T, F>(field);
        }
        catch (Exception)
        {
            return null;
        }
    }
}
